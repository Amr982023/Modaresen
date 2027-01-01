using Modaresen.Domain.Abstractions;
using Modaresen.Infrastructure.Persistence.Repositories;

namespace Modaresen.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ModaresenDbContext _context;

    public UnitOfWork(ModaresenDbContext context)
    {
        _context = context;
        Teachers = new TeacherRepository(context);
        ContactRequests = new ContactRequestRepository(context);
        Reviews = new ReviewRepository(context);
    }

    public ITeacherRepository Teachers { get; }
    public IContactRequestRepository ContactRequests { get; }
    public IReviewRepository Reviews { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
