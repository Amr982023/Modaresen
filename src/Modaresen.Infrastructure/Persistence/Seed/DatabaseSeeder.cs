using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
	public static async Task SeedAsync(ModaresenDbContext context, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (await EntityFrameworkQueryableExtensions.AnyAsync<Teacher>((IQueryable<Teacher>)context.Teachers, cancellationToken))
		{
			return;
		}
		Subject[] subjects = new Subject[8]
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
		Grade[] grades = new Grade[8]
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
		Area[] areas = new Area[8]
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
		await ((DbContext)context).SaveChangesAsync(cancellationToken);
		Teacher[] array = new Teacher[10]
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
		Dictionary<string, string> dictionary = new Dictionary<string, string>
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
		Teacher[] array2 = array;
		foreach (Teacher teacher in array2)
		{
			if (dictionary.TryGetValue(teacher.Slug, out var value))
			{
				teacher.SetMedia(value, "/img/cover.png");
			}
			if (teacher.Slug != "amira-fathy")
			{
				teacher.AddVerification(VerificationKind.Identity, "اتطابقت مع الاسم في الملف");
				teacher.AddVerification(VerificationKind.Degree, "صورة الشهادة اتراجعت");
				teacher.AddVerification(VerificationKind.Phone, "متأكد بكود على الموبايل");
				teacher.AddVerification(VerificationKind.TeachingPlace, "العنوان اتزار مرة");
			}
		}
		(string, string, string, string, SessionMode, decimal)[] array3 = new(string, string, string, string, SessionMode, decimal)[25]
		{
			("ahmed-mohamed-ali", "math", "sec3", "sharq", SessionMode.InPerson, 200m),
			("ahmed-mohamed-ali", "math", "sec3", "manakh", SessionMode.InPerson, 220m),
			("ahmed-mohamed-ali", "math", "sec2", "sharq", SessionMode.InPerson, 180m),
			("ahmed-mohamed-ali", "math", "prep3", "sharq", SessionMode.InPerson, 150m),
			("ahmed-mohamed-ali", "math", "prep3", "manakh", SessionMode.Online, 130m),
			("menna-elsayed", "math", "prep3", "zohour", SessionMode.InPerson, 180m),
			("menna-elsayed", "math", "prep2", "zohour", SessionMode.InPerson, 160m),
			("menna-elsayed", "math", "primary6", "zohour", SessionMode.InPerson, 120m),
			("mohamed-ibrahim", "physics", "sec3", "manakh", SessionMode.InPerson, 220m),
			("mohamed-ibrahim", "physics", "sec2", "manakh", SessionMode.InPerson, 190m),
			("mohamed-ibrahim", "physics", "sec3", "manakh", SessionMode.Online, 180m),
			("sara-mahmoud", "chemistry", "sec3", "arab", SessionMode.InPerson, 190m),
			("sara-mahmoud", "chemistry", "sec2", "arab", SessionMode.InPerson, 170m),
			("karim-abdelrahman", "math", "prep3", "janoub", SessionMode.InPerson, 150m),
			("karim-abdelrahman", "math", "prep2", "janoub", SessionMode.InPerson, 140m),
			("heba-mostafa", "math", "primary6", "dawahi", SessionMode.InPerson, 130m),
			("heba-mostafa", "math", "primary5", "dawahi", SessionMode.InPerson, 120m),
			("heba-mostafa", "math", "primary6", "zohour", SessionMode.Online, 110m),
			("youssef-hassan", "english", "sec3", "sharq", SessionMode.InPerson, 200m),
			("youssef-hassan", "english", "sec2", "sharq", SessionMode.InPerson, 180m),
			("nourhan-adel", "science", "prep3", "zohour", SessionMode.InPerson, 150m),
			("nourhan-adel", "science", "primary6", "zohour", SessionMode.InPerson, 120m),
			("hassan-elsayed", "arabic", "prep3", "arab", SessionMode.InPerson, 140m),
			("amira-fathy", "french", "sec3", "sharif", SessionMode.InPerson, 180m),
			("amira-fathy", "french", "sec1", "sharq", SessionMode.Online, 140m)
		};
		for (int i = 0; i < array3.Length; i++)
		{
			(string Teacher, string Subject, string Grade, string Area, SessionMode Mode, decimal Price) row2 = array3[i];
			Teacher teacher2 = array.First((Teacher t) => t.Slug == row2.Teacher);
			teacher2.SetPrice(SubjectId(row2.Subject), GradeId(row2.Grade), AreaId(row2.Area), row2.Mode, row2.Price);
			teacher2.AddArea(AreaId(row2.Area));
		}
		(string, string, int, int, int, SessionMode, int, string)[] obj = new(string, string, int, int, int, SessionMode, int, string)[5]
		{
			("ahmed-mohamed-ali", "منى ع.", SubjectId("math"), GradeId("sec3"), AreaId("sharq"), SessionMode.InPerson, 5, "شرح الرياضيات مع أحمد كان منظم جد\u064bا، بيبدأ من الأساسيات وبعدها بيدخل في الأسئلة."),
			("ahmed-mohamed-ali", "كريم س.", SubjectId("math"), GradeId("sec2"), AreaId("sharq"), SessionMode.InPerson, 5, "اتفقت معاه على 4 حصص في الشهر، والمواعيد كانت ثابتة."),
			("ahmed-mohamed-ali", "هالة م.", SubjectId("math"), GradeId("prep3"), AreaId("sharq"), SessionMode.InPerson, 4, "الشرح كويس والتعامل محترم. المكان في الشرق ومواصلاته سهلة."),
			("menna-elsayed", "سلمى ر.", SubjectId("math"), GradeId("prep3"), AreaId("zohour"), SessionMode.InPerson, 5, "بنتي كانت ضعيفة في الجبر وبقى مستواها أحسن بكتير بعد شهرين."),
			("mohamed-ibrahim", "أحمد ط.", SubjectId("physics"), GradeId("sec3"), AreaId("manakh"), SessionMode.InPerson, 5, "أسلوبه في المسائل مختلف، بيخليك تفهم القانون قبل ما تحفظه.")
		};
		List<Review> list = new List<Review>();
		int num = 0;
		(string, string, int, int, int, SessionMode, int, string)[] array4 = obj;
		for (int i = 0; i < array4.Length; i++)
		{
			(string Teacher, string Student, int Subject, int Grade, int Area, SessionMode Mode, int Score, string Text) row = array4[i];
			Teacher teacher3 = array.First((Teacher t) => t.Slug == row.Teacher);
			ContactRequest contactRequest = ContactRequest.Send(teacher3.Id, Guid.NewGuid(), row.Student, row.Subject, row.Grade, row.Area, row.Mode);
			contactRequest.Accept();
			contactRequest.ConfirmByStudent();
			contactRequest.ConfirmByTeacher();
			Review item = Review.CreateFromConfirmedInteraction(contactRequest, row.Score, row.Text);
			list.Add(item);
			context.ContactRequests.Add(contactRequest);
			teacher3.ApplyReview(row.Score);
			teacher3.RegisterConfirmedSession();
			num++;
		}
		array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Approve("seed");
		}
		context.Teachers.AddRange(array);
		context.Reviews.AddRange((IEnumerable<Review>)list);
		await ((DbContext)context).SaveChangesAsync(cancellationToken);
		int AreaId(string slug)
		{
			string slug4 = slug;
			return areas.First((Area a) => a.Slug == slug4).Id;
		}
		int GradeId(string slug)
		{
			string slug2 = slug;
			return grades.First((Grade g) => g.Slug == slug2).Id;
		}
		int SubjectId(string slug)
		{
			string slug3 = slug;
			return subjects.First((Subject s) => s.Slug == slug3).Id;
		}
	}

	public static async Task BackfillMediaAsync(ModaresenDbContext context, CancellationToken cancellationToken = default(CancellationToken))
	{
		Dictionary<string, string> photos = new Dictionary<string, string>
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
		List<Teacher> list = await EntityFrameworkQueryableExtensions.ToListAsync<Teacher>(((IQueryable<Teacher>)context.Teachers).Where((Teacher t) => t.PhotoUrl == "" || t.CoverUrl == ""), cancellationToken);
		foreach (Teacher item in list)
		{
			string value;
			string text = (photos.TryGetValue(item.Slug, out value) ? value : "/img/t1.png");
			item.SetMedia(string.IsNullOrEmpty(item.PhotoUrl) ? text : item.PhotoUrl, string.IsNullOrEmpty(item.CoverUrl) ? "/img/cover.png" : item.CoverUrl);
		}
		if (list.Count > 0)
		{
			await ((DbContext)context).SaveChangesAsync(cancellationToken);
		}
	}
}
