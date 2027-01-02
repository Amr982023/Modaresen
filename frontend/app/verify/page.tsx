"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";

const baseUrl = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");
const TOKEN_KEY = "modaresen.student.token";

export default function VerifyPage() {
  const [state, setState] = useState<"working" | "done" | "failed">("working");
  const [message, setMessage] = useState("بنتأكد من الرابط…");
  const [resending, setResending] = useState(false);
  const [resent, setResent] = useState<string | null>(null);

  useEffect(() => {
    const token = new URLSearchParams(window.location.search).get("token");
    if (!token) {
      setState("failed");
      setMessage("الرابط ناقص. افتح الرابط اللي وصلك في الإيميل تاني.");
      return;
    }

    void (async () => {
      try {
        const response = await fetch(`${baseUrl}/api/student-accounts/verify`, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ token })
        });

        if (!response.ok) {
          const payload = await response.json().catch(() => null);
          throw new Error(payload?.messages?.[0] ?? "الرابط غير صالح");
        }

        setState("done");
        setMessage("تم تأكيد بريدك. دلوقتي تقدر تبعت طلبات وتكتب تقييمات.");
      } catch (error) {
        setState("failed");
        setMessage(error instanceof Error ? error.message : "حصلت مشكلة، حاول تاني");
      }
    })();
  }, []);

  const resend = async () => {
    const token = window.localStorage.getItem(TOKEN_KEY);
    if (!token) {
      setResent("سجّل الدخول الأول من صفحة حسابك، وبعدها ابعت طلب رابط جديد.");
      return;
    }
    setResending(true);
    setResent(null);
    try {
      const response = await fetch(`${baseUrl}/api/student-accounts/resend-verification`, {
        method: "POST",
        headers: { Authorization: `Bearer ${token}` }
      });
      if (!response.ok) {
        throw new Error("تعذر إرسال الرابط، جرب بعد شوية");
      }
      setResent("بعتنالك رابط جديد على بريدك. افتحه في أقرب وقت.");
    } catch (error) {
      setResent(error instanceof Error ? error.message : "تعذر إرسال الرابط");
    } finally {
      setResending(false);
    }
  };

  return (
    <>
      <Header active="teachers" />
      <div className="container" style={{ padding: "60px 0", maxWidth: 620 }}>
        <div className="panel" style={{ textAlign: "center" }}>
          <h3 style={{ justifyContent: "center" }}>
            {state === "working" ? "تأكيد البريد" : state === "done" ? "تم التأكيد" : "الرابط مش شغال"}
          </h3>
          <p className="body" style={{ marginTop: 10 }}>{message}</p>
          {state === "done" && (
            <Link className="btn btn-green" href="/account" style={{ marginTop: 16 }}>
              روح لحسابك
            </Link>
          )}
          {state === "failed" && (
            <div style={{ marginTop: 16 }}>
              <button className="btn btn-green" type="button" onClick={resend} disabled={resending}>
                {resending ? "بنبعت…" : "اطلب رابط جديد"}
              </button>
              <p className="field-note" style={{ marginTop: 10 }}>
                الرابط الجديد بيتبعت على نفس البريد اللي سجلت بيه. لو الحساب مش مسجّل دخول على الجهاز ده،{" "}
                <Link href="/account?tab=login">سجّل الدخول</Link> الأول.
              </p>
              {resent && <p className={resent.startsWith("بعتنالك") ? "admin-ok" : "rf-error"}>{resent}</p>}
            </div>
          )}
        </div>
      </div>
      <Footer />
    </>
  );
}
