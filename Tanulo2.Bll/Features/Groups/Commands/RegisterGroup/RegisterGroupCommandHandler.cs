using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Groups.Commands.RegisterGroup
{
    public class RegisterGroupCommandHandler : IRequestHandler<RegisterGroupCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public RegisterGroupCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(RegisterGroupCommandRequest request, CancellationToken cancellationToken)
        {
            // Lekérdezzük a megadott azonosítójú diákokat
            var students = await _context.Students
                .Where(s => request.StudentIds.Contains(s.Id))
                .ToListAsync(cancellationToken);

            // Validáció: minden megadott diáknak léteznie kell
            if (request.StudentIds.Any() && students.Count != request.StudentIds.Count)
            {
                throw new Exception("Egy vagy több megadott diák nem található az adatbázisban.");
            }

            // Új csoport létrehozása a bemeneti adatokkal
            var group = new Group
            {
                Name = request.Name,
                LessonInfo = new LessonInfo
                {
                    Duration = request.Duration,
                    Price = request.Price,
                    MeetingLink = request.MeetingLink,
                    AbsentMustPay = request.AbsentMustPay
                },
                Students = students
            };

            _context.Groups.Add(group);
            await _context.SaveChangesAsync(cancellationToken);

            return group.Id;
        }
    }
}