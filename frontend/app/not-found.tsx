import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";

export const metadata = { title: "الصفحة مش موجودة" };

export default function NotFound() {
  return (
    <>
      <Header active="teachers" />
      <div className="container" style={{ padding: "56px 0 70px", maxWidth: 620 }}>
        <div className="panel" style={{ textAlign: "center" }}>
          <h1 style={{ fontSize: 26, marginBottom: 8 }}>الصفحة دي مش موجودة</h1>
          <p className="body">
            يمكن اللينك قديم أو فيه غلطة في الكتابة. تقدر ترجع للرئيسية أو تدور على مدرس من البحث.
          </p>
          <div style={{ display: "flex", gap: 10, justifyContent: "center", marginTop: 18, flexWrap: "wrap" }}>
            <Link className="btn btn-green" href="/">
              الرئيسية
            </Link>
            <Link className="btn btn-outline" href="/search">
              دور على مدرس
            </Link>
            <Link className="btn ghost" href="/#contact">
              كلّمنا
            </Link>
          </div>
        </div>
      </div>
      <Footer />
    </>
  );
}
