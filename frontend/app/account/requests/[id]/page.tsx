"use client";

import { useEffect, useState } from "react";
import { useParams } from "next/navigation";
import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";
import { formatDate, formatDateTime } from "@/lib/format";

const baseUrl = (process.env.NEXT_PUBLIC_API_BASE_URL ?? process.env.API_BASE_URL ?? "").replace(/\/$/, "");
const TOKEN_KEY = "modaresen.student.token";

type Detail = {
  id: string;
  teacherName: string;
  teacherSlug: string;
  teacherHeadline: string;
  subjectName: string;
  gradeName: string;
  areaName: string;
  modeName: string;
  status: string;
  createdAt: string;
  acceptedAt: string | null;
  confirmedAt: string | null;
  studentConfirmed: boolean;
  teacherConfirmed: boolean;
  canReview: boolean;
  hasReview: boolean;
  teacherPhone: string | null;
  reviewScore: number | null;
  reviewText: string | null;
  reviewCreatedAt: string | null;
};

const STATUS: Record<string, { label: string; note: string; tone: string }> = {
  PendingTeacher: {
    label: "في انتظار موافقة المدرس",
    note: "المدرس لسه ما شافش الطلب. أول ما يقبل، رقمه هيظهر لك هنا.",
    tone: "wait"
  },
  Accepted: {
    label: "المدرس قبل الطلب",
    note: "اتفقتوا على الحصة. بعد ما تحصل، أكدها من حسابك، والمدرس بيأكدها من عنده، وبعدها التقييم بيفتح.",
    tone: "ok"
  },
  Confirmed: {
    label: "الحصة اتأكدت من الطرفين",
    note: "الحصة اتأكدت منك ومن المدرس. تقدر تكتب تقييم من حسابك.",
    tone: "ok"
  },
  Declined: { label: "المدرس اعتذر", note: "تقدر تختار مدرس تاني من البحث.", tone: "off" },
  Cancelled: { label: "الطلب ملغي", note: "", tone: "off" }
};

export default function RequestDetailPage() {
  const params = useParams<{ id: string }>();
  const id = params?.id;
  const [detail, setDetail] = useState<Detail | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const token = window.localStorage.getItem(TOKEN_KEY);
    if (!token || !id) {
      setError("سجّل الدخول الأول علشان تشوف تفاصيل الطلب.");
      setLoading(false);
      return;
    }
    void (async () => {
      try {
        const response = await fetch(`${baseUrl}/api/student-accounts/me/requests/${id}`, {
          headers: { Authorization: `Bearer ${token}` },
          cache: "no-store"
        });
        if (!response.ok) {
          throw new Error("الطلب مش موجود أو مش بتاعك.");
        }
        setDetail(await response.json());
      } catch (detailError) {
        setError(detailError instanceof Error ? detailError.message : "تعذر جلب الطلب");
      } finally {
        setLoading(false);
      }
    })();
  }, [id]);

  const status = detail ? STATUS[detail.status] : undefined;
  const fmt = (value: string | null) => (value ? formatDate(value) : "—");

  return (
    <>
      <Header active="teachers" />
      <div className="container" style={{ padding: "28px 0 60px", maxWidth: 760 }}>
        <p className="field-note">
          <Link href="/account">رجوع لحسابك</Link>
        </p>
        {loading && <div className="panel"><p className="muted">بنجيب الطلب…</p></div>}
        {error && !detail && (
          <div className="panel">
            <p className="rf-error">{error}</p>
          </div>
        )}
        {detail && (
          <>
            <div className="panel">
              <h3>
                طلب حصة
                <span className={`rs-pill ${status?.tone ?? "wait"}`}>{status?.label ?? detail.status}</span>
              </h3>
              <p className="body">{status?.note}</p>
              <div className="req-grid">
                <div>
                  <div className="k">المدرس</div>
                  <div className="v">
                    <Link href={`/teachers/${detail.teacherSlug}`}>{detail.teacherName}</Link>
                  </div>
                </div>
                <div>
                  <div className="k">المادة</div>
                  <div className="v">{detail.subjectName}</div>
                </div>
                <div>
                  <div className="k">المرحلة</div>
                  <div className="v">{detail.gradeName}</div>
                </div>
                <div>
                  <div className="k">المنطقة</div>
                  <div className="v">{detail.areaName}</div>
                </div>
                <div>
                  <div className="k">نوع الحصة</div>
                  <div className="v">{detail.modeName}</div>
                </div>
                <div>
                  <div className="k">تاريخ الطلب</div>
                  <div className="v">{fmt(detail.createdAt)}</div>
                </div>
                <div>
                  <div className="k">موافقة المدرس</div>
                  <div className="v">{fmt(detail.acceptedAt)}</div>
                </div>
                <div>
                  <div className="k">تأكيد الحصة</div>
                  <div className="v">
                    {detail.studentConfirmed ? "أكدتها" : "لسه"} · {detail.teacherConfirmed ? "المدرس أكدها" : "المدرس لسه"}
                  </div>
                </div>
              </div>
              {detail.teacherPhone ? (
                <p className="body">
                  رقم المدرس:{" "}
                  <a href={`tel:${detail.teacherPhone}`} dir="ltr">
                    {detail.teacherPhone}
                  </a>
                </p>
              ) : (
                <p className="field-note">رقم المدرس بيظهر بعد ما يقبل الطلب.</p>
              )}
            </div>

            {detail.hasReview && (
              <div className="panel">
                <h3>تقييمك</h3>
                <p className="body">
                  {detail.reviewScore}/5 · {fmt(detail.reviewCreatedAt)}
                </p>
                <p className="body">{detail.reviewText}</p>
              </div>
            )}

            {detail.canReview && (
              <div className="panel">
                <h3>التقييم</h3>
                <p className="body">الحصة اتأكدت من الطرفين، تقدر تكتب تقييمك من صفحة حسابك.</p>
                <Link className="btn btn-green" href="/account">
                  اكتب تقييم
                </Link>
              </div>
            )}
          </>
        )}
      </div>
      <Footer />
    </>
  );
}
