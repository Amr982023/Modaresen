"use client";

import { useState } from "react";

/** An image that disappears instead of showing a broken icon when it cannot load. */
export default function SafeImage({
  src,
  alt = "",
  className,
}: {
  src?: string | null;
  alt?: string;
  className?: string;
}) {
  const [failed, setFailed] = useState(false);
  if (!src || failed) return null;
  return <img className={className} src={src} alt={alt} onError={() => setFailed(true)} />;
}
