using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Queries.GetAllStudent
{
    public class GetAllStudentsQueryHandler : IRequestHandler<GetAllStudentQuery, GetAllStudentsListResponse>
    {
        private readonly TanuloDBContext dbContext;

        public GetAllStudentsQueryHandler(TanuloDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<GetAllStudentsListResponse> Handle(GetAllStudentQuery request, CancellationToken cancellationToken)
        {
            var all = await dbContext.Students
                .IgnoreQueryFilters()
                .AsNoTracking()
                .OrderBy(s => s.PersonInfo.LastName)
                .ThenBy(s => s.PersonInfo.FirstName)
                .Select(GetAllStudentsQueryResponse.Projection)
                .ToListAsync(cancellationToken);

            return new GetAllStudentsListResponse
            {
                ActiveStudents = all.Where(s => !s.IsArchived).ToList(),
                ArchivedStudents = all.Where(s => s.IsArchived).ToList()
            };
        }
    }
}
