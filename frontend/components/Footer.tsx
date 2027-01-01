import Link from "next/link";
import Logo from "./Logo";

export default function Footer() {
  return (
    <footer className="site-footer">
      <div className="container">
        <div className="footer-grid">
          <div>
            <Link href="/" aria-label="مدرسين بورسعيد">
              <Logo light />
            </Link>
            <p className="about">
              دليل محلي يوصّلك بمدرسي بورسعيد ومراكزها التعليمية. بتشوف المواد والمراحل والمناطق
              والأسعار قبل ما تتواصل، والتقييمات بتيجي من حصص مؤكدة.
            </p>
          </div>
          <div>
            <h4>المنصة</h4>
            <ul>
              <li><Link href="/">الرئيسية</Link></li>
              <li><Link href="/search">المدرسين</Link></li>
              <li><Link href="/#how">كيف تعمل المنصة</Link></li>
              <li><Link href="/#faq">الأسئلة الشائعة</Link></li>
            </ul>
          </div>
          <div>
            <h4>للمدرسين</h4>
            <ul>
              <li><Link href="/#teachers">سجّل ملفك</Link></li>
              <li><Link href="/#how">شروط التحقق</Link></li>
              <li><Link href="/#how">إدارة الطلبات</Link></li>
              <li><Link href="/#how">الأسعار والعمولة</Link></li>
            </ul>
          </div>
          <div>
            <h4>تواصل معنا</h4>
            <ul>
              <li><Link href="/#contact">بورسعيد، مصر</Link></li>
              <li><Link href="/#contact">واتساب</Link></li>
              <li><Link href="/#contact">سياسة الخصوصية</Link></li>
              <li><Link href="/#contact">الشروط والأحكام</Link></li>
            </ul>
          </div>
        </div>
        <div className="footer-bottom">
          <span>© 2026 مدرسين بورسعيد</span>
          <span className="footer-credit">
            <span className="footer-credit-label">صُنع بواسطة</span>
            <img src="/img/novexus.png" alt="Novexus Solutions" />
            <b>Novexus Solutions</b>
          </span>
        </div>
      </div>
    </footer>
  );
}
