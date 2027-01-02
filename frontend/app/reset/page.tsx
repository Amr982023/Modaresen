"use client";

import { Suspense, useState } from "react";
import { useSearchParams } from "next/navigation";
import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";

const baseUrl = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");

function ResetContent() {
  const params = useSearchParams();
  const token = params.get("token") ?? "";
  const role = params.get("role") === "teacher" ? "teacher" : "student";
  const [password, setPassword] = useState("");
  const [confirm, setConfirm] = useState("");
  const [state, setState] = useState<"form" | "done">("form");
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  const submit = async (event: React.FormEvent) => {
    event.preventDefault();
    if (password !== confirm) {
      setError("كلمتين السر مش زي بعض");
      return;
    }
    setBusy(true);
    setError(null);
    try {
      const path = role === "teacher" ? "/api/teacher-accounts/reset-password" : "/api/student-accounts/reset-password";
      const response = await fetch(`${baseUrl}${path}`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ token, password })
      });
      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        throw new Error(payload?.messages?.[0] ?? "تعذر تغيير كلمة السر");
      }
      setState("done");
    } catch (resetError) {
      setError(resetError instanceof Error ? resetError.message : "تعذر تغيير كلمة السر");
    } finally {
      setBusy(false);
    }
  };

  return (
    <>
      <Header active="teachers" />
      <div className="container" style={{ padding: "40px 0 60px", maxWidth: 560 }}>
        <div className="panel">
          <h3>{state === "done" ? "اتغيرت كلمة السر" : "كلمة سر جديدة"}</h3>
          {!token ? (
            <p className="rf-error">الرابط ناقص. افتح الرابط اللي وصلك في الإيميل تاني.</p>
          ) : state === "done" ? (
            <>
              <p className="body">تقدر تسجّل الدخول بكلمة السر الجديدة دلوقتي.</p>
              <Link className="btn btn-green" href={role === "teacher" ? "/teacher" : "/account?tab=login"} style={{ marginTop: 14 }}>
                تسجيل الدخول
              </Link>
            </>
          ) : (
            <form onSubmit={submit} className="acc-form" style={{ marginTop: 12 }}>
              <label>
                كلمة السر الجديدة
                <input
                  type="password"
                  value={password}
                  onChange={(event) => setPassword(event.target.value)}
                  required
                  minLength={8}
                  dir="ltr"
                />
              </label>
              <label>
                كررها
                <input
                  type="password"
                  value={confirm}
                  onChange={(event) => setConfirm(event.target.value)}
                  required
                  minLength={8}
                  dir="ltr"
                />
              </label>
              {error && <p className="rf-error">{error}</p>}
              <button className="btn btn-green" type="submit" disabled={busy}>
                {busy ? "لحظة…" : "احفظ كلمة السر"}
              </button>
              <p className="field-note">الرابط صالح لمدة ساعة من وقت ما طلبته.</p>
            </form>
          )}
        </div>
      </div>
      <Footer />
    </>
  );
}

export default function ResetPage() {
  return (
    <Suspense fallback={null}>
      <ResetContent />
    </Suspense>
  );
}
