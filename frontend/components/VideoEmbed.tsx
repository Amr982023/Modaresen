"use client";

import { useState } from "react";

/**
 * A YouTube lesson video. Nothing loads from YouTube until the visitor presses play, so the
 * profile stays fast; if the video is unavailable the poster simply does not start a player.
 */
export default function VideoEmbed({ videoId, title }: { videoId: string; title: string }) {
  const [playing, setPlaying] = useState(false);
  const label = title || "فيديو تعريفي";

  if (playing) {
    return (
      <div className="video-frame">
        <iframe
          src={`https://www.youtube-nocookie.com/embed/${videoId}?autoplay=1&rel=0`}
          title={label}
          allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
          allowFullScreen
          loading="lazy"
        />
      </div>
    );
  }

  return (
    <button type="button" className="video-poster" onClick={() => setPlaying(true)} aria-label={`تشغيل ${label}`}>
      {/* eslint-disable-next-line @next/next/no-img-element */}
      <img src={`https://i.ytimg.com/vi/${videoId}/hqdefault.jpg`} alt={label} loading="lazy" />
      <span className="video-play" aria-hidden="true">
        <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor">
          <path d="M8 5v14l11-7z" />
        </svg>
      </span>
      {title && <span className="video-title">{title}</span>}
    </button>
  );
}
