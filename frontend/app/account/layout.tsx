import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "حسابك",
  description: "طلباتك وتقييماتك وبياناتك على مدرسين بورسعيد.",
  robots: { index: false, follow: false },
};

export default function Layout({ children }: { children: React.ReactNode }) {
  return children;
}
