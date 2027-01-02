"use client";

import { useCallback, useEffect, useState } from "react";

const API = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");
const TOKEN_KEY = "modaresen.teacher.token";

type Document = {
  id: string;
  kind: number;
  kindName: string;
  originalName: string;
  sizeBytes: number;
  status: string;
  reviewNote: string;
  uploadedAt: string;
};

const KINDS = [
  { id: 1, label: "بطاقة الرقم القومي" },
  { id: 2, label: "الشهادة الدراسية" },
  { id: 3, label: "إثبات رقم الموبايل" },
  { id: 4, label: "مكان التدريس" },
];

const STATUS: Record<string, { label: string; tone: string }> = {
  Pending: { label: "منتظر مراجعة الإدارة", tone: "wait" },
  Approved: { label: "معتمد", tone: "ok" },
  Rejected: { label: "مرفوض", tone: "off" },
};

/** Uploading the documents the verification page talks about, and seeing each one's status. */
export default function TeacherDocuments() {
  const [documents, setDocuments] = useState<Document[]>([]);
  const [kind, setKind] = useState("1");
  const [file, setFile] = useState<File | null>(null);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [loaded, setLoaded] = useState(false);

  const token = () => window.localStorage.getItem(TOKEN_KEY) ?? "";

  const load = useCallback(async () => {
    const response = await fetch(`${API}/api/teacher-accounts/documents`, {
      headers: { Authorization: `Bearer ${token()}` },
      cache: "no-store",
    });
    if (response.ok) {
      const body = await response.json();
      setDocuments(Array.isArray(body) ? body : []);
    }
    setLoaded(true);
  }, []);

  useEffect(() => {
    void load();
  }, [load]);

  const upload = async (event: React.FormEvent) => {
    event.preventDefault();
    if (!file) {
      setError("اختار ملف الأول");
      return;
    }
    setBusy(true);
    setError("");
    setNotice("");
    try {
      const form = new FormData();
      form.append("file", file);
      form.append("kind", kind);
      const response = await fetch(`${API}/api/teacher-accounts/documents`, {
        method: "POST",
        headers: { Authorization: `Bearer ${token()}` },
        body: form,
      });
      if (!response.ok) {
        const payload = await response.json().catch(() => null);
        throw new Error(payload?.messages?.[0] ?? "تعذر رفع الملف");
      }
      setFile(null);
      setNotice("وصل المستند، وفي انتظار مراجعة الإدارة.");
      await load();
    } catch (uploadError) {
      setError(uploadError instanceof Error ? uploadError.message : "تعذر رفع الملف");
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="panel">
      <h3>مستندات التوثيق</h3>
      <p className="demo-note">
        ارفع صورة واضحة أو PDF لكل مستند. الملفات بتتحفظ على السيرفر ومحدش بيشوفها غير الإدارة، والملف بيفضل
        محتاج اعتماد من الإدارة قبل ما يتحسب توثيق. المسموح: PDF أو JPG أو PNG، وأقصى حجم 5 ميجا.
      </p>

      {loaded && documents.length === 0 && <p className="muted">مفيش مستندات مرفوعة لسه.</p>}

      <ul className="admin-feed">
        {documents.map((document) => (
          <li key={document.id}>
            <b>{document.kindName}</b>
            <span>
              {document.originalName} · {Math.max(1, Math.round(document.sizeBytes / 1024))} كيلو
            </span>
            <em className={`rs-pill ${STATUS[document.status]?.tone ?? "wait"}`}>
              {STATUS[document.status]?.label ?? document.status}
            </em>
            {document.status === "Rejected" && document.reviewNote && <span className="rf-error">{document.reviewNote}</span>}
          </li>
        ))}
      </ul>

      <form onSubmit={upload} style={{ marginTop: 12 }}>
        <div className="admin-grid2">
          <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
            <label className="field-note">نوع المستند</label>
            <select className="finput" value={kind} onChange={(event) => setKind(event.target.value)}>
              {KINDS.map((item) => (
                <option key={item.id} value={item.id}>
                  {item.label}
                </option>
              ))}
            </select>
          </div>
          <div className="field" style={{ display: "block", height: "auto", padding: "10px 12px" }}>
            <label className="field-note">الملف</label>
            <input
              className="finput"
              type="file"
              accept="application/pdf,image/jpeg,image/png"
              onChange={(event) => setFile(event.target.files?.[0] ?? null)}
            />
          </div>
        </div>
        {error && <p className="admin-alert">{error}</p>}
        {notice && <p className="admin-ok">{notice}</p>}
        <button className="btn btn-green" type="submit" disabled={busy} style={{ marginTop: 10 }}>
          {busy ? "بنرفع…" : "ارفع المستند"}
        </button>
      </form>
    </div>
  );
}
