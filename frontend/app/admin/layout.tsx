import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "لوحة التحكم",
  description: "لوحة إدارة مدرسين بورسعيد.",
  robots: { index: false, follow: false },
};

export default function Layout({ children }: { children: React.ReactNode }) {
  return children;
}
