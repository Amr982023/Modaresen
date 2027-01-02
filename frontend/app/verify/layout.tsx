import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "تأكيد البريد",
  description: "تأكيد بريد حسابك على مدرسين بورسعيد.",
  robots: { index: false, follow: false },
};

export default function Layout({ children }: { children: React.ReactNode }) {
  return children;
}
