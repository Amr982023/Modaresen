import Link from "next/link";
import { AREAS, GRADES, MODES, SUBJECTS } from "@/lib/taxonomy";
import { Chevron, Check, FilterIcon } from "./Icons";
import type { SearchFilters } from "@/lib/types";

export default function Filters({ current }: { current: SearchFilters }) {
  return (
    <form className="filters" action="/search" method="get">
      <h3>
        <FilterIcon /> تصفية النتائج
      </h3>

      <div className="fgroup">
        <label htmlFor="f-subject">المادة</label>
        <div className="finput">
          <select id="f-subject" name="subject" defaultValue={current.subject ?? ""}>
            <option value="">كل المواد</option>
            {SUBJECTS.map((s) => (
              <option key={s.id} value={s.id}>
                {s.label}
              </option>
            ))}
          </select>
          <Chevron />
        </div>
      </div>

      <div className="fgroup">
        <label htmlFor="f-grade">المرحلة التعليمية</label>
        <div className="finput">
          <select id="f-grade" name="grade" defaultValue={current.grade ?? ""}>
            <option value="">كل المراحل</option>
            {GRADES.map((g) => (
              <option key={g.id} value={g.id}>
                {g.label}
              </option>
            ))}
          </select>
          <Chevron />
        </div>
      </div>

      <div className="fgroup">
        <label htmlFor="f-area">المنطقة</label>
        <div className="finput">
          <select id="f-area" name="area" defaultValue={current.area ?? ""}>
            <option value="">كل المناطق</option>
            {AREAS.map((a) => (
              <option key={a.id} value={a.id}>
                {a.label}
              </option>
            ))}
          </select>
          <Chevron />
        </div>
      </div>

      <div className="fgroup">
        <label>نوع التدريس</label>
        <div className="radios">
          <label className="radio">
            <input type="radio" name="mode" value="" defaultChecked={!current.mode} />
            الكل
          </label>
          {MODES.map((m) => (
            <label className="radio" key={m.id}>
              <input
                type="radio"
                name="mode"
                value={m.id}
                defaultChecked={current.mode === m.id}
              />
              {m.label}
            </label>
          ))}
        </div>
      </div>

      <div className="fgroup">
        <label htmlFor="f-max">أقصى سعر (ج/ساعة)</label>
        <input
          id="f-max"
          className="range-input"
          type="range"
          name="max"
          min={100}
          max={250}
          step={10}
          defaultValue={current.maxPrice ?? 250}
        />
        <div className="range-lab">
          <span>100 ج</span>
          <span>250 ج</span>
        </div>
      </div>

      <label className="check">
        <input type="checkbox" name="verified" value="1" defaultChecked />
        <span className="box">
          <Check size={10} color="#fff" width={4} />
        </span>
        مدرسين موثّقين بس
      </label>

      <button className="btn btn-green" type="submit">
        تطبيق الفلاتر
      </button>
      <Link className="clear" href="/search">
        مسح كل الفلاتر
      </Link>
    </form>
  );
}
