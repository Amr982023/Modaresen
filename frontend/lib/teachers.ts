import { TEACHERS } from "./mock/teachers";
import {
  apiGetTeacher,
  apiSearchTeachers,
  areaId,
  gradeId,
  isApiConfigured,
  modeId,
  subjectId,
} from "./api";
import { subjectName } from "./taxonomy";
import type {
  PricePoint,
  SearchFilters,
  SearchResult,
  SortKey,
  Teacher,
  TeacherCard,
} from "./types";

/**
 * The single data-access layer for teachers.
 *
 * Every page and component goes through these functions and nothing else.
 * To move to the .NET API, replace the bodies with `fetch(`${API}/api/teachers...`)`
 * and keep the signatures: no component changes.
 */

const toCard = (teacher: Teacher, price: PricePoint): TeacherCard => ({
  slug: teacher.slug,
  name: teacher.name,
  headline: teacher.headline,
  photo: teacher.photo,
  verified: teacher.verified,
  rating: teacher.rating,
  reviewCount: teacher.reviewCount,
  availableNow: teacher.availableNow,
  modes: teacher.modes,
  subjects: Array.from(new Set(teacher.prices.map((p) => p.subject))),
  pricePerHour: price.pricePerHour,
  subject: price.subject,
  grade: price.grade,
  area: price.area,
});

const matchesQuery = (teacher: Teacher, q: string): boolean => {
  const needle = q.trim();
  if (!needle) return true;
  if (teacher.name.includes(needle)) return true;
  if (teacher.headline.includes(needle)) return true;
  return teacher.prices.some(
    (p) => subjectName(p.subject).includes(needle) || teacher.areas.length > 0 && needle.length > 1 && subjectName(p.subject).includes(needle),
  );
};

const sorters: Record<SortKey, (a: TeacherCard, b: TeacherCard) => number> = {
  rating: (a, b) => b.rating - a.rating || b.reviewCount - a.reviewCount,
  price_asc: (a, b) => a.pricePerHour - b.pricePerHour,
  price_desc: (a, b) => b.pricePerHour - a.pricePerHour,
};

export async function searchTeachers(filters: SearchFilters): Promise<SearchResult> {
  const { subject, grade, area, mode, maxPrice, q, sort, page, pageSize } = filters;

  // Live API when API_BASE_URL is configured, mock data otherwise.
  if (isApiConfigured()) {
    const live = await apiSearchTeachers({
      subjectId: subject ? subjectId(subject) : undefined,
      gradeId: grade ? gradeId(grade) : undefined,
      areaId: area ? areaId(area) : undefined,
      mode: mode ? modeId(mode) : undefined,
      maxPrice,
      q,
      sort,
      page,
      pageSize,
    });
    return {
      items: live.items,
      total: live.total,
      page,
      pageSize,
      hasMore: page * pageSize < live.total,
    };
  }
  const cards: TeacherCard[] = [];

  for (const teacher of TEACHERS) {
    if (q && !matchesQuery(teacher, q)) continue;

    const candidates = teacher.prices.filter(
      (p) =>
        (!subject || p.subject === subject) &&
        (!grade || p.grade === grade) &&
        (!area || p.area === area) &&
        (!mode || p.mode === mode) &&
        (!maxPrice || p.pricePerHour <= maxPrice),
    );
    if (candidates.length === 0) continue;

    // Show the cheapest matching price for the visitor's filter.
    const cheapest = candidates.reduce((a, b) => (a.pricePerHour <= b.pricePerHour ? a : b));
    cards.push(toCard(teacher, cheapest));
  }

  cards.sort(sorters[sort]);
  const total = cards.length;
  const start = (page - 1) * pageSize;

  return {
    items: cards.slice(start, start + pageSize),
    total,
    page,
    pageSize,
    hasMore: start + pageSize < total,
  };
}

export async function getTeacherBySlug(slug: string): Promise<Teacher | null> {
  if (isApiConfigured()) return apiGetTeacher(slug);
  return TEACHERS.find((t) => t.slug === slug) ?? null;
}

export async function getFeaturedTeachers(limit = 4): Promise<TeacherCard[]> {
  if (isApiConfigured()) {
    const live = await apiSearchTeachers({ sort: "rating", page: 1, pageSize: limit });
    return live.items;
  }
  return TEACHERS.filter((t) => t.verified)
    .sort((a, b) => b.rating - a.rating || b.reviewCount - a.reviewCount)
    .slice(0, limit)
    .map((t) => {
      const cheapest = t.prices.reduce((a, b) => (a.pricePerHour <= b.pricePerHour ? a : b));
      return toCard(t, cheapest);
    });
}

export async function getPlatformStats(): Promise<{
  teachers: number;
  areas: number;
  averageRating: number;
}> {
  if (isApiConfigured()) {
    const live = await apiSearchTeachers({ sort: "rating", page: 1, pageSize: 50 });
    const rated = live.items.filter((t) => t.reviewCount > 0);
    const average =
      rated.reduce((sum, t) => sum + t.rating, 0) / Math.max(rated.length, 1);
    return {
      teachers: live.total,
      areas: 8,
      averageRating: Math.round(average * 10) / 10,
    };
  }

  const areas = new Set<string>();
  TEACHERS.forEach((t) => t.areas.forEach((a) => areas.add(a)));
  const rated = TEACHERS.filter((t) => t.reviewCount > 0);
  const averageRating =
    rated.reduce((sum, t) => sum + t.rating, 0) / Math.max(rated.length, 1);
  return {
    teachers: TEACHERS.length,
    areas: areas.size,
    averageRating: Math.round(averageRating * 10) / 10,
  };
}
