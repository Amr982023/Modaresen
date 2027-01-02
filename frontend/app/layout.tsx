import type { Metadata } from "next";
import "./globals.css";

const siteUrl = "https://modaresen-app.vercel.app";

export const metadata: Metadata = {
  metadataBase: new URL(siteUrl),
  title: {
    default: "مدرسين بورسعيد | دليل مدرسي بورسعيد",
    template: "%s | مدرسين بورسعيد",
  },
  description:
    "دليل محلي يوصّلك بمدرسي بورسعيد: المواد والمراحل والمناطق والأسعار قبل ما تتواصل، والتقييمات من حصص مؤكدة من الطرفين.",
  openGraph: {
    type: "website",
    locale: "ar_EG",
    siteName: "مدرسين بورسعيد",
    title: "مدرسين بورسعيد | دليل مدرسي بورسعيد",
    description:
      "دور على مدرس في بورسعيد بالمادة والمرحلة والمنطقة، وشوف السعر والتقييمات قبل ما تتواصل.",
    images: [{ url: "/img/cover.jpg", width: 1400, height: 788, alt: "مدرسين بورسعيد" }],
  },
  twitter: {
    card: "summary_large_image",
    title: "مدرسين بورسعيد",
    description: "دور على مدرس في بورسعيد بالمادة والمرحلة والمنطقة، وشوف السعر والتقييمات.",
    images: ["/img/cover.jpg"],
  },
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="ar-EG" dir="rtl">
      <head>
        <script
          // Runs before paint: without JS the content stays visible, with JS it can animate in.
          dangerouslySetInnerHTML={{ __html: "document.documentElement.classList.add('js')" }}
        />
      </head>
      <body>{children}</body>
    </html>
  );
}
