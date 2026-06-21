using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Students.Queries.SearchStudent
{
    public class SearchStudentQueryHandler :
        IRequestHandler<SearchStudentQueryRequest, SearchStudentQueryResponse>
    {
        private TanuloDBContext context;
        public SearchStudentQueryHandler(TanuloDBContext context)
        {
            this.context = context;
        }
        public async Task<SearchStudentQueryResponse> Handle(SearchStudentQueryRequest request, CancellationToken cancellationToken)
        {
            var query = context.Students.AsNoTracking().AsQueryable();

            // 2. Opcionális szűrés felépítése
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();

                // Az EF Core ezt LIKE '%term%' SQL paranccsá fordítja.
                // SQL Server esetében alapértelmezetten Case Insensitive (kis/nagybetű független).
                query = query.Where(s =>
                    s.PersonInfo.FirstName.Contains(term) ||
                    s.PersonInfo.LastName.Contains(term) ||
                    s.PersonInfo.EmailAddress.Contains(term));
            }

            // 3. Összeszorozzuk, hogy hány találat van összesen (a lapozás ellenére)
            var totalCount = await query.CountAsync(cancellationToken);

            // 4. Lapozás és adatkivétel végrehajtása
            var students = await query
                .OrderBy(s => s.PersonInfo.LastName)   // Rendezzük név szerint
                .ThenBy(s => s.PersonInfo.FirstName)
                .Skip((request.PageNumber - 1) * request.PageSize) // Átugorjuk az előző oldalakat
                .Take(request.PageSize) // Csak a kért mennyiséget (pl. 20) hozzuk el
                .Select(SearchStudentResponse.Projection) // Csak a 4 oszlopot kérjük le
                .ToListAsync(cancellationToken); // ITT FUT LE A MÁSODIK SQL PARANCS!

            return new SearchStudentQueryResponse
            {
                TotalCount = totalCount,
                Items = students
            };

        }
    }
}
