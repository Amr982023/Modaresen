"use client";

import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";

export default function ErrorPage({ reset }: { error: Error & { digest?: string }; reset: () => void }) {
  return (
    <>
      <Header active="teachers" />
      <div className="container" style={{ padding: "56px 0 70px", maxWidth: 620 }}>
        <div className="panel" style={{ textAlign: "center" }}>
          <h1 style={{ fontSize: 24, marginBottom: 8 }}>حصلت مشكلة في الصفحة دي</h1>
          <p className="body">جرّب تحديث الصفحة. لو المشكلة فضلت، كلّمنا على واتساب وإحنا نصلحها.</p>
          <div style={{ display: "flex", gap: 10, justifyContent: "center", marginTop: 18, flexWrap: "wrap" }}>
            <button className="btn btn-green" type="button" onClick={reset}>
              جرّب تاني
            </button>
            <Link className="btn btn-outline" href="/">
              الرئيسية
            </Link>
          </div>
        </div>
      </div>
      <Footer />
    </>
  );
}
