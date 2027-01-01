import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "مدرسين بورسعيد | دليل مدرسي بورسعيد",
  description:
    "دليل محلي يوصّلك بمدرسي بورسعيد: المواد والمراحل والمناطق والأسعار قبل ما تتواصل، والتقييمات من حصص مؤكدة من الطرفين.",
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="ar-EG" dir="rtl">
      <body>{children}</body>
    </html>
  );
}
