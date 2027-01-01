type P = { size?: number; className?: string };

export const Star = ({ size = 13 }: P) => (
  <svg width={size} height={size} viewBox="0 0 24 24" fill="#F5A623" aria-hidden>
    <path d="m12 2.6 2.9 6.1 6.6.9-4.8 4.7 1.2 6.6L12 17.8 6.1 20.9l1.2-6.6L2.5 9.6l6.6-.9z" />
  </svg>
);

export const VerifiedTick = ({ className = "tick" }: P) => (
  <svg className={className} viewBox="0 0 24 24" fill="#1E9BF0" aria-label="موثّق">
    <path d="M12 1.8 14.5 4l3.2-.2 1 3 2.7 1.8-1 3 1 3-2.7 1.8-1 3-3.2-.2L12 22.2 9.5 20l-3.2.2-1-3-2.7-1.8 1-3-1-3 2.7-1.8 1-3L9.5 4z" />
    <path d="m8.6 12.2 2.3 2.3 4.6-4.6" stroke="#fff" strokeWidth="2.1" fill="none" strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

export const Pin = ({ size = 13 }: P) => (
  <svg width={size} height={size} viewBox="0 0 24 24" fill="none" stroke="#5A7085" strokeWidth="1.9" aria-hidden>
    <path d="M12 21s7-5.6 7-11a7 7 0 1 0-14 0c0 5.4 7 11 7 11Z" />
    <circle cx="12" cy="10" r="2.6" />
  </svg>
);

export const SearchIcon = ({ size = 15, color = "#8497A6" }: P & { color?: string }) => (
  <svg width={size} height={size} viewBox="0 0 24 24" fill="none" stroke={color} strokeWidth="2.2" strokeLinecap="round" aria-hidden>
    <circle cx="11" cy="11" r="7" />
    <path d="m20 20-3.6-3.6" />
  </svg>
);

export const Check = ({ size = 11, color = "#0B9E8A", width = 3.4 }: P & { color?: string; width?: number }) => (
  <svg width={size} height={size} viewBox="0 0 24 24" fill="none" stroke={color} strokeWidth={width} strokeLinecap="round" strokeLinejoin="round" aria-hidden>
    <path d="m4 12.5 5 5L20 6.5" />
  </svg>
);

export const Chevron = ({ size = 12 }: P) => (
  <svg width={size} height={size} viewBox="0 0 24 24" fill="none" stroke="#8497A6" strokeWidth="2.4" strokeLinecap="round" aria-hidden>
    <path d="m6 9 6 6 6-6" />
  </svg>
);

export const FilterIcon = () => (
  <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="#0A2A43" strokeWidth="2" strokeLinecap="round" aria-hidden>
    <path d="M3 6h18M6 12h12M10 18h4" />
  </svg>
);

export const ShieldIcon = () => (
  <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#0B9E8A" strokeWidth="1.9" aria-hidden>
    <path d="M12 3l7 3v5c0 4.6-3 8.4-7 10-4-1.6-7-5.4-7-10V6l7-3Z" />
    <path d="m9 12 2.2 2.2L15.5 10" strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

export const ChatIcon = () => (
  <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#0B9E8A" strokeWidth="1.9" aria-hidden>
    <path d="M21 12a8 8 0 0 1-8 8H8l-4 3v-6.4A8 8 0 1 1 21 12Z" />
  </svg>
);

export const CapIcon = () => (
  <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#0B9E8A" strokeWidth="1.9" strokeLinejoin="round" aria-hidden>
    <path d="M2.5 8.5 12 4l9.5 4.5L12 13 2.5 8.5Z" />
    <path d="M6 10.8V16c0 1.7 2.7 3 6 3s6-1.3 6-3v-5.2" />
  </svg>
);
