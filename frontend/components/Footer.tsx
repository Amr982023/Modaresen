import Link from "next/link";
import Logo from "./Logo";

const WHATSAPP = "https://wa.me/201068343401";

export default function Footer() {
  return (
    <footer className="site-footer" id="contact">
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
            <p className="footer-place">بورسعيد، مصر</p>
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
              <li><Link href="/teacher">سجّل ملفك</Link></li>
              <li><Link href="/verification">شروط التحقق</Link></li>
              <li><Link href="/requests">إدارة الطلبات</Link></li>
              <li><Link href="/pricing">الأسعار والعمولة</Link></li>
            </ul>
          </div>
          <div>
            <h4>تواصل معنا</h4>
            <ul>
              <li>
                <a href={WHATSAPP} target="_blank" rel="noreferrer">
                  واتساب
                </a>
              </li>
              <li><Link href="/terms">الشروط والأحكام</Link></li>
              <li><Link href="/privacy">سياسة الخصوصية</Link></li>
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
