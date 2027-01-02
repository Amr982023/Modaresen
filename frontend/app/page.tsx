import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";
import SearchForm from "@/components/SearchForm";
import TeacherCard from "@/components/TeacherCard";
import { CapIcon, ChatIcon, Check, Pin, ShieldIcon, Star } from "@/components/Icons";
import { getFeaturedTeachers, getPlatformStats } from "@/lib/teachers";

export default async function HomePage() {
  const [featured, stats] = await Promise.all([getFeaturedTeachers(4), getPlatformStats()]);

  return (
    <>
      <Header active="home" />

      <section className="hero">
        <div className="container hero-grid">
          <div className="hero-media">
            <img className="photo" src="/img/hero.jpg" alt="مدرس في فصل دراسي" />
            <div className="stat s1">
              <div className="ic">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#0B9E8A" strokeWidth="1.9" strokeLinecap="round" aria-hidden>
                  <circle cx="9" cy="8" r="3.2" />
                  <path d="M3 19.5a6 6 0 0 1 12 0" />
                  <path d="M16.5 6.2a3 3 0 0 1 0 5.6" />
                  <path d="M18.5 19.5a5.4 5.4 0 0 0-2.2-4.2" />
                </svg>
              </div>
              <div>
                <b>+{stats.teachers}</b>
                <span>مدرس متاح</span>
              </div>
            </div>
            <div className="stat s2">
              <div className="ic">
                <Star size={20} />
              </div>
              <div>
                <b>{stats.averageRating}</b>
                <span>متوسط التقييم</span>
              </div>
            </div>
            <div className="stat s3">
              <div className="ic">
                <Pin size={20} />
              </div>
              <div>
                <b>جميع مناطق</b>
                <span>بورسعيد</span>
              </div>
            </div>
          </div>

          <div className="hero-copy">
            <h1>
              ابحث عن أفضل المدرسين <span className="g">في بورسعيد</span>
            </h1>
            <div className="sub">
              <span>معلمك المناسب أقرب مما تتوقع.</span>
              <span>ابحث، تواصل، واتفق مباشرة، والسعر والتقييمات واضحة قبل ما تبدأ.</span>
            </div>
            <SearchForm />
          </div>
        </div>

        <div className="container">
          <div className="tiles">
            <div className="tile">
              <div className="ic"><ShieldIcon /></div>
              <div>
                <b>مدرسون موثوقون</b>
                <span>هوية وشهادة متحقق منهم</span>
              </div>
            </div>
            <div className="tile">
              <div className="ic"><ChatIcon /></div>
              <div>
                <b>تواصل مباشر</b>
                <span>طلبك بيروح للمدرس</span>
              </div>
            </div>
            <div className="tile">
              <div className="ic"><Star size={22} /></div>
              <div>
                <b>تقييمات حقيقية</b>
                <span>بعد حصة مؤكدة من الطرفين</span>
              </div>
            </div>
            <div className="tile">
              <div className="ic"><CapIcon /></div>
              <div>
                <b>جميع المراحل</b>
                <span>من الابتدائي للثانوي</span>
              </div>
            </div>
          </div>
        </div>
      </section>

      <section className="section" id="teachers">
        <div className="container">
          <div className="section-head">
            <div>
              <h2>مدرسون مميزون</h2>
              <p>أعلى تقييمات مؤكدة في بورسعيد، والأسعار لكل مادة ومرحلة ومنطقة.</p>
            </div>
            <Link className="link-more" href="/search">
              تصفح المزيد
            </Link>
          </div>
          <div className="cards4">
            {featured.map((card) => (
              <TeacherCard key={card.slug} card={card} />
            ))}
          </div>
        </div>
      </section>

      <section className="section alt" id="how">
        <div className="container">
          <div className="section-head">
            <div>
              <h2>كيف تعمل المنصة</h2>
              <p>من البحث لحد أول حصة: الخطوات واضحة، ومفيش وعود من غير دليل.</p>
            </div>
          </div>
          <div className="steps">
            <div className="step">
              <div className="n">1</div>
              <b>اختار المادة والمرحلة والمنطقة</b>
              <p>فلتر النتائج بالسعر والمنطقة والمرحلة، وقارن الملفات والمواد والأسعار.</p>
            </div>
            <div className="step">
              <div className="n">2</div>
              <b>ابعت طلب تواصل</b>
              <p>الطلب بيوصل للمدرس، وهو اللي يقبل أو يعتذر. رقم الموبايل بيظهر بعد القبول.</p>
            </div>
            <div className="step">
              <div className="n">3</div>
              <b>بعد الحصة، الطرفان يأكدوا</b>
              <p>التقييم بيتفتح بس بعد ما المدرس والطالب يأكدوا إن الحصة حصلت.</p>
            </div>
          </div>
          <div className="note-band">
            <Check size={18} color="#0B9E8A" width={1.9} />
            <span>
              <b>التحقق معناه إننا راجعنا الهوية والشهادة ورقم الموبايل.</b> مش تقييم لمستوى
              التدريس، وكل الأسعار بيحددها المدرس بنفسه لكل مادة ومرحلة ومنطقة.
            </span>
          </div>
        </div>
      </section>

      <Footer />
    </>
  );
}
