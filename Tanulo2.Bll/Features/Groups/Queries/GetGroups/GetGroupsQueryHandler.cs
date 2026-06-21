using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Groups.Queries.GetGroups
{
    public class GetGroupsQueryHandler : IRequestHandler<GetGroupsQueryRequest, GetGroupsQueryResponse>
    {
        private readonly TanuloDBContext _context;

        public GetGroupsQueryHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<GetGroupsQueryResponse> Handle(GetGroupsQueryRequest request, CancellationToken cancellationToken)
        {
            // Alap lekérdezés, csak olvasásra optimalizálva
            var query = _context.Groups
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Include(g => g.Students)
                    .ThenInclude(s => s.PersonInfo)
                .AsQueryable();

            // Dinamikus szűrés a keresőszó alapján
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchTerm = request.SearchTerm.ToLower();

                query = query.Where(g =>
                    // Szűrés a csoport nevére
                    g.Name.ToLower().Contains(searchTerm) ||

                    // Szűrés a benne lévő diákok nevére (Vezetéknév + Keresztnév formátumban)
                    g.Students.Any(s => (s.PersonInfo.LastName + " " + s.PersonInfo.FirstName).ToLower().Contains(searchTerm))
                );
            }

            // Lekérdezzük és transzformáljuk az adatokat memóriába
            var groups = await query
                .Select(g => new
                {
                    g.Id,
                    g.Name,
                    g.LessonInfo.Duration,
                    g.LessonInfo.Price,
                    g.IsArchived, // Feltételezve, hogy a BaseEntity-ben benne van
                    Students = g.Students.Select(s => $"{s.PersonInfo.LastName} {s.PersonInfo.FirstName}").ToList()
                })
                .ToListAsync(cancellationToken);

            var response = new GetGroupsQueryResponse();

            // Kétfelé válogatjuk a listát a válasz objektumba
            foreach (var g in groups)
            {
                var dto = new GroupLookupDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Duration = g.Duration,
                    Price = g.Price,
                    StudentCount = g.Students.Count,
                    StudentNames = g.Students
                };

                if (g.IsArchived)
                {
                    response.ArchivedGroups.Add(dto);
                }
                else
                {
                    response.ActiveGroups.Add(dto);
                }
            }

            // Opcionális: Rendezzük a listákat név szerint
            response.ActiveGroups = response.ActiveGroups.OrderBy(g => g.Name).ToList();
            response.ArchivedGroups = response.ArchivedGroups.OrderBy(g => g.Name).ToList();

            return response;
        }
    }
}