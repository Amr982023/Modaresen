"use client";

import { Suspense, useEffect, useState } from "react";
import { useSearchParams } from "next/navigation";
import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";
import { formatDate, formatDateTime } from "@/lib/format";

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
  studentConfirmed: boolean;
  teacherConfirmed: boolean;
};

type ReviewRow = { id: string; teacherName: string; teacherSlug: string; score: number; text: string; createdAt: string };
type History = { displayName: string; email: string; requests: RequestRow[]; reviews: ReviewRow[] };

const STATUS: Record<string, { label: string; tone: string }> = {
  PendingTeacher: { label: "في انتظار موافقة المدرس", tone: "wait" },
  Accepted: { label: "المدرس قبل الطلب", tone: "ok" },
  Confirmed: { label: "الحصة اتأكدت من الطرفين", tone: "ok" },
  Declined: { label: "المدرس اعتذر", tone: "off" },
  Cancelled: { label: "ملغي", tone: "off" }
};

function AccountContent() {
  const [mode, setMode] = useState<"login" | "register" | "forgot">("login");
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
  const [openReview, setOpenReview] = useState<string | null>(null);
  const [reviewScore, setReviewScore] = useState(5);
  const [reviewText, setReviewText] = useState("");
  const [rowBusy, setRowBusy] = useState<string | null>(null);
  const [rowError, setRowError] = useState<string | null>(null);
  const [forgotSent, setForgotSent] = useState(false);
  const [newName, setNewName] = useState("");
  const [currentPassword, setCurrentPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [profileNotice, setProfileNotice] = useState<string | null>(null);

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

  const token = () => window.localStorage.getItem(TOKEN_KEY) ?? "";

  const sendForgot = async (event: React.FormEvent) => {
    event.preventDefault();
    setBusy(true);
    setError(null);
    try {
      await fetch(`${baseUrl}/api/student-accounts/forgot-password`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email })
      });
      setForgotSent(true);
    } catch {
      setError("حصلت مشكلة، حاول تاني");
    } finally {
      setBusy(false);
    }
  };

  const saveName = async (event: React.FormEvent) => {
    event.preventDefault();
    setBusy(true);
    setProfileNotice(null);
    setError(null);
    try {
      const response = await fetch(`${baseUrl}/api/student-accounts/me`, {
        method: "PUT",
        headers: { "Content-Type": "application/json", Authorization: `Bearer ${token()}` },
        body: JSON.stringify({ displayName: newName })
      });
      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        throw new Error(payload?.messages?.[0] ?? "تعذر حفظ الاسم");
      }
      window.localStorage.setItem(NAME_KEY, newName);
      setProfileNotice("اتحفظ الاسم الجديد.");
      await loadHistory(token());
    } catch (nameError) {
      setError(nameError instanceof Error ? nameError.message : "تعذر حفظ الاسم");
    } finally {
      setBusy(false);
    }
  };

  const savePassword = async (event: React.FormEvent) => {
    event.preventDefault();
    setBusy(true);
    setProfileNotice(null);
    setError(null);
    try {
      const response = await fetch(`${baseUrl}/api/student-accounts/change-password`, {
        method: "POST",
        headers: { "Content-Type": "application/json", Authorization: `Bearer ${token()}` },
        body: JSON.stringify({ currentPassword, newPassword })
      });
      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        throw new Error(payload?.messages?.[0] ?? "تعذر تغيير كلمة السر");
      }
      setCurrentPassword("");
      setNewPassword("");
      setProfileNotice("اتغيرت كلمة السر.");
    } catch (passwordError) {
      setError(passwordError instanceof Error ? passwordError.message : "تعذر تغيير كلمة السر");
    } finally {
      setBusy(false);
    }
  };

  const confirmLesson = async (requestId: string) => {
    setRowBusy(requestId);
    setRowError(null);
    try {
      const response = await fetch(`${baseUrl}/api/contact-requests/${requestId}/confirm`, {
        method: "POST",
        headers: { Authorization: `Bearer ${token()}` }
      });
      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        throw new Error(payload?.messages?.[0] ?? "تعذر تأكيد الحصة");
      }
      await loadHistory(token());
    } catch (confirmError) {
      setRowError(confirmError instanceof Error ? confirmError.message : "تعذر تأكيد الحصة");
    } finally {
      setRowBusy(null);
    }
  };

  const submitReview = async (event: React.FormEvent, requestId: string) => {
    event.preventDefault();
    setRowBusy(requestId);
    setRowError(null);
    try {
      const response = await fetch(`${baseUrl}/api/reviews`, {
        method: "POST",
        headers: { "Content-Type": "application/json", Authorization: `Bearer ${token()}` },
        body: JSON.stringify({ contactRequestId: requestId, score: reviewScore, text: reviewText })
      });
      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        throw new Error(payload?.messages?.[0] ?? "تعذر إرسال التقييم");
      }
      setOpenReview(null);
      setReviewText("");
      setReviewScore(5);
      await loadHistory(token());
    } catch (reviewError) {
      setRowError(reviewError instanceof Error ? reviewError.message : "تعذر إرسال التقييم");
    } finally {
      setRowBusy(null);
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
              <button className={mode !== "register" ? "on" : ""} onClick={() => setMode("login")} type="button">تسجيل الدخول</button>
              <button className={mode === "register" ? "on" : ""} onClick={() => setMode("register")} type="button">حساب جديد</button>
            </div>
            {mode === "forgot" ? (
              <form onSubmit={sendForgot} className="acc-form">
                <p className="field-note">اكتب بريدك وهنبعتلك رابط تختار منه كلمة سر جديدة.</p>
                <label>
                  البريد الإلكتروني
                  <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required dir="ltr" />
                </label>
                {forgotSent && <p className="admin-ok">لو البريد ده مسجل عندنا، رابط التغيير وصلك. بص على صندوق الوارد.</p>}
                {error && <p className="rf-error">{error}</p>}
                <button className="btn btn-green" type="submit" disabled={busy}>
                  {busy ? "لحظة…" : "ابعت رابط التغيير"}
                </button>
                <button className="btn ghost" type="button" onClick={() => setMode("login")}>
                  رجوع لتسجيل الدخول
                </button>
              </form>
            ) : (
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
              {mode === "login" && (
                <button className="link-btn" type="button" onClick={() => setMode("forgot")}>
                  نسيت كلمة السر؟
                </button>
              )}
            </form>
            )}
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

            {rowError && <p className="rf-error">{rowError}</p>}
            {profileNotice && <p className="admin-ok">{profileNotice}</p>}

            <div className="panel">
              <h3>بياناتك</h3>
              <form onSubmit={saveName} style={{ marginBottom: 18 }}>
                <label className="field-note" htmlFor="displayName">الاسم اللي بيظهر للمدرس</label>
                <input
                  className="finput"
                  id="displayName"
                  value={newName || (history?.displayName ?? "")}
                  onChange={(e) => setNewName(e.target.value)}
                  minLength={3}
                  required
                />
                <button className="btn btn-outline btn-sm" type="submit" disabled={busy} style={{ marginTop: 8 }}>
                  حفظ الاسم
                </button>
              </form>
              <form onSubmit={savePassword}>
                <label className="field-note" htmlFor="currentPassword">كلمة السر الحالية</label>
                <input
                  className="finput"
                  id="currentPassword"
                  type="password"
                  value={currentPassword}
                  onChange={(e) => setCurrentPassword(e.target.value)}
                  required
                  dir="ltr"
                />
                <label className="field-note" htmlFor="newPassword" style={{ marginTop: 8 }}>كلمة السر الجديدة</label>
                <input
                  className="finput"
                  id="newPassword"
                  type="password"
                  value={newPassword}
                  onChange={(e) => setNewPassword(e.target.value)}
                  required
                  minLength={8}
                  dir="ltr"
                />
                <button className="btn btn-outline btn-sm" type="submit" disabled={busy} style={{ marginTop: 8 }}>
                  تغيير كلمة السر
                </button>
              </form>
              <p className="field-note" style={{ marginTop: 12 }}>
                لحذف حسابك، كلّمنا على واتساب من رابط التواصل تحت، وبنحذف الحساب وبياناته.
              </p>
            </div>

            <div className="panel">
              <h3>طلباتي</h3>
              {!history ? (
                <p className="muted">بنجيب طلباتك…</p>
              ) : history.requests.length > 0 ? (
                history.requests.map((request) => (
                  <div key={request.id} style={{ borderTop: "1px solid var(--line)", paddingTop: 12, marginTop: 12 }}>
                    <div className="acc-row" style={{ borderTop: "none", marginTop: 0, paddingTop: 0 }}>
                      <div>
                        <Link href={`/teachers/${request.teacherSlug}`}><b>{request.teacherName}</b></Link>
                        <span className="muted"> · {formatDate(request.createdAt)}</span>
                        <div><Link className="link-btn" href={`/account/requests/${request.id}`}>تفاصيل الطلب</Link></div>
                      </div>
                      <span className={`rs-pill ${STATUS[request.status]?.tone ?? "wait"}`}>
                        {STATUS[request.status]?.label ?? request.status}
                      </span>
                    </div>

                    {request.status === "Accepted" && !request.studentConfirmed && (
                      <div style={{ marginTop: 8 }}>
                        <p className="field-note">المدرس قبل الطلب. لما الحصة تحصل، أكدها من هنا.</p>
                        <button
                          className="btn btn-green btn-sm"
                          type="button"
                          onClick={() => confirmLesson(request.id)}
                          disabled={rowBusy === request.id}
                        >
                          {rowBusy === request.id ? "…" : "الحصة حصلت"}
                        </button>
                      </div>
                    )}

                    {request.status === "Accepted" && request.studentConfirmed && (
                      <p className="field-note" style={{ marginTop: 8 }}>
                        أنت أكدت الحصة، مستنيين المدرس يأكدها. التقييم بيفتح لما الطرفين يأكدوا.
                      </p>
                    )}

                    {request.status === "Confirmed" && request.canReview && (
                      <div style={{ marginTop: 8 }}>
                        {openReview === request.id ? (
                          <form onSubmit={(event) => submitReview(event, request.id)}>
                            <label className="field-note" htmlFor={`score-${request.id}`}>تقييمك</label>
                            <select
                              className="finput"
                              id={`score-${request.id}`}
                              value={reviewScore}
                              onChange={(event) => setReviewScore(Number(event.target.value))}
                            >
                              <option value={5}>5 — ممتاز</option>
                              <option value={4}>4 — كويس جدًا</option>
                              <option value={3}>3 — كويس</option>
                              <option value={2}>2 — مقبول</option>
                              <option value={1}>1 — ضعيف</option>
                            </select>
                            <textarea
                              className="finput"
                              rows={3}
                              placeholder="اكتب تجربتك مع المدرس"
                              value={reviewText}
                              onChange={(event) => setReviewText(event.target.value)}
                              required
                              minLength={10}
                              style={{ marginTop: 8 }}
                            />
                            <div style={{ display: "flex", gap: 8, marginTop: 8 }}>
                              <button className="btn btn-green btn-sm" type="submit" disabled={rowBusy === request.id}>
                                {rowBusy === request.id ? "…" : "أرسل التقييم"}
                              </button>
                              <button className="btn ghost btn-sm" type="button" onClick={() => setOpenReview(null)}>
                                إلغاء
                              </button>
                            </div>
                          </form>
                        ) : (
                          <button className="btn btn-outline btn-sm" type="button" onClick={() => setOpenReview(request.id)}>
                            اكتب تقييم
                          </button>
                        )}
                      </div>
                    )}

                    {request.status === "Confirmed" && request.hasReview && (
                      <p className="field-note" style={{ marginTop: 8 }}>شكرًا، تقييمك وصل وبيظهر على ملف المدرس.</p>
                    )}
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
