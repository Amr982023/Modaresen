import type { Metadata } from "next";
import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";
import Filters from "@/components/Filters";
import SortSelect from "@/components/SortSelect";
import TeacherCard from "@/components/TeacherCard";
import { areaName, gradeName, subjectName } from "@/lib/taxonomy";
import { parseFilters, toQueryString, type RawParams } from "@/lib/search-params";
import { searchTeachers } from "@/lib/teachers";

export const metadata: Metadata = {
  title: "نتائج البحث | مدرسين بورسعيد",
};

export default async function SearchPage({
  searchParams,
}: {
  searchParams: Promise<RawParams>;
}) {
  const filters = parseFilters(await searchParams);
  const result = await searchTeachers(filters);

  const heading = filters.subject
    ? `مدرسين ${subjectName(filters.subject)} في بورسعيد`
    : "مدرسين في بورسعيد";

  const chips = [
    filters.grade ? gradeName(filters.grade) : null,
    filters.area ? areaName(filters.area) : "كل مناطق بورسعيد",
  ].filter(Boolean);

  const from = result.total === 0 ? 0 : (result.page - 1) * result.pageSize + 1;
  const to = Math.min(result.page * result.pageSize, result.total);

  return (
    <>
      <Header active="teachers" />

      <div className="page-head">
        <div className="container">
          <div className="crumbs">
            <Link href="/">الرئيسية</Link>
            <span>/</span>
            <b>{filters.subject ? `مدرسين ${subjectName(filters.subject)}` : "المدرسين"}</b>
          </div>
          <h1>{heading}</h1>
          <div className="meta">
            <span>
              <b>{result.total} مدرس</b> مطابق لبحثك
            </span>
            <span>·</span>
            {chips.map((chip) => (
              <span key={chip}>{chip}</span>
            ))}
          </div>
        </div>
      </div>

      <div className="container">
        <div className="results-layout">
          <Filters current={filters} />

          <main>
            <div className="results-toolbar">
              <div className="cnt">
                {result.total === 0
                  ? "مفيش نتائج مطابقة"
                  : (
                    <>
                      بتشوف من <bdi>{from}</bdi> إلى <bdi>{to}</bdi> من أصل <bdi>{result.total}</bdi> مدرس
                    </>
                  )}
              </div>
              <SortSelect value={filters.sort} />
            </div>

            {result.items.length === 0 ? (
              <div className="empty">
                <h3>مفيش مدرس مطابق للفلاتر دي</h3>
                <p>
                  جرّب توسّع المنطقة أو تشيل حد السعر. كل الأسعار على المنصة بيحددها المدرس بنفسه
                  لكل مادة ومرحلة ومنطقة.
                </p>
                <p style={{ marginTop: 12 }}>
                  <Link className="btn btn-green" href="/search">
                    مسح كل الفلاتر
                  </Link>
                </p>
              </div>
            ) : (
              <div className="results-grid">
                {result.items.map((card) => (
                  <TeacherCard key={card.slug} card={card} variant="row" />
                ))}
              </div>
            )}

            {result.hasMore && (
              <div className="pager">
                <Link href={`/search${toQueryString(filters, { page: filters.page + 1 })}`}>
                  الصفحة التالية
                </Link>
              </div>
            )}
          </main>
        </div>
      </div>

      <Footer />
    </>
  );
}
