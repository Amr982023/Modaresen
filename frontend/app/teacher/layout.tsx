import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "منطقة المدرس",
  description: "سجّل ملفك كمدرس في بورسعيد، حدّد أسعارك وتابع الطلبات.",
  robots: { index: false, follow: false },
};

export default function Layout({ children }: { children: React.ReactNode }) {
  return children;
}
