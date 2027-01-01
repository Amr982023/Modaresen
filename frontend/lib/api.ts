import { AREAS, GRADES, MODES, SUBJECTS, gradeLabel, modeLabel } from "./taxonomy";
import type {
  AreaId,
  GradeId,
  SessionMode,
  SubjectId,
  Teacher,
  TeacherCard,
} from "./types";

/**
 * The API client. One module per API area, exactly like the backend controllers:
 * /api/teachers and /api/teachers/{slug}.
 *
 * The .NET API speaks numeric ids and Arabic labels; this module translates its responses
 * into the domain types the pages already use, so nothing above this file changes when the
 * data source switches from mock to live.
 */

const baseUrl = () => process.env.API_BASE_URL?.replace(/\/$/, "");

export const isApiConfigured = (): boolean => Boolean(baseUrl());

const idByLabel = <T extends string>(options: { id: T; label: string }[], label: string): T | undefined =>
  options.find((o) => o.label === label)?.id;

const asSubject = (label: string): SubjectId => idByLabel(SUBJECTS, label) ?? "math";
const asGrade = (label: string): GradeId => idByLabel(GRADES, label) ?? "sec3";
const asArea = (label: string): AreaId => idByLabel(AREAS, label) ?? "sharq";
const asMode = (value: string): SessionMode =>
  idByLabel(MODES, value) ?? (value === "Online" ? "online" : "in_person");

interface ApiCard {
  slug: string;
  name: string;
  headline: string;
  photoUrl: string;
  verified: boolean;
  rating: number;
  reviewCount: number;
  availableNow: boolean;
  pricePerHour: number;
  subjectName: string;
  gradeName: string;
  areaName: string;
  mode: string;
  featured?: boolean;
}

interface ApiPrice {
  subjectName: string;
  gradeName: string;
  areaName: string;
  mode: string;
  pricePerHour: number;
}

interface ApiProfile extends Omit<ApiCard, "pricePerHour" | "subjectName" | "gradeName" | "areaName" | "mode"> {
  coverUrl: string;
  confirmedSessions: number;
  homeAreaName: string;
  areas: string[];
  modes: string[];
  bio: string[];
  prices: ApiPrice[];
  verification: { kind: string; label: string; detail: string; verified: boolean }[];
  videos: { videoId: string; title: string }[];
  phoneIsPublic: boolean;
  phoneNumber: string | null;
  featured?: boolean;
  reviews: { author: string; score: number; text: string; confirmedAt: string }[];
}

const VERIFICATION_LABELS: Record<string, { key: string; label: string }> = {
  Identity: { key: "identity", label: "الهوية الوطنية" },
  Degree: { key: "degree", label: "الشهادة الدراسية" },
  Phone: { key: "phone", label: "رقم الموبايل" },
  TeachingPlace: { key: "place", label: "مكان التدريس" },
};

const toCard = (row: ApiCard): TeacherCard => ({
  slug: row.slug,
  name: row.name,
  headline: row.headline,
  photo: row.photoUrl,
  verified: row.verified,
  rating: row.rating,
  reviewCount: row.reviewCount,
  availableNow: row.availableNow,
  modes: [asMode(row.mode)],
  subjects: [asSubject(row.subjectName)],
  pricePerHour: row.pricePerHour,
  subject: asSubject(row.subjectName),
  grade: asGrade(row.gradeName),
  area: asArea(row.areaName),
  featured: row.featured ?? false,
});

async function getJson<T>(path: string): Promise<T> {
  const response = await fetch(`${baseUrl()}${path}`, {
    // Directory data changes rarely; revalidate instead of hitting the API on every request.
    next: { revalidate: 60 },
  });
  if (!response.ok) throw new Error(`API ${path} failed with ${response.status}`);
  return (await response.json()) as T;
}

export async function apiSearchTeachers(params: {
  subjectId?: number;
  gradeId?: number;
  areaId?: number;
  mode?: number;
  maxPrice?: number;
  q?: string;
  sort: string;
  page: number;
  pageSize: number;
}): Promise<{ items: TeacherCard[]; total: number }> {
  const query = new URLSearchParams();
  if (params.subjectId) query.set("subject", String(params.subjectId));
  if (params.gradeId) query.set("grade", String(params.gradeId));
  if (params.areaId) query.set("area", String(params.areaId));
  if (params.mode) query.set("mode", String(params.mode));
  if (params.maxPrice) query.set("maxPrice", String(params.maxPrice));
  if (params.q) query.set("q", params.q);
  query.set("sort", params.sort);
  query.set("page", String(params.page));
  query.set("pageSize", String(params.pageSize));

  const data = await getJson<{ items: ApiCard[]; total: number }>(`/api/teachers?${query.toString()}`);
  return { items: data.items.map(toCard), total: data.total };
}

export async function apiGetTeacher(slug: string): Promise<Teacher | null> {
  const response = await fetch(`${baseUrl()}/api/teachers/${encodeURIComponent(slug)}`, {
    next: { revalidate: 60 },
  });
  if (response.status === 404) return null;
  if (!response.ok) throw new Error(`API profile failed with ${response.status}`);

  const row = (await response.json()) as ApiProfile;
  const prices = row.prices.map((p, index) => ({
    id: `${row.slug}-api-${index}`,
    subject: asSubject(p.subjectName),
    grade: asGrade(p.gradeName),
    area: asArea(p.areaName),
    mode: asMode(p.mode),
    pricePerHour: p.pricePerHour,
  }));

  return {
    slug: row.slug,
    name: row.name,
    headline: row.headline,
    photo: row.photoUrl,
    cover: row.coverUrl,
    verified: row.verified,
    rating: row.rating,
    reviewCount: row.reviewCount,
    confirmedSessions: row.confirmedSessions,
    yearsExperience: 0,
    availableNow: row.availableNow,
    homeArea: asArea(row.homeAreaName),
    areas: row.areas.map(asArea),
    modes: row.modes.map(asMode),
    bio: row.bio,
    prices,
    verification: row.verification.map((v) => {
      const meta = VERIFICATION_LABELS[v.kind] ?? { key: "identity", label: v.kind };
      return { key: meta.key as Teacher["verification"][number]["key"], label: meta.label, detail: v.detail, verified: v.verified };
    }),
    videos: (row.videos ?? []).map((v) => ({ videoId: v.videoId, title: v.title })),
    phoneIsPublic: row.phoneIsPublic,
    phoneNumber: row.phoneNumber,
    featured: row.featured ?? false,
    reviews: row.reviews.map((r, index) => ({
      id: `${row.slug}-review-${index}`,
      author: r.author,
      score: Math.min(5, Math.max(1, r.score)) as 1 | 2 | 3 | 4 | 5,
      text: r.text,
      confirmedAt: r.confirmedAt,
    })),
  };
}

export const modeId = (mode: SessionMode): number => (mode === "online" ? 2 : 1);
export const subjectId = (id: SubjectId): number => SUBJECTS.findIndex((s) => s.id === id) + 1;
export const gradeId = (id: GradeId): number => GRADES.findIndex((g) => g.id === id) + 1;
export const areaId = (id: AreaId): number => AREAS.findIndex((a) => a.id === id) + 1;
export { gradeLabel, modeLabel };
