"use client";

import { useState } from "react";

/**
 * Shares the teacher profile: the phone share sheet where the browser has one,
 * otherwise copies the link. No backend, no stored state.
 */
export default function ShareButton({ slug, name }: { slug: string; name: string }) {
  const [copied, setCopied] = useState(false);

  const share = async () => {
    const url = `${window.location.origin}/teachers/${slug}`;
    const payload = { title: `${name} | مدرسين بورسعيد`, url };
    try {
      if (typeof navigator !== "undefined" && navigator.share) {
        await navigator.share(payload);
        return;
      }
      await navigator.clipboard.writeText(url);
      setCopied(true);
      window.setTimeout(() => setCopied(false), 2000);
    } catch {
      // The user dismissed the share sheet: nothing to report.
    }
  };

  return (
    <button className="btn btn-outline" type="button" onClick={share}>
      {copied ? "اتنسخ اللينك" : "شارك الملف"}
    </button>
  );
}
