using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Seed;

/// <summary>
/// Development seed data. Every teacher, price and review here is invented for Port Said;
/// nothing in it is a claim about a real person. Run once against an empty database.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(ModaresenDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Teachers.AnyAsync(cancellationToken)) return;

        var subjects = new[]
        {
            new Subject("رياضيات", "math"),
            new Subject("فيزياء", "physics"),
            new Subject("كيمياء", "chemistry"),
            new Subject("أحياء", "biology"),
            new Subject("إنجليزي", "english"),
            new Subject("عربي", "arabic"),
            new Subject("علوم", "science"),
            new Subject("فرنساوي", "french")
        };
        var grades = new[]
        {
            new Grade("الخامس الابتدائي", "primary5", "primary", 1),
            new Grade("السادس الابتدائي", "primary6", "primary", 2),
            new Grade("الأول الإعدادي", "prep1", "prep", 3),
            new Grade("الثاني الإعدادي", "prep2", "prep", 4),
            new Grade("الثالث الإعدادي", "prep3", "prep", 5),
            new Grade("الأول الثانوي", "sec1", "secondary", 6),
            new Grade("الثاني الثانوي", "sec2", "secondary", 7),
            new Grade("الثالث الثانوي", "sec3", "secondary", 8)
        };
        var areas = new[]
        {
            new Area("الشرق", "sharq"),
            new Area("المناخ", "manakh"),
            new Area("الزهور", "zohour"),
            new Area("العرب", "arab"),
            new Area("الجنوب", "janoub"),
            new Area("الضواحي", "dawahi"),
            new Area("حي الشريف", "sharif"),
            new Area("بورفؤاد", "portfouad")
        };

        context.Subjects.AddRange(subjects);
        context.Grades.AddRange(grades);
        context.Areas.AddRange(areas);
        await context.SaveChangesAsync(cancellationToken);

        int SubjectId(string slug) => subjects.First(s => s.Slug == slug).Id;
        int GradeId(string slug) => grades.First(g => g.Slug == slug).Id;
        int AreaId(string slug) => areas.First(a => a.Slug == slug).Id;

        var teachers = new[]
        {
            new Teacher("ahmed-mohamed-ali", "أحمد محمد علي", "مدرس رياضيات للثانوي والإعدادي", AreaId("sharq")),
            new Teacher("menna-elsayed", "منة الله السيد", "مدرس رياضيات للابتدائي والإعدادي", AreaId("zohour")),
            new Teacher("mohamed-ibrahim", "محمد إبراهيم", "مدرس فيزياء للثانوي", AreaId("manakh")),
            new Teacher("sara-mahmoud", "سارة محمود", "مدرس كيمياء للثانوي", AreaId("arab")),
            new Teacher("karim-abdelrahman", "كريم عبد الرحمن", "مدرس رياضيات للإعدادي", AreaId("janoub")),
            new Teacher("heba-mostafa", "هبة مصطفى", "مدرس رياضيات للابتدائي", AreaId("dawahi")),
            new Teacher("youssef-hassan", "يوسف حسن", "مدرس إنجليزي للثانوي", AreaId("sharq")),
            new Teacher("nourhan-adel", "نورهان عادل", "مدرس علوم للابتدائي والإعدادي", AreaId("zohour")),
            new Teacher("hassan-elsayed", "حسن السيد", "مدرس عربي للمرحلة الإعدادية", AreaId("arab")),
            new Teacher("amira-fathy", "أميرة فتحي", "مدرس فرنساوي للثانوي", AreaId("sharif"))
        };

        // Photos and cover are served by the frontend, so the paths are relative.
        var photoFor = new Dictionary<string, string>
        {
            ["ahmed-mohamed-ali"] = "/img/t1.png",
            ["menna-elsayed"] = "/img/t2.png",
            ["mohamed-ibrahim"] = "/img/t3.png",
            ["sara-mahmoud"] = "/img/t4.png",
            ["karim-abdelrahman"] = "/img/t6.png",
            ["heba-mostafa"] = "/img/t5.png",
            ["youssef-hassan"] = "/img/t3.png",
            ["nourhan-adel"] = "/img/t2.png",
            ["hassan-elsayed"] = "/img/t6.png",
            ["amira-fathy"] = "/img/t5.png"
        };

        foreach (var teacher in teachers)
        {
            if (photoFor.TryGetValue(teacher.Slug, out var photo))
                teacher.SetMedia(photo, "/img/cover.png");
            // amira-fathy is deliberately left unverified so the unverified state is visible.
            if (teacher.Slug != "amira-fathy")
            {
                teacher.AddVerification(VerificationKind.Identity, "اتطابقت مع الاسم في الملف");
                teacher.AddVerification(VerificationKind.Degree, "صورة الشهادة اتراجعت");
                teacher.AddVerification(VerificationKind.Phone, "متأكد بكود على الموبايل");
                teacher.AddVerification(VerificationKind.TeachingPlace, "العنوان اتزار مرة");
            }
        }

        var prices = new (string Teacher, string Subject, string Grade, string Area, SessionMode Mode, decimal Price)[]
        {
            ("ahmed-mohamed-ali", "math", "sec3", "sharq", SessionMode.InPerson, 200),
            ("ahmed-mohamed-ali", "math", "sec3", "manakh", SessionMode.InPerson, 220),
            ("ahmed-mohamed-ali", "math", "sec2", "sharq", SessionMode.InPerson, 180),
            ("ahmed-mohamed-ali", "math", "prep3", "sharq", SessionMode.InPerson, 150),
            ("ahmed-mohamed-ali", "math", "prep3", "manakh", SessionMode.Online, 130),
            ("menna-elsayed", "math", "prep3", "zohour", SessionMode.InPerson, 180),
            ("menna-elsayed", "math", "prep2", "zohour", SessionMode.InPerson, 160),
            ("menna-elsayed", "math", "primary6", "zohour", SessionMode.InPerson, 120),
            ("mohamed-ibrahim", "physics", "sec3", "manakh", SessionMode.InPerson, 220),
            ("mohamed-ibrahim", "physics", "sec2", "manakh", SessionMode.InPerson, 190),
            ("mohamed-ibrahim", "physics", "sec3", "manakh", SessionMode.Online, 180),
            ("sara-mahmoud", "chemistry", "sec3", "arab", SessionMode.InPerson, 190),
            ("sara-mahmoud", "chemistry", "sec2", "arab", SessionMode.InPerson, 170),
            ("karim-abdelrahman", "math", "prep3", "janoub", SessionMode.InPerson, 150),
            ("karim-abdelrahman", "math", "prep2", "janoub", SessionMode.InPerson, 140),
            ("heba-mostafa", "math", "primary6", "dawahi", SessionMode.InPerson, 130),
            ("heba-mostafa", "math", "primary5", "dawahi", SessionMode.InPerson, 120),
            ("heba-mostafa", "math", "primary6", "zohour", SessionMode.Online, 110),
            ("youssef-hassan", "english", "sec3", "sharq", SessionMode.InPerson, 200),
            ("youssef-hassan", "english", "sec2", "sharq", SessionMode.InPerson, 180),
            ("nourhan-adel", "science", "prep3", "zohour", SessionMode.InPerson, 150),
            ("nourhan-adel", "science", "primary6", "zohour", SessionMode.InPerson, 120),
            ("hassan-elsayed", "arabic", "prep3", "arab", SessionMode.InPerson, 140),
            ("amira-fathy", "french", "sec3", "sharif", SessionMode.InPerson, 180),
            ("amira-fathy", "french", "sec1", "sharq", SessionMode.Online, 140)
        };

        foreach (var row in prices)
        {
            var teacher = teachers.First(t => t.Slug == row.Teacher);
            teacher.SetPrice(SubjectId(row.Subject), GradeId(row.Grade), AreaId(row.Area), row.Mode, row.Price);
            teacher.AddArea(AreaId(row.Area));
        }

        // karim-abdelrahman and the unverified teacher keep no reviews, so the empty state has data behind it.
        // Reviews are created the only way the domain allows: through a confirmed interaction.
        var seededReviews = new (string Teacher, string Student, int Subject, int Grade, int Area, SessionMode Mode, int Score, string Text)[]
        {
            ("ahmed-mohamed-ali", "منى ع.", SubjectId("math"), GradeId("sec3"), AreaId("sharq"), SessionMode.InPerson, 5,
                "شرح الرياضيات مع أحمد كان منظم جدًا، بيبدأ من الأساسيات وبعدها بيدخل في الأسئلة."),
            ("ahmed-mohamed-ali", "كريم س.", SubjectId("math"), GradeId("sec2"), AreaId("sharq"), SessionMode.InPerson, 5,
                "اتفقت معاه على 4 حصص في الشهر، والمواعيد كانت ثابتة."),
            ("ahmed-mohamed-ali", "هالة م.", SubjectId("math"), GradeId("prep3"), AreaId("sharq"), SessionMode.InPerson, 4,
                "الشرح كويس والتعامل محترم. المكان في الشرق ومواصلاته سهلة."),
            ("menna-elsayed", "سلمى ر.", SubjectId("math"), GradeId("prep3"), AreaId("zohour"), SessionMode.InPerson, 5,
                "بنتي كانت ضعيفة في الجبر وبقى مستواها أحسن بكتير بعد شهرين."),
            ("mohamed-ibrahim", "أحمد ط.", SubjectId("physics"), GradeId("sec3"), AreaId("manakh"), SessionMode.InPerson, 5,
                "أسلوبه في المسائل مختلف، بيخليك تفهم القانون قبل ما تحفظه.")
        };

        var reviews = new List<Review>();
        var requestCounter = 0;
        foreach (var row in seededReviews)
        {
            var teacher = teachers.First(t => t.Slug == row.Teacher);
            var request = ContactRequest.Send(
                teacher.Id,
                Guid.NewGuid(),
                row.Student,
                row.Subject,
                row.Grade,
                row.Area,
                row.Mode);
            request.Accept();
            request.ConfirmByStudent();

            var review = Review.CreateFromConfirmedInteraction(request, row.Score, row.Text);
            reviews.Add(review);
            context.ContactRequests.Add(request);

            teacher.ApplyReview(row.Score);
            teacher.RegisterConfirmedSession();
            requestCounter++;
        }

        context.Teachers.AddRange(teachers);
        context.Reviews.AddRange(reviews);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Demo-data maintenance: fills the photo and cover paths on rows seeded before they existed.
    /// Safe to run on every start; it only touches rows where the path is empty.
    /// </summary>
    public static async Task BackfillMediaAsync(ModaresenDbContext context, CancellationToken cancellationToken = default)
    {
        var photos = new Dictionary<string, string>
        {
            ["ahmed-mohamed-ali"] = "/img/t1.png",
            ["menna-elsayed"] = "/img/t2.png",
            ["mohamed-ibrahim"] = "/img/t3.png",
            ["sara-mahmoud"] = "/img/t4.png",
            ["karim-abdelrahman"] = "/img/t6.png",
            ["heba-mostafa"] = "/img/t5.png",
            ["youssef-hassan"] = "/img/t3.png",
            ["nourhan-adel"] = "/img/t2.png",
            ["hassan-elsayed"] = "/img/t6.png",
            ["amira-fathy"] = "/img/t5.png"
        };

        var teachers = await context.Teachers.Where(t => t.PhotoUrl == "" || t.CoverUrl == "").ToListAsync(cancellationToken);
        foreach (var teacher in teachers)
        {
            var photo = photos.TryGetValue(teacher.Slug, out var p) ? p : "/img/t1.png";
            teacher.SetMedia(string.IsNullOrEmpty(teacher.PhotoUrl) ? photo : teacher.PhotoUrl,
                             string.IsNullOrEmpty(teacher.CoverUrl) ? "/img/cover.png" : teacher.CoverUrl);
        }

        if (teachers.Count > 0) await context.SaveChangesAsync(cancellationToken);
}
}
