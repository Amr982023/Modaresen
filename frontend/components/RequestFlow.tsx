"use client";

import { useEffect, useState } from "react";
import { AREAS, GRADES, MODES, SUBJECTS, areaName, gradeName, modeName, subjectName } from "@/lib/taxonomy";

const baseUrl = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");
const storageKey = (slug: string) => `modaresen.request.${slug}`;

type Status = {
  id: string;
  status: string;
  teacherName: string;
  teacherPhone: string | null;
  phoneVisible: boolean;
};

const STATUS_LABEL: Record<string, string> = {
  PendingTeacher: "في انتظار موافقة المدرس",
  Accepted: "المدرس وافق",
  Confirmed: "الحصة اتأكدت",
  Declined: "المدرس اعتذر",
  Cancelled: "الطلب ملغي",
};

/** Sends the request and then follows it: the id is what the student keeps. */
export default function RequestFlow({ slug, teacherName }: { slug: string; teacherName: string }) {
  const [open, setOpen] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [status, setStatus] = useState<Status | null>(null);
  const [name, setName] = useState("");
  const [subject, setSubject] = useState(SUBJECTS[0].id);
  const [grade, setGrade] = useState(GRADES[GRADES.length - 1].id);
  const [area, setArea] = useState(AREAS[0].id);
  const [mode, setMode] = useState(MODES[0].id);

  const refresh = async (id: string) => {
    if (!baseUrl) return;
    const response = await fetch(`${baseUrl}/api/contact-requests/${id}/status`, { cache: "no-store" });
    if (response.ok) setStatus(await response.json());
  };

  useEffect(() => {
    const saved = typeof window !== "undefined" ? window.localStorage.getItem(storageKey(slug)) : null;
    if (saved) void refresh(saved);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [slug]);

  const submit = async (event: React.FormEvent) => {
    event.preventDefault();
    setBusy(true);
    setError(null);

    try {
      const studentId = window.localStorage.getItem("modaresen.studentId") ?? crypto.randomUUID();
      window.localStorage.setItem("modaresen.studentId", studentId);

      const response = await fetch(`${baseUrl}/api/contact-requests`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          // A retry after a dropped connection must not create a second request.
          "Idempotency-Key": crypto.randomUUID(),
        },
        body: JSON.stringify({
          teacherSlug: slug,
          studentUserId: studentId,
          studentName: name.trim(),
          subjectId: SUBJECTS.findIndex((s) => s.id === subject) + 1,
          gradeId: GRADES.findIndex((g) => g.id === grade) + 1,
          areaId: AREAS.findIndex((a) => a.id === area) + 1,
          mode: mode === "online" ? 2 : 1,
        }),
      });

      if (!response.ok) {
        const body = await response.json().catch(() => null);
        throw new Error(body?.messages?.[0] ?? "الطلب ما اتبعتش، حاول تاني");
      }

      const created = await response.json();
      window.localStorage.setItem(storageKey(slug), created.id);
      setOpen(false);
      await refresh(created.id);
    } catch (submitError) {
      setError(submitError instanceof Error ? submitError.message : "حصلت مشكلة، حاول تاني");
    } finally {
      setBusy(false);
    }
  };

  if (status) {
    const accepted = status.phoneVisible && status.teacherPhone;
    return (
      <div className="request-status">
        <div className="rs-head">
          <b>طلبك لـ {teacherName}</b>
          <span className={`rs-pill ${accepted ? "ok" : "wait"}`}>
            {STATUS_LABEL[status.status] ?? status.status}
          </span>
        </div>
        {accepted ? (
          <>
            <p>المدرس وافق على طلبك. ده رقمه:</p>
            <a className="phone-number" href={`tel:${status.teacherPhone}`} dir="ltr">
              {status.teacherPhone}
            </a>
          </>
        ) : (
          <p>
            المدرس لسه بيراجع الطلب. لما يقبل، رقمه هيظهر هنا على طول. مفيش داعي تبعت طلب تاني.
          </p>
        )}
        <button className="btn ghost" type="button" onClick={() => void refresh(status.id)}>
          تحديث الحالة
        </button>
      </div>
    );
  }

  if (!open) {
    return (
      <button className="btn btn-green" type="button" onClick={() => setOpen(true)}>
        ابعت طلب حجز
      </button>
    );
  }

  return (
    <form className="request-form" onSubmit={submit}>
      <div className="rf-row">
        <label>
          اسمك
          <input value={name} onChange={(e) => setName(e.target.value)} required minLength={3} placeholder="اسم الطالب أو ولي الأمر" />
        </label>
      </div>
      <div className="rf-row">
        <label>
          المادة
          <select value={subject} onChange={(e) => setSubject(e.target.value as typeof subject)}>
            {SUBJECTS.map((s) => (
              <option key={s.id} value={s.id}>{subjectName(s.id)}</option>
            ))}
          </select>
        </label>
        <label>
          المرحلة
          <select value={grade} onChange={(e) => setGrade(e.target.value as typeof grade)}>
            {GRADES.map((g) => (
              <option key={g.id} value={g.id}>{gradeName(g.id)}</option>
            ))}
          </select>
        </label>
      </div>
      <div className="rf-row">
        <label>
          المنطقة
          <select value={area} onChange={(e) => setArea(e.target.value as typeof area)}>
            {AREAS.map((a) => (
              <option key={a.id} value={a.id}>{areaName(a.id)}</option>
            ))}
          </select>
        </label>
        <label>
          نوع الحصة
          <select value={mode} onChange={(e) => setMode(e.target.value as typeof mode)}>
            {MODES.map((m) => (
              <option key={m.id} value={m.id}>{modeName(m.id)}</option>
            ))}
          </select>
        </label>
      </div>
      {error && <p className="rf-error">{error}</p>}
      <div className="rf-actions">
        <button className="btn btn-green" type="submit" disabled={busy}>
          {busy ? "بيتبعت…" : "ابعت الطلب"}
        </button>
        <button className="btn ghost" type="button" onClick={() => setOpen(false)}>
          إلغاء
        </button>
      </div>
    </form>
  );
}
