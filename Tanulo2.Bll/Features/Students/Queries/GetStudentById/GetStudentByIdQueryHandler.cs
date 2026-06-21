using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Queries.GetStudentById
{
    public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, GetStudentByIdQueryResponse>
    {
        private readonly TanuloDBContext _dbContext;

        public GetStudentByIdQueryHandler(TanuloDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<GetStudentByIdQueryResponse> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            // FONTOS CQRS SZABÁLY: Olvasásnál mindig használjunk AsNoTracking()-et!
            // Ezzel hatalmas teljesítménynövekedést érünk el, mert az EF Core nem kezdi
            // el figyelni a memóriában az objektum változásait.
            var student = await _dbContext.Students
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Select(GetStudentByIdQueryResponse.Projection)
                .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

            if (student == null)
            {
                // Mivel van GlobalExceptionHandlerünk, ez szépen 400-as (vagy később 404-es)
                // hibaként fog megjelenni a kliensnél.
                return null;
            }

            // A kapott entitást "lefordítjuk" (mapping) arra a DTO-ra, amit a kliens vár
            return student;
        }
    }
}