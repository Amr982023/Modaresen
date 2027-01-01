import { isAreaId, isGradeId, isMode, isSubjectId } from "./taxonomy";
import type { SearchFilters, SortKey } from "./types";

export type RawParams = Record<string, string | string[] | undefined>;

const one = (value: string | string[] | undefined): string | undefined =>
  Array.isArray(value) ? value[0] : value;

export const PAGE_SIZE = 6;

export function parseFilters(params: RawParams): SearchFilters {
  const subject = one(params.subject);
  const grade = one(params.grade);
  const area = one(params.area);
  const mode = one(params.mode);
  const q = one(params.q);
  const sortRaw = one(params.sort);
  const pageRaw = Number(one(params.page));
  const maxRaw = Number(one(params.max));

  const sort: SortKey =
    sortRaw === "price_asc" || sortRaw === "price_desc" ? sortRaw : "rating";

  return {
    subject: subject && isSubjectId(subject) ? subject : undefined,
    grade: grade && isGradeId(grade) ? grade : undefined,
    area: area && isAreaId(area) ? area : undefined,
    mode: mode && isMode(mode) ? mode : undefined,
    maxPrice: Number.isFinite(maxRaw) && maxRaw > 0 ? maxRaw : undefined,
    q: q && q.trim() ? q.trim() : undefined,
    sort,
    page: Number.isFinite(pageRaw) && pageRaw > 0 ? Math.floor(pageRaw) : 1,
    pageSize: PAGE_SIZE,
  };
}

export function toQueryString(filters: SearchFilters, overrides: Partial<SearchFilters> = {}): string {
  const merged = { ...filters, ...overrides };
  const params = new URLSearchParams();
  if (merged.subject) params.set("subject", merged.subject);
  if (merged.grade) params.set("grade", merged.grade);
  if (merged.area) params.set("area", merged.area);
  if (merged.mode) params.set("mode", merged.mode);
  if (merged.maxPrice) params.set("max", String(merged.maxPrice));
  if (merged.q) params.set("q", merged.q);
  if (merged.sort && merged.sort !== "rating") params.set("sort", merged.sort);
  if (merged.page && merged.page > 1) params.set("page", String(merged.page));
  const qs = params.toString();
  return qs ? `?${qs}` : "";
}
