"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";

const baseUrl = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");

export default function VerifyPage() {
  const [state, setState] = useState<"working" | "done" | "failed">("working");
  const [message, setMessage] = useState("بنتأكد من الرابط…");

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
            <Link className="btn ghost" href="/account" style={{ marginTop: 16 }}>
              سجّل الدخول واطلب رابط جديد
            </Link>
          )}
        </div>
      </div>
      <Footer />
    </>
  );
}
