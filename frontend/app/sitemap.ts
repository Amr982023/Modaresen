import type { MetadataRoute } from "next";
import { searchTeachers } from "@/lib/teachers";

const siteUrl = "https://modaresen-app.vercel.app";

export const revalidate = 3600;

export default async function sitemap(): Promise<MetadataRoute.Sitemap> {
  const staticRoutes: MetadataRoute.Sitemap = [
    { url: `${siteUrl}/`, changeFrequency: "daily", priority: 1 },
    { url: `${siteUrl}/search`, changeFrequency: "daily", priority: 0.9 },
    { url: `${siteUrl}/teacher`, changeFrequency: "weekly", priority: 0.6 },
    { url: `${siteUrl}/pricing`, changeFrequency: "monthly", priority: 0.5 },
    { url: `${siteUrl}/verification`, changeFrequency: "monthly", priority: 0.5 },
    { url: `${siteUrl}/requests`, changeFrequency: "monthly", priority: 0.5 },
    { url: `${siteUrl}/terms`, changeFrequency: "monthly", priority: 0.4 },
    { url: `${siteUrl}/privacy`, changeFrequency: "monthly", priority: 0.4 },
  ];

  try {
    const { items } = await searchTeachers({ sort: "rating", page: 1, pageSize: 50 });
    const teachers: MetadataRoute.Sitemap = items.map((teacher) => ({
      url: `${siteUrl}/teachers/${teacher.slug}`,
      changeFrequency: "weekly",
      priority: 0.8,
    }));
    return [...staticRoutes, ...teachers];
  } catch {
    return staticRoutes;
  }
}
