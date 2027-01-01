import Link from "next/link";
import Logo from "./Logo";

const NAV = [
  { href: "/", label: "الرئيسية", key: "home" },
  { href: "/search", label: "المدرسين", key: "teachers" },
  { href: "/#how", label: "كيف تعمل المنصة", key: "how" },
  { href: "/#teachers", label: "للمدرسين", key: "for-teachers" },
  { href: "/#contact", label: "تواصل معنا", key: "contact" },
];

export default function Header({ active }: { active?: string }) {
  return (
    <header className="site-header">
      <div className="container header-in">
        <Link href="/" aria-label="مدرسين بورسعيد">
          <Logo />
        </Link>
        <nav className="nav">
          {NAV.map((item) => (
            <Link key={item.key} href={item.href} className={active === item.key ? "on" : undefined}>
              {item.label}
            </Link>
          ))}
        </nav>
        <div className="auth">
          <Link className="btn btn-green btn-sm" href="/account?tab=register">
            سجل الآن
          </Link>
          <Link className="btn btn-outline btn-sm" href="/account?tab=login">
            تسجيل الدخول
          </Link>
        </div>
      </div>
    </header>
  );
}
