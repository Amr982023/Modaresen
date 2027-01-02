"use client";

import { useCallback, useEffect, useState } from "react";
import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";
import FeaturedPackage from "@/components/FeaturedPackage";
import TeacherDocuments from "@/components/TeacherDocuments";
import { formatDate, formatDateTime } from "@/lib/format";

const API = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");
const TOKEN_KEY = "modaresen.teacher.token";

type Json = Record<string, any>;

type Lookup = { id: number; name: string };
type Price = {
  subjectId: number;
  subjectName: string;
  gradeId: number;
  gradeName: string;
  areaId: number;
  areaName: string;
  mode: number;
  modeName: string;
  pricePerHour: number;
};
type Video = { id: string; videoId: string; title: string };
type RequestRow = {
  id: string;
  studentName: string;
  subjectName: string;
  gradeName: string;
  areaName: string;
  modeName: string;
  status: string;
  createdAt: string;
  studentConfirmed?: boolean;
  teacherConfirmed?: boolean;
};

const STATUS_LABEL: Record<string, string> = {
  PendingReview: "منتظر مراجعة الإدارة",
  Approved: "معتمد وظاهر للطلبة",
  Rejected: "مرفوض",
  Suspended: "موقوف",
};

const STATUS_NOTE: Record<string, string> = {
  PendingReview: "ملفك اتراجع من الإدارة قبل ما يظهر في البحث. تقدر تكمّل بياناتك وأسعارك دلوقتي.",
  Approved: "ملفك ظاهر للطلبة في البحث.",
  Rejected: "الإدارة رفضت نشر الملف. راجع السبب تحت وعدّل بياناتك.",
  Suspended: "الملف موقوف مؤقتًا. كلّم الإدارة.",
};

const REQUEST_STATUS: Record<string, string> = {
  PendingTeacher: "منتظر ردك",
  Accepted: "قبلت الطلب",
  Confirmed: "الطالب أكد الحصة",
  Declined: "معتذر",
  Cancelled: "ملغي",
  Closed: "مغلق",
};

export default function TeacherAreaPage() {
  const [token, setToken] = useState<string | null>(null);
  const [mode, setMode] = useState<"login" | "register" | "forgot">("login");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [profile, setProfile] = useState<Json | null>(null);
  const [requests, setRequests] = useState<RequestRow[]>([]);
  const [areas, setAreas] = useState<Lookup[]>([]);
  const [subjects, setSubjects] = useState<Lookup[]>([]);
  const [grades, setGrades] = useState<Lookup[]>([]);
  const [forgotSent, setForgotSent] = useState(false);
  const [currentPassword, setCurrentPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");

  useEffect(() => {
    const stored = window.localStorage.getItem(TOKEN_KEY);
    if (stored) setToken(stored);
  }, []);

  const call = useCallback(
    async (path: string, init: RequestInit = {}) => {
      const response = await fetch(`${API}${path}`, {
        ...init,
        headers: {
          "Content-Type": "application/json",
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
          ...(init.headers ?? {}),
        },
      });
      if (response.status === 401 && token) {
        window.localStorage.removeItem(TOKEN_KEY);
        setToken(null);
        throw new Error("انتهت الجلسة، سجّل الدخول تاني");
      }
      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        throw new Error(payload?.messages?.[0] ?? payload?.title ?? `فشل الطلب (${response.status})`);
      }
      if (response.status === 204) return null;
      return (await response.json()) as Json;
    },
    [token],
  );

  const load = useCallback(async () => {
    if (!token) return;
    setBusy(true);
    setError("");
    try {
      const [me, myRequests] = await Promise.all([
        call("/api/teacher-accounts/me"),
        call("/api/teacher-accounts/requests"),
      ]);
      setProfile(me);
      setRequests(Array.isArray(myRequests) ? myRequests : []);
    } catch (e) {
      setError(e instanceof Error ? e.message : "حصلت مشكلة");
    } finally {
      setBusy(false);
    }
  }, [call, token]);

  useEffect(() => {
    void load();
  }, [load]);

  useEffect(() => {
    fetch(`${API}/api/lookups`)
      .then((r) => (r.ok ? r.json() : null))
      .then((data) => {
        if (!data) return;
        setSubjects(data.subjects ?? []);
        setGrades(data.grades ?? []);
        setAreas(data.areas ?? []);
      })
      .catch(() => undefined);
  }, []);

  const sendForgot = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setBusy(true);
    setError("");
    try {
      await call("/api/teacher-accounts/forgot-password", {
        method: "POST",
        body: JSON.stringify({ email: form.get("email") }),
      });
      setForgotSent(true);
    } catch (e) {
      setError(e instanceof Error ? e.message : "تعذر إرسال الرابط");
    } finally {
      setBusy(false);
    }
  };

  const changePassword = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    setNotice("");
    try {
      await call("/api/teacher-accounts/change-password", {
        method: "POST",
        body: JSON.stringify({ currentPassword, newPassword }),
      });
      setCurrentPassword("");
      setNewPassword("");
      setNotice("اتغيرت كلمة السر.");
    } catch (e) {
      setError(e instanceof Error ? e.message : "تعذر تغيير كلمة السر");
    } finally {
      setBusy(false);
    }
  };

  const resendVerification = async () => {
    setBusy(true);
    setError("");
    setNotice("");
    try {
      await call("/api/teacher-accounts/resend-verification", { method: "POST", body: "{}" });
      setNotice("بعتنالك رابط تأكيد البريد. افتحه في أقرب وقت.");
    } catch (e) {
      setError(e instanceof Error ? e.message : "تعذر إرسال رابط التأكيد");
    } finally {
      setBusy(false);
    }
  };

  const submitAuth = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setBusy(true);
    setError("");
    try {
      if (mode === "register") {
        await call("/api/teacher-accounts/register", {
          method: "POST",
          body: JSON.stringify({
            name: form.get("name"),
            email: form.get("email"),
            password: form.get("password"),
            phone: form.get("phone"),
            headline: form.get("headline"),
            homeAreaId: Number(form.get("homeAreaId")),
            bio: form.get("bio"),
          }),
        });
      }
      const login = await call("/api/teacher-accounts/login", {
        method: "POST",
        body: JSON.stringify({ email: form.get("email"), password: form.get("password") }),
      });
      if (!login?.token) {
        throw new Error("تعذر الدخول، جرب تاني");
      }
      window.localStorage.setItem(TOKEN_KEY, login.token);
      setToken(login.token);
      setNotice(mode === "register" ? "اتعمل الحساب، وملفك في انتظار مراجعة الإدارة." : "");
    } catch (e) {
      setError(e instanceof Error ? e.message : "تعذر الدخول");
    } finally {
      setBusy(false);
    }
  };

  const saveProfile = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setBusy(true);
    setError("");
    try {
      await call("/api/teacher-accounts/profile", {
        method: "PUT",
        body: JSON.stringify({
          headline: form.get("headline"),
          bio: form.get("bio"),
          yearsExperience: Number(form.get("yearsExperience")),
          availableNow: form.get("availableNow") === "on",
          homeAreaId: Number(form.get("homeAreaId")),
          photoUrl: form.get("photoUrl"),
        }),
      });
      setNotice("اتحفظت بيانات الملف.");
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل الحفظ");
    } finally {
      setBusy(false);
    }
  };

  const savePhone = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setBusy(true);
    setError("");
    try {
      await call("/api/teacher-accounts/settings", {
        method: "PUT",
        body: JSON.stringify({ phone: form.get("phone"), phoneVisibility: form.get("phoneVisibility") }),
      });
      setNotice("اتحفظ رقم الموبايل وإعداد ظهوره.");
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل الحفظ");
    } finally {
      setBusy(false);
    }
  };

  const addPrice = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setBusy(true);
    setError("");
    try {
      await call("/api/teacher-accounts/prices", {
        method: "POST",
        body: JSON.stringify({
          subjectId: Number(form.get("subjectId")),
          gradeId: Number(form.get("gradeId")),
          areaId: Number(form.get("areaId")),
          mode: Number(form.get("mode")),
          pricePerHour: Number(form.get("pricePerHour")),
        }),
      });
      setNotice("اتحفظ السعر.");
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل حفظ السعر");
    } finally {
      setBusy(false);
    }
  };

  const removePrice = async (price: Price) => {
    setBusy(true);
    setError("");
    try {
      await call(
        `/api/teacher-accounts/prices?subjectId=${price.subjectId}&gradeId=${price.gradeId}&areaId=${price.areaId}&mode=${price.mode}`,
        { method: "DELETE" },
      );
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل حذف السعر");
    } finally {
      setBusy(false);
    }
  };

  const addVideo = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setBusy(true);
    setError("");
    try {
      await call("/api/teacher-accounts/videos", {
        method: "POST",
        body: JSON.stringify({ url: form.get("url"), title: form.get("title") }),
      });
      setNotice("اتضاف الفيديو.");
      (event.target as HTMLFormElement).reset();
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل إضافة الفيديو");
    } finally {
      setBusy(false);
    }
  };

  const removeVideo = async (id: string) => {
    setBusy(true);
    try {
      await call(`/api/teacher-accounts/videos/${id}`, { method: "DELETE" });
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل حذف الفيديو");
    } finally {
      setBusy(false);
    }
  };

  const acceptRequest = async (id: string) => {
    setBusy(true);
    try {
      await call(`/api/contact-requests/${id}/accept`, { method: "POST", body: "{}" });
      setNotice("قبلت الطلب، ورقمك بقى ظاهر للطالب.");
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل قبول الطلب");
    } finally {
      setBusy(false);
    }
  };

  const confirmLesson = async (id: string) => {
    setBusy(true);
    try {
      await call(`/api/contact-requests/${id}/teacher-confirm`, { method: "POST", body: "{}" });
      setNotice("سجلت إن الحصة حصلت. لما الطالب يأكد كمان، التقييم بيفتح.");
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل تأكيد الحصة");
    } finally {
      setBusy(false);
    }
  };

  if (!token) {
    return (
      <>
        <Header active="for-teachers" />
        <main className="container" style={{ maxWidth: 560, padding: "36px 0 60px" }}>
          <div className="panel">
            <h3 style={{ justifyContent: "center", marginBottom: 6 }}>منطقة المدرس</h3>
            <p className="body" style={{ textAlign: "center", marginBottom: 16 }}>
              سجّل ملفك كمدرس، وحدّد أسعارك وموادك، وتابع الطلبات اللي توصلك.
            </p>
            <div className="tabs" style={{ justifyContent: "center", borderBottom: 0 }}>
              <button className={`tab ${mode !== "register" ? "on" : ""}`} onClick={() => setMode("login")}>
                تسجيل الدخول
              </button>
              <button className={`tab ${mode === "register" ? "on" : ""}`} onClick={() => setMode("register")}>
                حساب جديد
              </button>
            </div>
            {mode === "forgot" ? (
              <form onSubmit={sendForgot}>
                <p className="field-note" style={{ marginBottom: 10 }}>
                  اكتب بريدك وهنبعتلك رابط تختار منه كلمة سر جديدة.
                </p>
                <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px", marginBottom: 10 }}>
                  <label className="field-note">البريد الإلكتروني</label>
                  <input className="finput" name="email" type="email" required dir="ltr" />
                </div>
                {forgotSent && <p className="admin-ok">لو البريد ده مسجل عندنا، رابط التغيير وصلك.</p>}
                {error && <p className="admin-alert">{error}</p>}
                <button className="btn btn-green" type="submit" disabled={busy} style={{ width: "100%" }}>
                  {busy ? "..." : "ابعت رابط التغيير"}
                </button>
                <button className="btn ghost" type="button" onClick={() => setMode("login")} style={{ width: "100%", marginTop: 8 }}>
                  رجوع لتسجيل الدخول
                </button>
              </form>
            ) : (
            <form onSubmit={submitAuth}>
              {mode === "register" && (
                <>
                  <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px", marginBottom: 10 }}>
                    <label className="field-note">الاسم</label>
                    <input className="finput" name="name" required />
                  </div>
                  <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px", marginBottom: 10 }}>
                    <label className="field-note">رقم الموبايل</label>
                    <input className="finput" name="phone" inputMode="tel" required placeholder="01000000000" />
                  </div>
                  <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px", marginBottom: 10 }}>
                    <label className="field-note">بتدرّس إيه</label>
                    <input className="finput" name="headline" placeholder="مدرس رياضيات للثانوي" />
                  </div>
                  <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px", marginBottom: 10 }}>
                    <label className="field-note">المنطقة</label>
                    <select className="finput" name="homeAreaId" required defaultValue="">
                      <option value="" disabled>
                        اختار المنطقة
                      </option>
                      {areas.map((area) => (
                        <option key={area.id} value={area.id}>
                          {area.name}
                        </option>
                      ))}
                    </select>
                  </div>
                  <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px", marginBottom: 10 }}>
                    <label className="field-note">نبذة (اختياري)</label>
                    <textarea className="finput" name="bio" rows={3} />
                  </div>
                </>
              )}
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px", marginBottom: 10 }}>
                <label className="field-note">البريد الإلكتروني</label>
                <input className="finput" name="email" type="email" required />
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px", marginBottom: 12 }}>
                <label className="field-note">كلمة السر</label>
                <input className="finput" name="password" type="password" required minLength={8} />
              </div>
              {error && <p className="admin-alert">{error}</p>}
              <button className="btn btn-green" type="submit" disabled={busy} style={{ width: "100%" }}>
                {busy ? "..." : mode === "register" ? "أنشئ الحساب" : "دخول"}
              </button>
              {mode === "login" && (
                <button className="link-btn" type="button" onClick={() => setMode("forgot")} style={{ marginTop: 10 }}>
                  نسيت كلمة السر؟
                </button>
              )}
            </form>
            )}
          </div>
        </main>
        <Footer />
      </>
    );
  }

  const status = profile?.publicationStatus ?? "PendingReview";
  const prices: Price[] = profile?.prices ?? [];
  const videos: Video[] = profile?.videos ?? [];

  return (
    <>
      <Header active="for-teachers" />
      <main className="container" style={{ padding: "24px 0 60px" }}>
        <div className="panel">
          <h3>
            {profile?.name ?? "..."}
            <span className="side">ملفك كمدرس</span>
          </h3>
          <p className="body">
            <b>{STATUS_LABEL[status] ?? status}</b>
            {" — "}
            {STATUS_NOTE[status] ?? ""}
          </p>
          {status === "Rejected" && profile?.rejectionReason && (
            <p className="admin-alert">سبب الرفض: {profile.rejectionReason}</p>
          )}
          {profile && profile.emailVerified === false && (
            <p className="demo-note">
              بريدك ({profile.email}) لسه مش متأكد.{" "}
              <button className="link-btn" type="button" onClick={resendVerification} disabled={busy}>
                ابعت رابط التأكيد
              </button>
            </p>
          )}
          {status === "Approved" && profile?.slug ? (
            <p className="demo-note">
              <Link href={`/teachers/${profile.slug}`}>شوف ملفك زي ما الطالب بيشوفه</Link>
            </p>
          ) : (
            <p className="demo-note">
              المعاينة زي ما الطالب بيشوفها بتفتح بعد ما الإدارة تعتمد ملفك. لحد ساعتها شوف بياناتك وأسعارك هنا.
            </p>
          )}
          {error && <p className="admin-alert">{error}</p>}
          {notice && <p className="admin-ok">{notice}</p>}
          {busy && <p className="demo-note">...جارٍ التنفيذ</p>}
        </div>

        <div className="panel">
          <h3>بيانات الملف</h3>
          <form onSubmit={saveProfile}>
            <div className="admin-grid2">
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">العنوان التعريفي</label>
                <input className="finput" name="headline" defaultValue={profile?.headline ?? ""} />
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">سنوات الخبرة</label>
                <input className="finput" name="yearsExperience" type="number" min={0} defaultValue={profile?.yearsExperience ?? 0} />
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">المنطقة</label>
                <select className="finput" name="homeAreaId" defaultValue={String(profile?.homeAreaId ?? "")}>
                  {areas.map((area) => (
                    <option key={area.id} value={area.id}>
                      {area.name}
                    </option>
                  ))}
                </select>
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">رابط الصورة</label>
                <input className="finput" name="photoUrl" defaultValue={profile?.photoUrl ?? ""} />
              </div>
            </div>
            <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px", marginTop: 10 }}>
              <label className="field-note">نبذة</label>
              <textarea className="finput" name="bio" rows={4} defaultValue={profile?.bio ?? ""} />
            </div>
            <label className="admin-check">
              <input type="checkbox" name="availableNow" defaultChecked={Boolean(profile?.availableNow)} />
              متاح لاستقبال طلبات دلوقتي
            </label>
            <button className="btn btn-green" type="submit" disabled={busy}>
              حفظ البيانات
            </button>
          </form>
        </div>

        <div className="panel">
          <h3>رقم الموبايل وظهوره</h3>
          <form onSubmit={savePhone}>
            <div className="admin-grid2">
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">الرقم</label>
                <input className="finput" name="phone" inputMode="tel" defaultValue={profile?.phone ?? ""} required />
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">يظهر إمتى</label>
                <select className="finput" name="phoneVisibility" defaultValue={profile?.phoneVisibility ?? "AfterAccept"}>
                  <option value="AfterAccept">بعد ما أقبل طلب الطالب</option>
                  <option value="Public">ظاهر للكل على الملف</option>
                </select>
              </div>
            </div>
            <p className="demo-note">الافتراضي إن الرقم ميظهرش غير بعد قبول الطلب.</p>
            <button className="btn btn-green" type="submit" disabled={busy}>
              حفظ الرقم
            </button>
          </form>
        </div>

        <div className="panel">
          <h3>المواد والأسعار ({prices.length})</h3>
          {prices.length === 0 && <p className="demo-note">مفيش أسعار لسه. من غير سعر الملف مش بيظهر في البحث.</p>}
          <div className="price-tiles">
            {prices.map((price) => (
              <div className="ptile" key={`${price.subjectId}-${price.gradeId}-${price.areaId}-${price.mode}`}>
                <div className="s">{price.subjectName}</div>
                <div className="g">{price.gradeName}</div>
                <div className="a">
                  {price.areaName} · {price.modeName}
                </div>
                <div className="p">
                  {price.pricePerHour} <small>ج/ساعة</small>
                </div>
                <button className="btn btn-outline btn-sm" onClick={() => removePrice(price)} disabled={busy}>
                  حذف
                </button>
              </div>
            ))}
          </div>
          <form onSubmit={addPrice} style={{ marginTop: 14 }}>
            <div className="admin-grid2">
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">المادة</label>
                <select className="finput" name="subjectId" required defaultValue="">
                  <option value="" disabled>
                    اختار
                  </option>
                  {subjects.map((s) => (
                    <option key={s.id} value={s.id}>
                      {s.name}
                    </option>
                  ))}
                </select>
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">المرحلة</label>
                <select className="finput" name="gradeId" required defaultValue="">
                  <option value="" disabled>
                    اختار
                  </option>
                  {grades.map((g) => (
                    <option key={g.id} value={g.id}>
                      {g.name}
                    </option>
                  ))}
                </select>
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">المنطقة</label>
                <select className="finput" name="areaId" required defaultValue="">
                  <option value="" disabled>
                    اختار
                  </option>
                  {areas.map((a) => (
                    <option key={a.id} value={a.id}>
                      {a.name}
                    </option>
                  ))}
                </select>
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">نوع التدريس</label>
                <select className="finput" name="mode" defaultValue="1">
                  <option value="1">حضوري</option>
                  <option value="2">أونلاين</option>
                </select>
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">السعر في الساعة (جنيه)</label>
                <input className="finput" name="pricePerHour" type="number" min={1} step={5} required />
              </div>
            </div>
            <button className="btn btn-green" type="submit" disabled={busy} style={{ marginTop: 10 }}>
              إضافة السعر
            </button>
          </form>
        </div>

        <div className="panel">
          <h3>فيديوهات الشرح ({videos.length})</h3>
          {videos.length === 0 && <p className="demo-note">ضيف لينك يوتيوب لفيديو من شرحك، بيظهر على ملفك.</p>}
          <ul className="admin-feed">
            {videos.map((video) => (
              <li key={video.id}>
                <b>{video.title || video.videoId}</b>
                <span>
                  <a href={`https://www.youtube.com/watch?v=${video.videoId}`} target="_blank" rel="noreferrer">
                    يوتيوب
                  </a>
                </span>
                <button className="btn btn-outline btn-sm" onClick={() => removeVideo(video.id)} disabled={busy}>
                  حذف
                </button>
              </li>
            ))}
          </ul>
          <form onSubmit={addVideo} style={{ marginTop: 10 }}>
            <div className="admin-grid2">
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">لينك الفيديو</label>
                <input className="finput" name="url" placeholder="https://youtu.be/..." required />
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">العنوان (اختياري)</label>
                <input className="finput" name="title" />
              </div>
            </div>
            <button className="btn btn-green" type="submit" disabled={busy} style={{ marginTop: 10 }}>
              إضافة فيديو
            </button>
          </form>
        </div>

        <TeacherDocuments />

        <div className="panel">
          <h3>الحساب وكلمة السر</h3>
          <p className="demo-note">
            البريد: <span dir="ltr">{profile?.email}</span>
            {profile?.emailVerified ? " · متأكد" : " · لسه مش متأكد"}
          </p>
          <form onSubmit={changePassword}>
            <div className="admin-grid2">
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">كلمة السر الحالية</label>
                <input
                  className="finput"
                  type="password"
                  value={currentPassword}
                  onChange={(e) => setCurrentPassword(e.target.value)}
                  required
                  dir="ltr"
                />
              </div>
              <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                <label className="field-note">كلمة السر الجديدة</label>
                <input
                  className="finput"
                  type="password"
                  value={newPassword}
                  onChange={(e) => setNewPassword(e.target.value)}
                  required
                  minLength={8}
                  dir="ltr"
                />
              </div>
            </div>
            <button className="btn btn-outline" type="submit" disabled={busy} style={{ marginTop: 10 }}>
              تغيير كلمة السر
            </button>
          </form>
        </div>

        <FeaturedPackage token={token} />

        <div className="panel">
          <h3>الطلبات ({requests.length})</h3>
          {requests.length === 0 && <p className="demo-note">مفيش طلبات لسه.</p>}
          <div className="admin-scroll">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>الطالب</th>
                  <th>المادة</th>
                  <th>المرحلة</th>
                  <th>المنطقة</th>
                  <th>الحالة</th>
                  <th>التاريخ</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {requests.map((row) => (
                  <tr key={row.id}>
                    <td>{row.studentName}</td>
                    <td>{row.subjectName}</td>
                    <td>{row.gradeName}</td>
                    <td>{row.areaName}</td>
                    <td>{REQUEST_STATUS[row.status] ?? row.status}</td>
                    <td>{formatDate(row.createdAt)}</td>
                    <td>
                      {row.status === "PendingTeacher" && (
                        <button className="btn btn-green btn-sm" onClick={() => acceptRequest(row.id)} disabled={busy}>
                          قبول
                        </button>
                      )}
                      {row.status === "Accepted" && !row.teacherConfirmed && (
                        <button className="btn btn-outline btn-sm" onClick={() => confirmLesson(row.id)} disabled={busy}>
                          الحصة حصلت
                        </button>
                      )}
                      {row.status === "Accepted" && row.teacherConfirmed && (
                        <span className="demo-note">مستني تأكيد الطالب</span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        <p className="demo-note">
          <button
            className="btn btn-outline btn-sm"
            onClick={() => {
              window.localStorage.removeItem(TOKEN_KEY);
              setToken(null);
            }}
          >
            خروج
          </button>
        </p>
      </main>
      <Footer />
    </>
  );
}
