"use client";

import { useCallback, useEffect, useState } from "react";
import { formatDate } from "@/lib/format";

const API = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");

type Json = Record<string, any>;

type Plan = {
  id: string;
  name: string;
  price: number;
  durationDays: number;
  grants: string;
};

type Subscription = {
  id: string;
  planName: string;
  pricePaid: number;
  status: string;
  paymentReference: string;
  note: string;
  expiresAt: string | null;
  isActiveNow: boolean;
};

const STATUS_LABEL: Record<string, string> = {
  PendingPayment: "منتظر تأكيد الدفع",
  Active: "مفعّل",
  Expired: "منتهي",
  Cancelled: "ملغي",
  Rejected: "مرفوض",
};

/**
 * The paid package, from the teacher's side: the plans the admin defined, what each one
 * gives, and a Vodafone Cash transfer whose reference an admin confirms by hand. When the
 * feature is off the plans list comes back empty and this block stays out of the way.
 */
export default function FeaturedPackage({ token }: { token: string }) {
  const [plans, setPlans] = useState<Plan[]>([]);
  const [mine, setMine] = useState<Subscription | null>(null);
  const [planId, setPlanId] = useState("");
  const [reference, setReference] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  const load = useCallback(async () => {
    try {
      const [plansResponse, mineResponse] = await Promise.all([
        fetch(`${API}/api/featured/plans`),
        fetch(`${API}/api/featured/me`, { headers: { Authorization: `Bearer ${token}` } }),
      ]);
      if (plansResponse.ok) {
        const data = (await plansResponse.json()) as Plan[];
        setPlans(Array.isArray(data) ? data : []);
        if (Array.isArray(data) && data.length > 0) setPlanId(data[0].id);
      }
      if (mineResponse.status === 204) {
        setMine(null);
      } else if (mineResponse.ok) {
        const body = (await mineResponse.json()) as Json | null;
        setMine(body && body.id ? (body as Subscription) : null);
      }
    } catch {
      // The package is optional: a failure here must never break the rest of the page.
    }
  }, [token]);

  useEffect(() => {
    void load();
  }, [load]);

  const request = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    setNotice("");
    try {
      const response = await fetch(`${API}/api/featured/subscribe`, {
        method: "POST",
        headers: { "Content-Type": "application/json", Authorization: `Bearer ${token}` },
        body: JSON.stringify({ planId, paymentReference: reference }),
      });
      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        throw new Error(payload?.messages?.[0] ?? "تعذر إرسال الطلب");
      }
      setReference("");
      setNotice("وصل طلبك. هنأكد التحويل ونفعّل الباقة.");
      await load();
    } catch (e) {
      setError(e instanceof Error ? e.message : "تعذر إرسال الطلب");
    } finally {
      setBusy(false);
    }
  };

  if (plans.length === 0 && !mine) {
    return null;
  }

  return (
    <div className="panel">
      <h3>الباقة المميزة</h3>
      {mine && (
        <p className="body">
          <b>{mine.planName}</b> — {STATUS_LABEL[mine.status] ?? mine.status}
          {mine.isActiveNow && mine.expiresAt
            ? ` لحد ${formatDate(mine.expiresAt)}`
            : ""}
          {mine.status === "Rejected" && mine.note ? ` (${mine.note})` : ""}
        </p>
      )}

      {plans.length > 0 && (
        <>
          <p className="demo-note">
            التحويل على فودافون كاش، وبعدها اكتب رقم العملية هنا. الإدارة بتأكد التحويل وبتفعّل الباقة.
          </p>
          <div className="price-tiles">
            {plans.map((plan) => (
              <div className="ptile" key={plan.id}>
                <div className="s">{plan.name}</div>
                <div className="g">{plan.durationDays} يوم</div>
                <div className="p">
                  {plan.price} <small>ج</small>
                </div>
                {plan.grants && <div className="a">{plan.grants}</div>}
              </div>
            ))}
          </div>
          {(!mine || !mine.isActiveNow) && (
            <form onSubmit={request} style={{ marginTop: 14 }}>
              <div className="admin-grid2">
                <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                  <label className="field-note">الباقة</label>
                  <select className="finput" value={planId} onChange={(e) => setPlanId(e.target.value)}>
                    {plans.map((plan) => (
                      <option key={plan.id} value={plan.id}>
                        {plan.name} — {plan.price} ج
                      </option>
                    ))}
                  </select>
                </div>
                <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
                  <label className="field-note">رقم عملية فودافون كاش</label>
                  <input
                    className="finput"
                    value={reference}
                    onChange={(e) => setReference(e.target.value)}
                    placeholder="رقم العملية"
                    required
                  />
                </div>
              </div>
              {error && <p className="admin-alert">{error}</p>}
              {notice && <p className="admin-ok">{notice}</p>}
              <button className="btn btn-green" type="submit" disabled={busy} style={{ marginTop: 10 }}>
                {busy ? "..." : "إرسال طلب الاشتراك"}
              </button>
            </form>
          )}
        </>
      )}
    </div>
  );
}
