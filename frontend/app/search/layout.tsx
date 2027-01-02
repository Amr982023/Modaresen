import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "نتائج البحث",
  description: "ابحث عن مدرس في بورسعيد بالمادة والمرحلة والمنطقة.",
  robots: { index: false, follow: false },
};

export default function Layout({ children }: { children: React.ReactNode }) {
  return children;
}
