import Link from "next/link";
import Header from "@/components/Header";
import Footer from "@/components/Footer";
import SearchForm from "@/components/SearchForm";
import TeacherCard from "@/components/TeacherCard";
import { CapIcon, ChatIcon, Check, Pin, ShieldIcon, Star } from "@/components/Icons";
import { getFeaturedTeachers, getPlatformStats } from "@/lib/teachers";
import ScrollReveal from "@/components/ScrollReveal";

export default async function HomePage() {
  const [featured, stats] = await Promise.all([getFeaturedTeachers(4), getPlatformStats()]);

  return (
    <>
      <ScrollReveal />
      <Header active="home" />

      <section className="hero">
        <div className="container hero-grid">
          <div className="hero-media" data-reveal>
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

          <div className="hero-copy" data-reveal style={{ transitionDelay: "90ms" }}>
            <h1>
              ابحث عن أفضل المدرسين <span className="g">في بورسعيد</span>
            </h1>
            <div className="sub">
              <span>معلمك المناسب أقرب مما تتوقع.</span>
              <span>ابحث، تواصل، واتفق مباشرة، والسعر والتقييمات واضحة قبل ما تبدأ.</span>
            </div>
            <SearchForm />
            <div className="hero-trust">
              <span><Check size={14} color="#0B9E8A" width={2} /> كل ملف بيتراجع قبل النشر</span>
              <span><Check size={14} color="#0B9E8A" width={2} /> تقييمات من حصص مؤكدة</span>
              <span><Check size={14} color="#0B9E8A" width={2} /> تواصل مباشر من غير وسيط</span>
            </div>
          </div>
        </div>

        <div className="container">
          <div className="tiles" data-reveal-group>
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
          <div className="section-head" data-reveal>
            <div>
              <span className="eyebrow">مدرسون في بورسعيد</span>
              <h2>مدرسون مميزون</h2>
              <p>أعلى تقييمات مؤكدة في بورسعيد، والأسعار لكل مادة ومرحلة ومنطقة.</p>
            </div>
            <Link className="link-more" href="/search">
              تصفح المزيد
            </Link>
          </div>
          <div className="cards4" data-reveal-group>
            {featured.map((card) => (
              <TeacherCard key={card.slug} card={card} />
            ))}
          </div>
        </div>
      </section>

      <section className="section alt" id="how">
        <div className="container">
          <div className="section-head" data-reveal>
            <div>
              <span className="eyebrow">أربع خطوات</span>
              <h2>كيف تعمل المنصة</h2>
              <p>من البحث لحد أول حصة: الخطوات واضحة، ومفيش وعود من غير دليل.</p>
            </div>
          </div>
          <div className="steps steps4" data-reveal-group>
            <div className="step">
              <div className="n">1</div>
              <b>اختار المادة والمرحلة والمنطقة</b>
              <p>النتايج بتتفلتر على طول، والسعر بيظهر على كل ملف قبل أي تواصل — السعر لكل مادة ومرحلة ومنطقة، مش سعر واحد للمدرس.</p>
            </div>
            <div className="step">
              <div className="n">2</div>
              <b>ابعت طلب تواصل</b>
              <p>الطلب بيروح للمدرس لوحده، وفيه المادة والمرحلة والمنطقة اللي اختارتها. مش لازم تكتب رقمك ولا بياناتك في مكان عام.</p>
            </div>
            <div className="step">
              <div className="n">3</div>
              <b>المدرس يقبل، والرقم يظهر</b>
              <p>رقم المدرس بيظهر لك بعد ما يقبل الطلب بس، إلا لو هو اختار إنه ظاهر للكل. لو اعتذر، بتجرّب مدرس تاني من غير أي التزام.</p>
            </div>
            <div className="step">
              <div className="n">4</div>
              <b>بعد الحصة، الطرفان يأكدوا</b>
              <p>لما انت والمدرس تأكدوا إن الحصة حصلت، التقييم بيفتح. التقييم بيظهر باسم «طالب» وبيتحسب في متوسط المدرس.</p>
            </div>
          </div>
          <div className="note-band" data-reveal>
            <Check size={18} color="#0B9E8A" width={1.9} />
            <span>
              <b>التحقق معناه إننا راجعنا الهوية والشهادة ورقم الموبايل.</b> مش تقييم لمستوى
              التدريس، وكل الأسعار بيحددها المدرس بنفسه لكل مادة ومرحلة ومنطقة.
            </span>
          </div>
        </div>
      </section>

      <section className="section" id="trust">
        <div className="container">
          <div className="section-head" data-reveal>
            <div>
              <span className="eyebrow">الثقة</span>
              <h2>مين بيراجع المدرسين، وإزاي</h2>
              <p>مفيش علامة توثيق بتتضاف لوحدها، ومفيش تقييم من غير حصة حصلت.</p>
            </div>
          </div>
          <div className="steps steps3" data-reveal-group>
            <div className="step">
              <div className="n">
                <ShieldIcon />
              </div>
              <b>توثيق بمستندات</b>
              <p>
                المدرس بيرفع صورة بطاقة الرقم القومي والشهادة وإثبات رقم الموبايل ومكان التدريس، والإدارة
                بتراجع كل مستند لوحده قبل ما يتحسب توثيق. المستندات مش بتظهر لأي طالب.
              </p>
            </div>
            <div className="step">
              <div className="n">
                <Star />
              </div>
              <b>تقييم بعد حصة مؤكدة</b>
              <p>
                التقييم بيفتح بعد ما الطالب والمدرس يأكدوا إن الحصة حصلت. تقييم واحد لكل حصة، ومفيش
                تقييم من حد ما حجزش.
              </p>
            </div>
            <div className="step">
              <div className="n">
                <Check />
              </div>
              <b>سعر واضح قبل أي تواصل</b>
              <p>
                السعر لكل مادة ومرحلة ومنطقة، وبيظهر على الملف قبل ما تبعت طلب. المدرس اللي مفيش له سعر
                محدد مش بيظهر في نتايج البحث.
              </p>
            </div>
          </div>
          {stats.teachers > 0 && (
            <p className="demo-note" data-reveal style={{ marginTop: 18 }}>
              على المنصة دلوقتي <b>{stats.teachers}</b> مدرس، في <b>{stats.areas}</b> مناطق في بورسعيد.
            </p>
          )}
        </div>
      </section>

      <section className="section" id="faq">
        <div className="container">
          <div className="section-head" data-reveal>
            <div>
              <span className="eyebrow">قبل ما تبدأ</span>
              <h2>الأسئلة الشائعة</h2>
              <p>أكتر حاجات بتتسأل قبل أول تواصل، بإجابات من اللي المنصة بتعمله فعلاً دلوقتي.</p>
            </div>
          </div>
          <div className="faq" data-reveal-group>
            <details>
              <summary>أعرف منين إن المدرس حقيقي؟</summary>
              <p>
                بنراجع الهوية الوطنية والشهادة الدراسية ورقم الموبايل ومكان التدريس، والعلامة الزرقاء
                على الملف معناها إن المستندات دي اتشافت. دي مش شهادة على مستوى الشرح، عشان كده
                التقييمات موجودة — وهي بتتكتب بعد حصة مؤكدة من الطرفين بس.
              </p>
            </details>
            <details>
              <summary>أشوف رقم المدرس إمتى؟</summary>
              <p>
                بعد ما تبعت طلب والمدرس يقبل، الرقم بيظهر لك في صفحة حسابك. لو المدرس اختار إن رقمه
                يظهر للكل، هتلاقيه على الملف على طول. الرقم عمره ما بيظهر في نتائج البحث.
              </p>
            </details>
            <details>
              <summary>هل المنصة بفلوس؟</summary>
              <p>
                لأ. التسجيل والنشر والبحث والتواصل مجاني دلوقتي، ومفيش أي نسبة على سعر الحصة. الدفع
                بيحصل بينك وبين المدرس مباشرة، مش من خلال الموقع.
              </p>
            </details>
            <details>
              <summary>التقييمات بتتأكد إزاي؟</summary>
              <p>
                التقييم بيفتح بعد ما الطالب والمدرس يأكدوا إن الحصة حصلت. من غير تأكيد الطرفين مفيش
                تقييم، والتقييم بيظهر باسم «طالب» من غير بياناتك.
              </p>
            </details>
            <details>
              <summary>لو المدرس مردش على الطلب؟</summary>
              <p>
                الطلب بيفضل منتظر لحد ما يرد. تقدر تقفله من صفحتك وتجرّب مدرس تاني، ومفيش أي فلوس
                بتتحرك في أي مرحلة.
              </p>
            </details>
            <details>
              <summary>أنا مدرس، أنضم إزاي؟</summary>
              <p>
                من صفحة «سجّل ملفك»، بتعمل حساب وتكتب بياناتك وأسعارك لكل مادة ومرحلة ومنطقة. الملف
                بيتعرض على الإدارة قبل النشر، وبعد الاعتماد بيظهر في البحث. من غير سعر الملف مش
                بيظهر.
              </p>
            </details>
          </div>
        </div>
      </section>

      <Footer />
    </>
  );
}
