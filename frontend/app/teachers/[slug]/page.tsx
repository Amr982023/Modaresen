import type { Metadata } from "next";
import Link from "next/link";
import { notFound } from "next/navigation";
import Header from "@/components/Header";
import Avatar from "@/components/Avatar";
import SafeImage from "@/components/SafeImage";
import Footer from "@/components/Footer";
import { Check, Pin, Star, VerifiedTick } from "@/components/Icons";
import VideoEmbed from "@/components/VideoEmbed";
import RequestFlow from "@/components/RequestFlow";
import ShareButton from "@/components/ShareButton";
import { areaName, gradeName, modeName, subjectName } from "@/lib/taxonomy";
import { canWriteReview, reviewsEmptyState } from "@/lib/requests";
import { getTeacherBySlug, searchTeachers } from "@/lib/teachers";

type PageProps = { params: Promise<{ slug: string }> };

export async function generateStaticParams() {
  const { items } = await searchTeachers({ sort: "rating", page: 1, pageSize: 50 });
  return items.map((t) => ({ slug: t.slug }));
}

export async function generateMetadata({ params }: PageProps): Promise<Metadata> {
  const { slug } = await params;
  const teacher = await getTeacherBySlug(slug);
  if (!teacher) return { title: "المدرس مش موجود | مدرسين بورسعيد" };
  return { title: `${teacher.name} | ${teacher.headline}`, description: teacher.bio[0] };
}

export default async function TeacherProfilePage({ params }: PageProps) {
  const { slug } = await params;
  const teacher = await getTeacherBySlug(slug);
  if (!teacher) notFound();

  const emptyReviews = reviewsEmptyState(teacher.reviewCount);
  const reviewUnlocked = canWriteReview(null);

  return (
    <>
      <Header active="teachers" />

      <div className="cover">
        <SafeImage src={teacher.cover} alt="" />
      </div>

      <div className="profile-wrap">
        <div className="container">
          <div className="phead">
            <div className="pavatar">
              <Avatar src={teacher.photo} name={teacher.name} />
            </div>
            <div className="pmain">
              <div className="nm">
                {teacher.name}
                {teacher.verified && <VerifiedTick />}
                {teacher.featured && <span className="tag tag-featured">مميز</span>}
              </div>
              <div className="rl">{teacher.headline}</div>
              <div className="pmeta">
                <span className="rate">
                  <Star size={15} /> {teacher.rating.toFixed(1)}{" "}
                  <span className="cnt">({teacher.reviewCount} تقييم)</span>
                </span>
                <span className="m">
                  <Pin /> {areaName(teacher.homeArea)}، بورسعيد
                </span>
                {teacher.availableNow && (
                  <span className="avail">
                    <span className="dot" />
                    متاح دلوقتي
                  </span>
                )}
              </div>
            </div>
            <div className="pactions">
              <Link className="btn btn-green" href="#contact">
                تواصل مع المدرس
              </Link>
              <ShareButton slug={teacher.slug} name={teacher.name} />
            </div>
          </div>

          <div className="profile-layout">
            <main>
              <div className="tabs">
                <div className="tab on">النبذة</div>
                <div className="tab">المواد والأسعار</div>
                <div className="tab">المناطق</div>
                <div className="tab">التقييمات ({teacher.reviewCount})</div>
              </div>

              <div className="panel">
                <h3>
                  النبذة <span className="side">بيانات الملف بيحددها المدرس بنفسه</span>
                </h3>
                {teacher.bio.map((paragraph) => (
                  <p className="body" key={paragraph.slice(0, 24)}>
                    {paragraph}
                  </p>
                ))}
              </div>

              {(teacher.videos?.length ?? 0) > 0 && (
                <div className="panel">
                  <h3>
                    فيديوهات من شرحه <span className="side">بتشتغل جوه الصفحة من يوتيوب</span>
                  </h3>
                  <div className="video-grid">
                    {teacher.videos!.map((video) => (
                      <VideoEmbed key={video.videoId} videoId={video.videoId} title={video.title} />
                    ))}
                  </div>
                </div>
              )}

              <div className="panel">
                <h3>
                  المواد والأسعار <span className="side">السعر لكل مادة ومرحلة ومنطقة</span>
                </h3>
                <div className="price-tiles">
                  {teacher.prices.map((price) => (
                    <div className="ptile" key={price.id}>
                      <div className="s">{subjectName(price.subject)}</div>
                      <div className="g">{gradeName(price.grade)}</div>
                      <div className="a">
                        <Pin /> {areaName(price.area)} · {modeName(price.mode)}
                      </div>
                      <div className="p">
                        {price.pricePerHour} <small>ج/ساعة</small>
                      </div>
                    </div>
                  ))}
                </div>
              </div>

              <div className="panel">
                <h3>
                  المناطق اللي بيدرّس فيها{" "}
                  <span className="side">بيتحرك لـ {teacher.areas.length} مناطق</span>
                </h3>
                <div className="areas">
                  {teacher.areas.map((area) => (
                    <span className="area" key={area}>
                      {areaName(area)}
                    </span>
                  ))}
                </div>
                <p className="body" style={{ fontSize: 12.5, color: "var(--muted)", marginTop: 10 }}>
                  السعر بيختلف من منطقة للتانية لأن المواصلات جزء من التكلفة. أي منطقة مش موجودة في
                  القايمة ممكن تتفق عليها مع المدرس.
                </p>
              </div>

              <div className="panel">
                <h3>
                  التقييمات <span className="side">{teacher.reviewCount} تقييم من حصص مؤكدة</span>
                </h3>
                <p className="body" style={{ fontSize: 12.5, color: "var(--muted)" }}>
                  التقييم بيتكتب بس بعد ما المدرس والطالب يأكدوا إن الحصة حصلت. مفيش تقييم بيتكتب
                  قبل كده.
                </p>

                {teacher.reviews.length === 0 ? (
                  <div className="empty" style={{ marginTop: 14 }}>
                    <h3>لسه مفيش تقييمات</h3>
                    <p>{emptyReviews}</p>
                  </div>
                ) : (
                  teacher.reviews.map((review) => (
                    <div className="review" key={review.id}>
                      <div className="rv-top">
                        <div className="rv-av">{review.author.charAt(0)}</div>
                        <div className="rv-who">
                          <b>{review.author}</b>
                          {(review.grade || review.mode) && (
                            <span>
                              {[review.grade ? gradeName(review.grade) : null, review.mode ? modeName(review.mode) : null]
                                .filter(Boolean)
                                .join(" · ")}
                            </span>
                          )}
                        </div>
                        <div
                          style={{
                            marginInlineStart: "auto",
                            display: "flex",
                            alignItems: "center",
                            gap: 3,
                          }}
                        >
                          <Star /> <b style={{ fontSize: 12, color: "var(--navy)" }}>{review.score}</b>
                        </div>
                      </div>
                      <div className="rv-text">{review.text}</div>
                      <div className="rv-tags">
                        <span className="confirm">
                          <Check size={10} color="currentColor" /> حصة مؤكدة من الطرفين
                        </span>
                      </div>
                    </div>
                  ))
                )}
              </div>
            </main>

            <aside>
              <div className="side-card">
                <h3>التحقق</h3>
                {teacher.verification.map((item) => (
                  <div className="vrow" key={item.key}>
                    <span className="vok">
                      <Check />
                    </span>
                    <div className="t">
                      <b>{item.label}</b>
                      <span>{item.detail}</span>
                    </div>
                  </div>
                ))}
                <p style={{ fontSize: 11, color: "var(--muted)", lineHeight: 1.8, marginTop: 8 }}>
                  التحقق معناه إننا راجعنا البيانات دي. مش تقييم لمستوى التدريس.
                </p>
              </div>

              <div className="side-card">
                <div className="stats3">
                  <div className="s">
                    <b>{teacher.reviewCount}</b>
                    <span>تقييم</span>
                  </div>
                  <div className="s">
                    <b>{teacher.rating.toFixed(1)}</b>
                    <span>متوسط التقييم</span>
                  </div>
                  <div className="s">
                    <b>{teacher.confirmedSessions}</b>
                    <span>حصة مؤكدة</span>
                  </div>
                </div>
              </div>

              <div className="side-card cta-card" id="contact">
                <h3>إزاي تتواصل معاه؟</h3>
                {teacher.phoneIsPublic && teacher.phoneNumber ? (
                  <div className="phone-public">
                    <span>المدرس اختار إن رقمه يظهر للكل</span>
                    <a className="phone-number" href={`tel:${teacher.phoneNumber}`} dir="ltr">
                      {teacher.phoneNumber}
                    </a>
                  </div>
                ) : (
                  <p>
                    <b>الرقم بيظهر بعد موافقة المدرس.</b> مش عشان الصفحة ناقصة: المدرس بيختار
                    يخلي رقمه ظاهر للكل، أو يوصله لك بعد ما يقبل طلبك.
                  </p>
                )}
                <div className="cta-steps">
                  <div className="cs">
                    <i>1</i>
                    <span>اختار المادة والمرحلة والمنطقة</span>
                  </div>
                  <div className="cs">
                    <i>2</i>
                    <span>ابعت طلب حجز بالميعاد اللي يناسبك</span>
                  </div>
                  <div className="cs">
                    <i>3</i>
                    <span>لما يقبل، رقمه وبيانات المكان بيظهروا لك</span>
                  </div>
                </div>
                <RequestFlow slug={teacher.slug} teacherName={teacher.name} />
                <button className="btn ghost" type="button" disabled={!reviewUnlocked}>
                  اكتب تقييم
                </button>
                <p style={{ fontSize: 10.5, color: "#9FB3C4", marginTop: 8 }}>
                  التقييم بيفتح بعد حصة مؤكدة من الطرفين.
                </p>
              </div>

              <div className="side-card">
                <h3>قبل ما تحجز</h3>
                <div className="vrow">
                  <span className="vok"><Check /></span>
                  <div className="t">
                    <b>السعر مكتوب ومحدد</b>
                    <span>لكل مادة ومرحلة ومنطقة، مفيش رسوم زيادة</span>
                  </div>
                </div>
                <div className="vrow">
                  <span className="vok"><Check /></span>
                  <div className="t">
                    <b>الدفع بعد الحصة</b>
                    <span>بالتفاهم المباشر مع المدرس</span>
                  </div>
                </div>
                <div className="vrow">
                  <span className="vok"><Check /></span>
                  <div className="t">
                    <b>تقييم بعد التأكيد</b>
                    <span>بعد ما الطرفين يأكدوا إن الحصة حصلت</span>
                  </div>
                </div>
              </div>
            </aside>
          </div>
        </div>
      </div>

      <Footer />
    </>
  );
}
