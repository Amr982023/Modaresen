import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "كلمة سر جديدة",
  description: "اختار كلمة سر جديدة لحسابك على مدرسين بورسعيد.",
  robots: { index: false, follow: false },
};

export default function Layout({ children }: { children: React.ReactNode }) {
  return children;
}
