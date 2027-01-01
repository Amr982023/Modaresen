import Link from "next/link";
import { AREAS, GRADES, SUBJECTS } from "@/lib/taxonomy";
import { Chevron, SearchIcon } from "./Icons";
import type { AreaId, GradeId, SubjectId } from "@/lib/types";

export default function SearchForm({
  defaults,
}: {
  defaults?: { subject?: SubjectId; grade?: GradeId; area?: AreaId; q?: string };
}) {
  return (
    <form className="searchbar" action="/search" method="get">
      <div className="field search">
        <input
          type="search"
          name="q"
          placeholder="ابحث بالاسم أو المادة"
          defaultValue={defaults?.q ?? ""}
          aria-label="ابحث بالاسم أو المادة"
        />
        <SearchIcon />
      </div>
      <div className="field">
        <select name="subject" defaultValue={defaults?.subject ?? ""} aria-label="المادة">
          <option value="">المادة</option>
          {SUBJECTS.map((s) => (
            <option key={s.id} value={s.id}>
              {s.label}
            </option>
          ))}
        </select>
        <Chevron />
      </div>
      <div className="field">
        <select name="grade" defaultValue={defaults?.grade ?? ""} aria-label="المرحلة التعليمية">
          <option value="">المرحلة التعليمية</option>
          {GRADES.map((g) => (
            <option key={g.id} value={g.id}>
              {g.label}
            </option>
          ))}
        </select>
        <Chevron />
      </div>
      <div className="field">
        <select name="area" defaultValue={defaults?.area ?? ""} aria-label="المنطقة">
          <option value="">المنطقة</option>
          {AREAS.map((a) => (
            <option key={a.id} value={a.id}>
              {a.label}
            </option>
          ))}
        </select>
        <Chevron />
      </div>
      <button className="btn-search" type="submit">
        <SearchIcon size={14} color="#fff" />
        بحث
      </button>
      <noscript>
        <Link href="/search">كل المدرسين</Link>
      </noscript>
    </form>
  );
}
