using Modaresen.Domain.Entities;
using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;
using Xunit;

namespace Modaresen.UnitTests;

public class DomainRulesTests
{
    private static ContactRequest PendingRequest() =>
        ContactRequest.Send(Guid.NewGuid(), Guid.NewGuid(), "طالب تجريبي", 1, 1, 1, SessionMode.InPerson);

    [Fact]
    public void Teacher_phone_is_hidden_until_the_teacher_accepts()
    {
        var request = PendingRequest();
        Assert.False(request.TeacherPhoneIsVisible);

        request.Accept();

        Assert.True(request.TeacherPhoneIsVisible);
        Assert.Equal(ContactRequestStatus.Accepted, request.Status);
    }

    [Fact]
    public void Review_cannot_exist_without_a_confirmed_interaction()
    {
        var request = PendingRequest();
        request.Accept();

        Assert.Throws<DomainException>(() =>
            Review.CreateFromConfirmedInteraction(request, 5, "ممتاز"));
    }

    [Fact]
    public void Review_is_allowed_after_both_sides_confirm()
    {
        var request = PendingRequest();
        request.Accept();
        request.ConfirmByStudent();

        var review = Review.CreateFromConfirmedInteraction(request, 5, "ممتاز");

        Assert.Equal(request.TeacherId, review.TeacherId);
        Assert.Equal(5, review.Score);
    }

    [Fact]
    public void A_confirmed_interaction_cannot_be_cancelled()
    {
        var request = PendingRequest();
        request.Accept();
        request.ConfirmByStudent();

        Assert.Throws<DomainException>(request.Cancel);
    }

    [Fact]
    public void Price_must_be_positive()
    {
        var teacher = new Teacher("test-teacher", "مدرس تجريبي", "مدرس رياضيات", 1);

        Assert.Throws<DomainException>(() =>
            teacher.SetPrice(1, 1, 1, SessionMode.InPerson, 0));
    }

    [Fact]
    public void Setting_a_price_twice_updates_the_same_price_point()
    {
        var teacher = new Teacher("test-teacher", "مدرس تجريبي", "مدرس رياضيات", 1);

        teacher.SetPrice(1, 1, 1, SessionMode.InPerson, 200);
        teacher.SetPrice(1, 1, 1, SessionMode.InPerson, 220);

        Assert.Single(teacher.Prices);
        Assert.Equal(220, teacher.Prices.First().PricePerHour);
    }
}
