export default function Logo({ light = false }: { light?: boolean }) {
  const ink = light ? "#fff" : "#0A2A43";
  return (
    <span className="brand">
      <svg className="mark" viewBox="0 0 48 46" fill="none" aria-hidden>
        <path d="M24 2.5 45 11.2 24 19.9 3 11.2 24 2.5Z" fill={ink} />
        <path d="M12.5 15.6v7.6c0 3.2 5.1 5.8 11.5 5.8s11.5-2.6 11.5-5.8v-7.6" stroke={ink} strokeWidth="3.4" />
        <path d="M41.6 13.4v8.6" stroke="#0B9E8A" strokeWidth="2.6" strokeLinecap="round" />
        <path d="M5.2 33.6c5.4-2.3 11.2-2 16.3 1.1v9.6c-5.1-3.1-10.9-3.4-16.3-1.1V33.6Z" fill={ink} />
        <path d="M42.8 33.6c-5.4-2.3-11.2-2-16.3 1.1v9.6c5.1-3.1 10.9-3.4 16.3-1.1V33.6Z" fill="#0B9E8A" />
      </svg>
      <span className="txt">
        <b>مدرسين بورسعيد</b>
        <span>اجمع بين المعرفة والفخر</span>
      </span>
    </span>
  );
}
