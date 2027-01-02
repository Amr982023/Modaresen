"use client";

import { Suspense, useEffect, useState } from "react";
import { useSearchParams } from "next/navigation";
import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";

const baseUrl = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");
const TOKEN_KEY = "modaresen.student.token";
const NAME_KEY = "modaresen.student.name";

type RequestRow = {
  id: string;
  teacherName: string;
  teacherSlug: string;
  status: string;
  createdAt: string;
  acceptedAt: string | null;
  canReview: boolean;
  hasReview: boolean;
};

type ReviewRow = { id: string; teacherName: string; teacherSlug: string; score: number; text: string; createdAt: string };
type History = { displayName: string; email: string; requests: RequestRow[]; reviews: ReviewRow[] };

const STATUS: Record<string, { label: string; tone: string }> = {
  PendingTeacher: { label: "في انتظار موافقة المدرس", tone: "wait" },
  Accepted: { label: "المدرس وافق", tone: "ok" },
  Confirmed: { label: "الحصة اتأكدت", tone: "ok" },
  Declined: { label: "المدرس اعتذر", tone: "off" },
  Cancelled: { label: "ملغي", tone: "off" }
};

function AccountContent() {
  const [mode, setMode] = useState<"login" | "register">("login");
  const [justAuthed, setJustAuthed] = useState(false);
  const searchParams = useSearchParams();
  const requestedTab = searchParams.get("tab");
  const explicitTab =
    requestedTab === "register" || requestedTab === "signup" || requestedTab === "login" || requestedTab === "signin";

  // The header buttons land here with ?tab=..., including when the page is already open:
  // reading the parameter from the router keeps the tab in step with the URL.
  useEffect(() => {
    if (requestedTab === "register" || requestedTab === "signup") setMode("register");
    if (requestedTab === "login" || requestedTab === "signin") setMode("login");
  }, [requestedTab]);
  const [email, setEmail] = useState("");
  const [name, setName] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);
  const [history, setHistory] = useState<History | null>(null);
  const [signedIn, setSignedIn] = useState(false);

  const loadHistory = async (token: string) => {
    const response = await fetch(`${baseUrl}/api/student-accounts/me`, {
      headers: { Authorization: `Bearer ${token}` },
      cache: "no-store"
    });
    if (response.ok) {
      setHistory(await response.json());
      setSignedIn(true);
    }
  };

  useEffect(() => {
    const token = window.localStorage.getItem(TOKEN_KEY);
    if (token) void loadHistory(token);
  }, []);

  const submit = async (event: React.FormEvent) => {
    event.preventDefault();
    setBusy(true);
    setError(null);
    try {
      const path = mode === "login" ? "/api/student-accounts/login" : "/api/student-accounts/register";
      const body = mode === "login" ? { email, password } : { email, displayName: name, password };
      const response = await fetch(`${baseUrl}${path}`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
      });

      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        throw new Error(payload?.messages?.[0] ?? "راجع البيانات وحاول تاني");
      }

      const data = await response.json();
      window.localStorage.setItem(TOKEN_KEY, data.token);
      window.localStorage.setItem(NAME_KEY, data.displayName);
      setJustAuthed(true);
      await loadHistory(data.token);
    } catch (submitError) {
      setError(submitError instanceof Error ? submitError.message : "حصلت مشكلة، حاول تاني");
    } finally {
      setBusy(false);
    }
  };

  const signOut = () => {
    window.localStorage.removeItem(TOKEN_KEY);
    window.localStorage.removeItem(NAME_KEY);
    setSignedIn(false);
    setHistory(null);
  };

  return (
    <>
      <Header active="teachers" />
      <div className="container" style={{ padding: "34px 0 60px", maxWidth: 900 }}>
        {!signedIn || (explicitTab && !justAuthed) ? (
          <div className="account-card">
            <div className="acc-tabs">
              <button className={mode === "login" ? "on" : ""} onClick={() => setMode("login")} type="button">تسجيل الدخول</button>
              <button className={mode === "register" ? "on" : ""} onClick={() => setMode("register")} type="button">حساب جديد</button>
            </div>
            <form onSubmit={submit} className="acc-form">
              {mode === "register" && (
                <label>
                  اسمك
                  <input value={name} onChange={(e) => setName(e.target.value)} required minLength={3} />
                </label>
              )}
              <label>
                البريد الإلكتروني
                <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required dir="ltr" />
              </label>
              <label>
                كلمة السر
                <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required minLength={8} dir="ltr" />
              </label>
              {error && <p className="rf-error">{error}</p>}
              <button className="btn btn-green" type="submit" disabled={busy}>
                {busy ? "لحظة…" : mode === "login" ? "دخول" : "اعمل الحساب"}
              </button>
              {mode === "register" && (
                <p className="field-note">
                  هنبعت لك رسالة لتأكيد بريدك. لازم تأكده علشان تبعت طلبات أو تكتب تقييمات.
                </p>
              )}
            </form>
          </div>
        ) : (
          <>
            <div className="acc-head">
              <div>
                <h1>حساب {history?.displayName}</h1>
                <p className="muted" dir="ltr">{history?.email}</p>
              </div>
              <button className="btn ghost" type="button" onClick={signOut}>خروج</button>
            </div>

            <div className="panel">
              <h3>طلباتي</h3>
              {history && history.requests.length > 0 ? (
                history.requests.map((request) => (
                  <div className="acc-row" key={request.id}>
                    <div>
                      <Link href={`/teachers/${request.teacherSlug}`}><b>{request.teacherName}</b></Link>
                      <span className="muted"> · {new Date(request.createdAt).toLocaleDateString("ar-EG")}</span>
                    </div>
                    <span className={`rs-pill ${STATUS[request.status]?.tone ?? "wait"}`}>
                      {STATUS[request.status]?.label ?? request.status}
                    </span>
                  </div>
                ))
              ) : (
                <p className="muted">لسه مبعتش طلبات. اختار مدرس وابعت طلب من صفحته.</p>
              )}
            </div>

            <div className="panel">
              <h3>تقييماتي</h3>
              {history && history.reviews.length > 0 ? (
                history.reviews.map((review) => (
                  <div className="acc-row" key={review.id}>
                    <div>
                      <Link href={`/teachers/${review.teacherSlug}`}><b>{review.teacherName}</b></Link>
                      <span className="muted"> · {review.score}/5</span>
                      <p className="body" style={{ fontSize: 13 }}>{review.text}</p>
                    </div>
                  </div>
                ))
              ) : (
                <p className="muted">مفيش تقييمات لسه. التقييم بيفتح بعد حصة مؤكدة من الطرفين.</p>
              )}
            </div>
          </>
        )}
      </div>
      <Footer />
    </>
  );
}

export default function AccountPage() {
  return (
    <Suspense fallback={null}>
      <AccountContent />
    </Suspense>
  );
}
