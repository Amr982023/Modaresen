"use client";

import { useRouter, useSearchParams } from "next/navigation";

const OPTIONS = [
  { value: "rating", label: "الأعلى تقييمًا" },
  { value: "price_asc", label: "الأقل سعرًا" },
  { value: "price_desc", label: "الأعلى سعرًا" },
];

export default function SortSelect({ value }: { value: string }) {
  const router = useRouter();
  const params = useSearchParams();

  return (
    <select
      className="sort"
      aria-label="ترتيب النتائج"
      value={value}
      onChange={(event) => {
        const next = new URLSearchParams(params.toString());
        next.set("sort", event.target.value);
        next.delete("page");
        router.push(`/search?${next.toString()}`);
      }}
    >
      {OPTIONS.map((o) => (
        <option key={o.value} value={o.value}>
          {o.label}
        </option>
      ))}
    </select>
  );
}
