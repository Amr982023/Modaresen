"use client";

import { useCallback, useEffect, useState } from "react";
import Link from "next/link";
import Logo from "@/components/Logo";

const API = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");
const TOKEN_KEY = "modaresen.admin.token";
const NAME_KEY = "modaresen.admin.name";

type Json = Record<string, any>;

const TABS = [
  { key: "overview", label: "نظرة عامة" },
  { key: "teachers", label: "المدرسين" },
  { key: "requests", label: "الطلبات" },
  { key: "reviews", label: "التقييمات" },
  { key: "fees", label: "الاشتراكات" },
  { key: "featured", label: "الباقات المميزة" },
  { key: "documents", label: "التوثيق" },
  { key: "ips", label: "الحجب" },
  { key: "audit", label: "السجل" },
] as const;

type TabKey = (typeof TABS)[number]["key"];

const STATUS_AR: Record<string, string> = {
  Approved: "معتمد",
  PendingReview: "منتظر المراجعة",
  Rejected: "مرفوض",
  Suspended: "موقوف",
  PendingTeacher: "منتظر رد المدرس",
  Accepted: "المدرس قبل",
  Confirmed: "الحصة اتأكدت",
  Declined: "المدرس اعتذر",
  Cancelled: "ملغي",
  Closed: "مغلق",
  Due: "مستحق",
  Paid: "مدفوع",
  Waived: "معفي",
  PendingPayment: "مستني التحويل",
  Active: "نشط",
  Expired: "منتهي",
  none: "—",
};

const ar = (value: string | null | undefined) => (value ? STATUS_AR[value] ?? value : "—");

const PUBLICATION = STATUS_AR;

export default function AdminPage() {
  const [token, setToken] = useState<string | null>(null);
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const [tab, setTab] = useState<TabKey>("overview");
  const [data, setData] = useState<Json | null>(null);
  const [rows, setRows] = useState<Json[]>([]);
  const [areas, setAreas] = useState<{ id: number; name: string }[]>([]);
  const [teachers, setTeachers] = useState<Json[]>([]);
  const [notice, setNotice] = useState("");
  const [page, setPage] = useState(1);
  const [query, setQuery] = useState("");
  const [total, setTotal] = useState<number | null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const stored = window.localStorage.getItem(TOKEN_KEY);
    if (stored) {
      setToken(stored);
      setName(window.localStorage.getItem(NAME_KEY) ?? "");
    }
  }, []);

  const call = useCallback(
    async (path: string, init: RequestInit = {}) => {
      const response = await fetch(`${API}${path}`, {
        ...init,
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`,
          ...(init.headers ?? {}),
        },
      });

      if (response.status === 401) {
        window.localStorage.removeItem(TOKEN_KEY);
        setToken(null);
        throw new Error("انتهت الجلسة، سجّل الدخول تاني");
      }

      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        const message = payload?.messages?.[0] ?? payload?.title ?? `فشل الطلب (${response.status})`;
        throw new Error(message);
      }

      if (response.status === 204) return null;
      return (await response.json()) as Json;
    },
    [token],
  );

  const load = useCallback(async () => {
    if (!token) return;
    setBusy(true);
    setLoading(true);
    setError("");
    const q = query.trim();
    const paged = q ? `&q=${encodeURIComponent(q)}` : "";
    try {
      if (tab === "overview") {
        const [overview, audit] = await Promise.all([call("/api/admin/overview"), call("/api/admin/audit?take=8")]);
        setData({ ...overview, audit: Array.isArray(audit) ? audit : [] });
        setRows([]);
      } else if (tab === "teachers") {
        const [result, lookups] = await Promise.all([
          call(`/api/admin/teachers?page=${page}&pageSize=25${paged}`),
          call("/api/admin/lookups"),
        ]);
        setRows(result?.items ?? []);
        setTotal(typeof result?.total === "number" ? result.total : (result?.items?.length ?? 0));
        setAreas(Array.isArray(lookups?.areas) ? lookups.areas : []);
      } else if (tab === "requests") {
        const result = await call(`/api/admin/contact-requests?page=${page}&pageSize=25${paged}`);
        setRows(result?.items ?? []);
        setTotal(typeof result?.total === "number" ? result.total : (result?.items?.length ?? 0));
      } else if (tab === "reviews") {
        const result = await call(`/api/admin/reviews?page=${page}&pageSize=25${paged}`);
        setRows(result?.items ?? []);
        setTotal(typeof result?.total === "number" ? result.total : (result?.items?.length ?? 0));
      } else if (tab === "featured") {
        const [featured, teacherList] = await Promise.all([
          call("/api/admin/featured"),
          call("/api/admin/teachers?pageSize=50"),
        ]);
        setData(featured);
        setTeachers(teacherList?.items ?? []);
        setRows([]);
      } else if (tab === "fees") {
        const [fees, periods] = await Promise.all([call("/api/admin/fees"), call("/api/admin/fees/periods")]);
        setData({ periods });
        setRows(Array.isArray(fees) ? fees : []);
      } else if (tab === "documents") {
        const result = await call("/api/admin/documents");
        setRows(Array.isArray(result) ? result : []);
        setTotal(null);
      } else if (tab === "ips") {
        const result = await call("/api/admin/blocked-ips");
        setRows(Array.isArray(result) ? result : []);
      } else if (tab === "audit") {
        const result = await call("/api/admin/audit?take=50");
        setRows(Array.isArray(result) ? result : []);
      }
    } catch (e) {
      setError(e instanceof Error ? e.message : "حصلت مشكلة");
    } finally {
      setBusy(false);
      setLoading(false);
    }
  }, [call, tab, token, page, query]);

  useEffect(() => {
    setPage(1);
    setQuery("");
    setTotal(null);
  }, [tab]);

  useEffect(() => {
    void load();
  }, [load]);

  const signIn = async (event: React.FormEvent) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    try {
      const response = await fetch(`${API}/api/admin/auth/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password }),
      });
      if (!response.ok) throw new Error("البريد أو كلمة السر غير صحيحة");
      const body = (await response.json()) as Json;
      window.localStorage.setItem(TOKEN_KEY, body.token);
      window.localStorage.setItem(NAME_KEY, body.displayName ?? "");
      setToken(body.token);
      setName(body.displayName ?? "");
      setPassword("");
    } catch (e) {
      setError(e instanceof Error ? e.message : "تعذر الدخول");
    } finally {
      setBusy(false);
    }
  };

  const act = async (label: string, path: string, init: RequestInit) => {
    setBusy(true);
    setError("");
    setNotice("");
    try {
      await call(path, init);
      setNotice(`${label} تم`);
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل الإجراء");
    } finally {
      setBusy(false);
    }
  };

  const post = (path: string, body?: Json) =>
    act("التنفيذ", path, { method: "POST", body: JSON.stringify(body ?? {}) });

  const reviewDocument = async (id: string, approved: boolean) => {
    setBusy(true);
    setError("");
    setNotice("");
    try {
      await call(`/api/admin/documents/${id}/review`, {
        method: "POST",
        body: JSON.stringify({ approved, note: approved ? "اعتماد من مراجعة المستندات" : "المستند مش واضح" }),
      });
      setNotice(approved ? "اتعتمد المستند، والتوثيق اتحدّث على ملف المدرس." : "اترفض المستند.");
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل مراجعة المستند");
    } finally {
      setBusy(false);
    }
  };

  const openDocument = async (id: string) => {
    setError("");
    try {
      const response = await fetch(`${API}/api/admin/documents/${id}/file`, {
        headers: { Authorization: `Bearer ${token}` },
      });
      if (!response.ok) {
        throw new Error("تعذر فتح الملف");
      }
      const blob = await response.blob();
      window.open(URL.createObjectURL(blob), "_blank");
    } catch (e) {
      setError(e instanceof Error ? e.message : "تعذر فتح الملف");
    }
  };

  const createTeacher = async (body: Json) => {
    setBusy(true);
    setError("");
    setNotice("");
    try {
      const created = await call("/api/admin/teachers", { method: "POST", body: JSON.stringify(body) });
      setNotice(`تم إنشاء المدرس، والملف جاهز للمراجعة والاعتماد. الرابط: /teachers/${created?.slug ?? ""}`);
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "فشل إنشاء المدرس");
    } finally {
      setBusy(false);
    }
  };

  if (!token) {
    return (
      <main className="container" style={{ maxWidth: 460, padding: "60px 0" }}>
        <div className="panel">
          <h3 style={{ justifyContent: "center", marginBottom: 16 }}>لوحة تحكم مدرسين بورسعيد</h3>
          <form onSubmit={signIn}>
            <div className="field">
              <label>البريد الإلكتروني</label>
              <input className="finput" type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
            </div>
            <div className="field">
              <label>كلمة السر</label>
              <input className="finput" type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
            </div>
            {error && <p className="demo-note" style={{ color: "#b42318" }}>{error}</p>}
            <button className="btn btn-green" type="submit" disabled={busy} style={{ width: "100%", justifyContent: "center" }}>
              {busy ? "..." : "دخول"}
            </button>
          </form>
          <p className="demo-note" style={{ marginTop: 12 }}>
            <Link href="/">رجوع للموقع</Link>
          </p>
        </div>
      </main>
    );
  }

  return (
    <main className="admin-shell">
      <header className="admin-bar">
        <div className="container admin-bar-in">
          <Link href="/" aria-label="مدرسين بورسعيد"><Logo /></Link>
          <div className="admin-who">
            <span>{name || "مدير المنصة"}</span>
            <button
              className="btn btn-outline btn-sm"
              onClick={() => {
                window.localStorage.removeItem(TOKEN_KEY);
                setToken(null);
              }}
            >
              خروج
            </button>
          </div>
        </div>
      </header>

      <div className="container" style={{ paddingTop: 24 }}>
        <div className="tabs admin-tabs">
          {TABS.map((item) => (
            <button key={item.key} className={`tab ${tab === item.key ? "on" : ""}`} onClick={() => setTab(item.key)}>
              {item.label}
            </button>
          ))}
        </div>

        {error && <p className="admin-alert">{error}</p>}
        {notice && <p className="admin-ok">{notice}</p>}
        {loading && <p className="demo-note">بنجيب البيانات…</p>}
        {error && <p className="admin-alert">{error}</p>}

        {tab === "overview" && data && (
          <>
            <div className="admin-stats">
              <div className="admin-stat"><b>{data.teachersActive}</b><span>مدرس ظاهر</span></div>
              <div className="admin-stat"><b>{data.teachersHidden}</b><span>مخفي</span></div>
              <div className="admin-stat"><b>{data.teachersVerified}</b><span>موثّق</span></div>
              <div className="admin-stat"><b>{data.requestsPending}</b><span>طلب منتظر</span></div>
              <div className="admin-stat"><b>{data.requestsConfirmed}</b><span>حصة مؤكدة</span></div>
              <div className="admin-stat"><b>{Number(data.ratingAverage).toFixed(1)}</b><span>متوسط التقييم</span></div>
              <div className="admin-stat"><b>{data.feesOutstanding} ج</b><span>مستحق</span></div>
              <div className="admin-stat"><b>{data.feesCollected} ج</b><span>محصّل</span></div>
            </div>
            <div className="panel">
              <h3>آخر الحركة</h3>
              <ul className="admin-feed">
                {(data.audit ?? []).map((row: Json, index: number) => (
                  <li key={index}>
                    <b>{row.action}</b>
                    <span>{row.entityType} — {row.detail}</span>
                    <em>{new Date(row.createdAt).toLocaleString("ar-EG")}</em>
                  </li>
                ))}
                {(data.audit ?? []).length === 0 && <li className="empty">مفيش حركة مسجلة بعد</li>}
              </ul>
            </div>
          </>
        )}

        {(tab === "teachers" || tab === "requests" || tab === "reviews") && (
          <div className="admin-toolbar">
            <input
              className="finput"
              placeholder="دوّر بالاسم أو البريد"
              value={query}
              onChange={(event) => {
                setQuery(event.target.value);
                setPage(1);
              }}
            />
            <div className="admin-pager">
              <button className="btn btn-outline btn-sm" type="button" disabled={page <= 1 || loading} onClick={() => setPage((p) => Math.max(1, p - 1))}>
                السابق
              </button>
              <span className="field-note">
                صفحة {page}
                {total !== null ? ` · ${total} صف` : ""}
              </span>
              <button
                className="btn btn-outline btn-sm"
                type="button"
                disabled={loading || (total !== null && page * 25 >= total)}
                onClick={() => setPage((p) => p + 1)}
              >
                التالي
              </button>
            </div>
          </div>
        )}

        {tab === "teachers" && (
          <>
            <CreateTeacherForm areas={areas} busy={busy} onCreate={createTeacher} />
            <div className="panel">
              <h3>المدرسين ({total ?? rows.length})</h3>
            {!loading && rows.length === 0 && <p className="muted">مفيش بيانات في القسم ده.</p>}
            <div className="admin-scroll">
              <table className="admin-table">
                <thead>
                  <tr><th>الاسم</th><th>الحالة</th><th>النشر</th><th>التوثيق</th><th>التقييم</th><th>الرسوم</th><th>إجراءات</th></tr>
                </thead>
                <tbody>
                  {rows.map((row) => (
                    <tr key={row.id}>
                      <td>
                        <Link href={`/teachers/${row.slug}`} target="_blank">{row.name}</Link>
                        <small>{row.homeArea} · {row.yearsExperience} سنة</small>
                      </td>
                      <td>{row.isDeleted ? "محذوف" : row.isActive ? "ظاهر" : "مخفي"}</td>
                      <td>{ar(row.publicationStatus)}</td>
                      <td>{row.isVerified ? "موثّق" : "غير موثّق"}</td>
                      <td>{Number(row.rating).toFixed(1)} ({row.reviewCount})</td>
                      <td>{ar(row.feeStatus)}</td>
                      <td className="admin-actions">
                        <button className="btn btn-outline btn-sm" onClick={() => post(`/api/admin/teachers/${row.id}/approve`)}>اعتماد</button>
                        <button className="btn btn-outline btn-sm" onClick={() => post(`/api/admin/teachers/${row.id}/reject`, { reason: "غير مكتمل" })}>رفض</button>
                        <button className="btn btn-outline btn-sm" onClick={() => post(`/api/admin/teachers/${row.id}/verification`, { verified: !row.isVerified, detail: "مراجعة الإدارة" })}>
                          {row.isVerified ? "إلغاء التوثيق" : "توثيق"}
                        </button>
                        <button className="btn btn-outline btn-sm" onClick={() => post(`/api/admin/teachers/${row.id}/visibility`, { active: !row.isActive })}>
                          {row.isActive ? "إخفاء" : "إظهار"}
                        </button>
                        {row.isDeleted ? (
                          <button className="btn btn-outline btn-sm" onClick={() => post(`/api/admin/teachers/${row.id}/restore`)}>استرجاع</button>
                        ) : (
                          <button className="btn btn-outline btn-sm" onClick={() => act("الحذف", `/api/admin/teachers/${row.id}`, { method: "DELETE" })}>حذف</button>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            </div>
          </>
        )}

        {tab === "requests" && (
          <div className="panel">
            <h3>الطلبات ({total ?? rows.length})</h3>
            {!loading && rows.length === 0 && <p className="muted">مفيش بيانات في القسم ده.</p>}
            <div className="admin-scroll">
              <table className="admin-table">
                <thead><tr><th>المدرس</th><th>الطالب</th><th>المادة</th><th>المنطقة</th><th>الحالة</th><th>التاريخ</th><th></th></tr></thead>
                <tbody>
                  {rows.map((row) => (
                    <tr key={row.id}>
                      <td>{row.teacherName}</td>
                      <td>{row.studentName}</td>
                      <td>{row.subject} · {row.grade}</td>
                      <td>{row.area}</td>
                      <td>{ar(row.status)}</td>
                      <td>{new Date(row.createdAt).toLocaleDateString("ar-EG")}</td>
                      <td>
                        {row.status !== "Closed" && (
                          <button className="btn btn-outline btn-sm" onClick={() => post(`/api/admin/contact-requests/${row.id}/close`)}>إغلاق</button>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {tab === "reviews" && (
          <div className="panel">
            <h3>التقييمات ({total ?? rows.length})</h3>
            {!loading && rows.length === 0 && <p className="muted">مفيش بيانات في القسم ده.</p>}
            <div className="admin-scroll">
              <table className="admin-table">
                <thead><tr><th>المدرس</th><th>الطالب</th><th>النجوم</th><th>النص</th><th></th></tr></thead>
                <tbody>
                  {rows.map((row) => (
                    <tr key={row.id}>
                      <td>{row.teacherName}</td>
                      <td>{row.studentName}</td>
                      <td>{row.score}</td>
                      <td>{row.text}</td>
                      <td>
                        <button className="btn btn-outline btn-sm" onClick={() => act("الحذف", `/api/admin/reviews/${row.id}`, { method: "DELETE" })}>حذف</button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {tab === "featured" && data && (
          <>
            {!data.enabled && (
              <p className="admin-alert">
                الباقات المميزة مقفولة. الباقات والاشتراكات بتتحفظ هنا، لكنها مش بتظهر للمدرسين ولا بتأثر على
                الترتيب غير لما تتفتح من إعدادات السيرفر (Features:Featured:Enabled).
              </p>
            )}
            <FeaturedPlanForm onCreate={(body) => post("/api/admin/featured/plans", body)} />
            <div className="panel">
              <h3>الباقات ({Array.isArray(data.plans) ? data.plans.length : 0})</h3>
              <div className="admin-scroll">
                <table className="admin-table">
                  <thead>
                    <tr><th>الاسم</th><th>السعر</th><th>المدة</th><th>بتدّي إيه</th><th>الحالة</th><th></th></tr>
                  </thead>
                  <tbody>
                    {(data.plans ?? []).map((plan: Json) => (
                      <tr key={plan.id}>
                        <td>{plan.name}</td>
                        <td>{plan.price} ج</td>
                        <td>{plan.durationDays} يوم</td>
                        <td>{plan.grants || "—"}</td>
                        <td>{plan.isActive ? "متاحة" : "موقوفة"}</td>
                        <td>
                          <button
                            className="btn btn-outline btn-sm"
                            onClick={() => post(`/api/admin/featured/plans/${plan.id}/active`, { active: !plan.isActive })}
                          >
                            {plan.isActive ? "إيقاف" : "تشغيل"}
                          </button>
                        </td>
                      </tr>
                    ))}
                    {(data.plans ?? []).length === 0 && (
                      <tr><td colSpan={6}>مفيش باقات لسه. اعمل واحدة من فوق.</td></tr>
                    )}
                  </tbody>
                </table>
              </div>
            </div>

            <GrantSubscriptionForm
              plans={data.plans ?? []}
              teachers={teachers}
              onGrant={(body) => post("/api/admin/featured/subscriptions/grant", body)}
            />

            <div className="panel">
              <h3>طلبات الاشتراك ({Array.isArray(data.subscriptions) ? data.subscriptions.length : 0})</h3>
              <div className="admin-scroll">
                <table className="admin-table">
                  <thead>
                    <tr><th>المدرس</th><th>الباقة</th><th>المبلغ</th><th>رقم العملية</th><th>الحالة</th><th>بينتهي</th><th></th></tr>
                  </thead>
                  <tbody>
                    {(data.subscriptions ?? []).map((row: Json) => (
                      <tr key={row.id}>
                        <td>{row.teacherName}</td>
                        <td>{row.planName}</td>
                        <td>{row.pricePaid} ج</td>
                        <td>{row.paymentReference}</td>
                        <td>{ar(row.status)}</td>
                        <td>{row.expiresAt ? new Date(row.expiresAt).toLocaleDateString("ar-EG") : "—"}</td>
                        <td className="admin-actions">
                          {row.status === "PendingPayment" && (
                            <>
                              <button className="btn btn-green btn-sm" onClick={() => post(`/api/admin/featured/subscriptions/${row.id}/confirm`, { activate: true, note: "" })}>
                                تأكيد الدفع
                              </button>
                              <button className="btn btn-outline btn-sm" onClick={() => post(`/api/admin/featured/subscriptions/${row.id}/confirm`, { activate: false, note: "التحويل مش موجود" })}>
                                رفض
                              </button>
                            </>
                          )}
                        </td>
                      </tr>
                    ))}
                    {(data.subscriptions ?? []).length === 0 && (
                      <tr><td colSpan={7}>مفيش اشتراكات لسه.</td></tr>
                    )}
                  </tbody>
                </table>
              </div>
            </div>
          </>
        )}

        {tab === "fees" && (
          <>
            <FeeForm onApply={(period, amount) => post("/api/admin/fees/apply", { period, amount, dueAt: new Date(Date.now() + 7 * 864e5).toISOString() })} />
            <div className="panel">
              <h3>الرسوم ({rows.length})</h3>
            {!loading && rows.length === 0 && <p className="muted">مفيش بيانات في القسم ده.</p>}
              <div className="admin-scroll">
                <table className="admin-table">
                  <thead><tr><th>المدرس</th><th>الفترة</th><th>المبلغ</th><th>الحالة</th><th></th></tr></thead>
                  <tbody>
                    {rows.map((row) => (
                      <tr key={row.id}>
                        <td>{row.teacherName}</td>
                        <td>{row.period}</td>
                        <td>{row.amount} ج</td>
                        <td>{ar(row.status)}</td>
                        <td>
                          <button className="btn btn-outline btn-sm" onClick={() => post(`/api/admin/fees/${row.id}/status`, { status: "Paid" })}>مدفوع</button>
                          <button className="btn btn-outline btn-sm" onClick={() => post(`/api/admin/fees/${row.id}/status`, { status: "Waived" })}>إعفاء</button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </>
        )}

        {tab === "documents" && (
          <div className="panel">
            <h3>مستندات في انتظار المراجعة ({rows.length})</h3>
            {!loading && rows.length === 0 && <p className="muted">مفيش مستندات في الانتظار.</p>}
            <div className="admin-scroll">
              <table className="admin-table">
                <thead>
                  <tr>
                    <th>المدرس</th>
                    <th>نوع المستند</th>
                    <th>الملف</th>
                    <th>تاريخ الرفع</th>
                    <th>إجراءات</th>
                  </tr>
                </thead>
                <tbody>
                  {rows.map((row) => (
                    <tr key={row.id}>
                      <td>
                        <Link href={`/teachers/${row.teacherSlug}`} target="_blank">{row.teacherName}</Link>
                      </td>
                      <td>{row.kindName}</td>
                      <td>
                        <button className="link-btn" type="button" onClick={() => openDocument(row.id)}>
                          {row.originalName}
                        </button>
                        <small>{Math.max(1, Math.round(Number(row.sizeBytes) / 1024))} كيلو</small>
                      </td>
                      <td>{new Date(row.uploadedAt).toLocaleDateString("ar-EG")}</td>
                      <td>
                        <button className="btn btn-green btn-sm" onClick={() => reviewDocument(row.id, true)}>اعتماد</button>{" "}
                        <button className="btn btn-outline btn-sm" onClick={() => reviewDocument(row.id, false)}>رفض</button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {tab === "ips" && (
          <>
            <IpForm onBlock={(ip, reason) => post("/api/admin/blocked-ips", { ipAddress: ip, reason })} />
            <div className="panel">
              <h3>عناوين محجوبة ({rows.length})</h3>
            {!loading && rows.length === 0 && <p className="muted">مفيش بيانات في القسم ده.</p>}
              <div className="admin-scroll">
                <table className="admin-table">
                  <thead><tr><th>العنوان</th><th>السبب</th><th>بواسطة</th><th></th></tr></thead>
                  <tbody>
                    {rows.map((row) => (
                      <tr key={row.id}>
                        <td>{row.ipAddress}</td>
                        <td>{row.reason}</td>
                        <td>{row.createdBy}</td>
                        <td>
                          <button className="btn btn-outline btn-sm" onClick={() => act("الفك", `/api/admin/blocked-ips/${row.id}`, { method: "DELETE" })}>فك الحجب</button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </>
        )}

        {tab === "audit" && (
          <div className="panel">
            <h3>سجل الإدارة ({rows.length})</h3>
            {!loading && rows.length === 0 && <p className="muted">مفيش بيانات في القسم ده.</p>}
            <ul className="admin-feed">
              {rows.map((row) => (
                <li key={row.id}>
                  <b>{row.action}</b>
                  <span>{row.entityType} — {row.detail} · {row.adminEmail}</span>
                  <em>{new Date(row.createdAt).toLocaleString("ar-EG")}</em>
                </li>
              ))}
            </ul>
          </div>
        )}
      </div>
    </main>
  );
}

function CreateTeacherForm({
  areas,
  busy,
  onCreate,
}: {
  areas: { id: number; name: string }[];
  busy: boolean;
  onCreate: (body: Json) => void;
}) {
  const [open, setOpen] = useState(false);
  const [name, setName] = useState("");
  const [headline, setHeadline] = useState("");
  const [bio, setBio] = useState("");
  const [years, setYears] = useState("0");
  const [areaId, setAreaId] = useState("");
  const [availableNow, setAvailableNow] = useState(true);
  const [photoUrl, setPhotoUrl] = useState("");
  const [slug, setSlug] = useState("");

  const submit = (event: React.FormEvent) => {
    event.preventDefault();
    if (!name.trim() || !areaId) return;
    onCreate({
      name: name.trim(),
      headline: headline.trim(),
      bio: bio.trim(),
      yearsExperience: Number(years) || 0,
      availableNow,
      homeAreaId: Number(areaId),
      slug: slug.trim() || null,
      photoUrl: photoUrl.trim() || null,
    });
    setName("");
    setHeadline("");
    setBio("");
    setYears("0");
    setPhotoUrl("");
    setSlug("");
    setOpen(false);
  };

  return (
    <div className="panel" style={{ marginBottom: 18 }}>
      <div className="admin-inline" style={{ alignItems: "center", justifyContent: "space-between" }}>
        <h3 style={{ margin: 0 }}>إضافة مدرس</h3>
        <button className="btn btn-outline btn-sm" onClick={() => setOpen(!open)}>
          {open ? "إغلاق" : "مدرس جديد"}
        </button>
      </div>
      {open && (
        <form onSubmit={submit} style={{ marginTop: 14 }}>
          <div className="admin-grid2">
            <div className="field">
              <label>الاسم</label>
              <input className="finput" value={name} onChange={(e) => setName(e.target.value)} required />
            </div>
            <div className="field">
              <label>العنوان التعريفي</label>
              <input className="finput" value={headline} onChange={(e) => setHeadline(e.target.value)} placeholder="مدرس رياضيات للثانوي" />
            </div>
            <div className="field">
              <label>سنوات الخبرة</label>
              <input className="finput" type="number" min="0" value={years} onChange={(e) => setYears(e.target.value)} />
            </div>
            <div className="field">
              <label>المنطقة</label>
              <select className="finput" value={areaId} onChange={(e) => setAreaId(e.target.value)} required>
                <option value="">اختار المنطقة</option>
                {areas.map((area) => (
                  <option key={area.id} value={area.id}>{area.name}</option>
                ))}
              </select>
            </div>
            <div className="field">
              <label>رابط الصورة (اختياري)</label>
              <input className="finput" value={photoUrl} onChange={(e) => setPhotoUrl(e.target.value)} placeholder="/img/t1.jpg" />
            </div>
            <div className="field">
              <label>الرابط اللطيف (اختياري)</label>
              <input className="finput" value={slug} onChange={(e) => setSlug(e.target.value)} placeholder="ahmed-math" />
            </div>
          </div>
          <div className="field">
            <label>نبذة</label>
            <textarea className="finput" rows={3} value={bio} onChange={(e) => setBio(e.target.value)} />
          </div>
          <label className="admin-check">
            <input type="checkbox" checked={availableNow} onChange={(e) => setAvailableNow(e.target.checked)} />
            متاح الآن
          </label>
          <p className="demo-note">
            المدرس الجديد يتعمل بحالة "منتظر المراجعة"، فمش بيظهر للطلبة غير بعد ما تعتمده من الجدول تحت. وبعد الإنشاء ضيف له الأسعار والمواد من ملفه.
          </p>
          <button className="btn btn-green" type="submit" disabled={busy}>
            إنشاء المدرس
          </button>
        </form>
      )}
    </div>
  );
}

function FeeForm({ onApply }: { onApply: (period: string, amount: number) => void }) {
  const [period, setPeriod] = useState(new Date().toISOString().slice(0, 7));
  const [amount, setAmount] = useState("150");
  return (
    <div className="panel" style={{ marginBottom: 18 }}>
      <h3>تطبيق رسوم على فترة</h3>
      <div className="admin-inline">
        <div className="field"><label>الفترة</label><input className="finput" value={period} onChange={(e) => setPeriod(e.target.value)} /></div>
        <div className="field"><label>المبلغ</label><input className="finput" value={amount} onChange={(e) => setAmount(e.target.value)} /></div>
        <button className="btn btn-green" onClick={() => onApply(period, Number(amount))}>تطبيق</button>
      </div>
    </div>
  );
}

function IpForm({ onBlock }: { onBlock: (ip: string, reason: string) => void }) {
  const [ip, setIp] = useState("");
  const [reason, setReason] = useState("إساءة استخدام");
  return (
    <div className="panel" style={{ marginBottom: 18 }}>
      <h3>حجب عنوان</h3>
      <div className="admin-inline">
        <div className="field"><label>العنوان</label><input className="finput" value={ip} onChange={(e) => setIp(e.target.value)} placeholder="0.0.0.0" /></div>
        <div className="field"><label>السبب</label><input className="finput" value={reason} onChange={(e) => setReason(e.target.value)} /></div>
        <button className="btn btn-green" onClick={() => ip && onBlock(ip, reason)}>حجب</button>
      </div>
    </div>
  );
}


function FeaturedPlanForm({ onCreate }: { onCreate: (body: Json) => void }) {
  const [name, setName] = useState("");
  const [price, setPrice] = useState("150");
  const [days, setDays] = useState("30");
  const [grants, setGrants] = useState("شارة مميز وترتيب أول في نتايج البحث");
  return (
    <div className="panel" style={{ marginBottom: 18 }}>
      <h3>باقة جديدة</h3>
      <div className="admin-grid2">
        <div className="field"><label>اسم الباقة</label><input className="finput" value={name} onChange={(e) => setName(e.target.value)} /></div>
        <div className="field"><label>السعر (جنيه)</label><input className="finput" value={price} onChange={(e) => setPrice(e.target.value)} /></div>
        <div className="field"><label>المدة (أيام)</label><input className="finput" value={days} onChange={(e) => setDays(e.target.value)} /></div>
        <div className="field"><label>بتدّي إيه</label><input className="finput" value={grants} onChange={(e) => setGrants(e.target.value)} /></div>
      </div>
      <button
        className="btn btn-green"
        style={{ marginTop: 10 }}
        disabled={!name.trim()}
        onClick={() => {
          onCreate({ name: name.trim(), price: Number(price), durationDays: Number(days), grants, sortOrder: 0 });
          setName("");
        }}
      >
        إضافة الباقة
      </button>
      <p className="demo-note">مفيش سعر ثابت في الكود: السعر والمدة اللي تكتبهم هنا هما اللي بيتعرضوا.</p>
    </div>
  );
}

function GrantSubscriptionForm({
  plans,
  teachers,
  onGrant,
}: {
  plans: Json[];
  teachers: Json[];
  onGrant: (body: Json) => void;
}) {
  const [teacherId, setTeacherId] = useState("");
  const [planId, setPlanId] = useState("");
  const [note, setNote] = useState("دفع كاش");
  if (plans.length === 0) return null;
  return (
    <div className="panel" style={{ marginBottom: 18 }}>
      <h3>منح باقة لمدرس (دفع في المكتب)</h3>
      <div className="admin-grid2">
        <div className="field">
          <label>المدرس</label>
          <select className="finput" value={teacherId} onChange={(e) => setTeacherId(e.target.value)}>
            <option value="">اختار</option>
            {teachers.map((t) => (
              <option key={t.id} value={t.id}>{t.name}</option>
            ))}
          </select>
        </div>
        <div className="field">
          <label>الباقة</label>
          <select className="finput" value={planId} onChange={(e) => setPlanId(e.target.value)}>
            <option value="">اختار</option>
            {plans.map((p) => (
              <option key={p.id} value={p.id}>{p.name} — {p.price} ج</option>
            ))}
          </select>
        </div>
        <div className="field"><label>ملاحظة</label><input className="finput" value={note} onChange={(e) => setNote(e.target.value)} /></div>
      </div>
      <button
        className="btn btn-green"
        style={{ marginTop: 10 }}
        disabled={!teacherId || !planId}
        onClick={() => onGrant({ teacherId, planId, note })}
      >
        منح وتفعيل
      </button>
    </div>
  );
}
