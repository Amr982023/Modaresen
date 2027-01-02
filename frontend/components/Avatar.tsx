"use client";

import { useState } from "react";

/**
 * A teacher's photo with a calm fallback. A profile with no photo, or a photo path that no
 * longer resolves, shows the first letter of the name instead of a broken image icon.
 */
export default function Avatar({
  src,
  name,
  className,
}: {
  src?: string | null;
  name: string;
  className?: string;
}) {
  const [failed, setFailed] = useState(false);
  const usable = Boolean(src) && !failed;

  if (!usable) {
    return (
      <div className={`avatar-fallback ${className ?? ""}`} aria-label={name}>
        <span>{(name ?? "").trim().charAt(0) || "؟"}</span>
      </div>
    );
  }

  return (
    <img
      className={className}
      src={src as string}
      alt={name}
      loading="lazy"
      onError={() => setFailed(true)}
    />
  );
}
