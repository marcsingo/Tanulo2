using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Dal.Model;

namespace Tanulo2.Bll.Features.Groups.Commands.UpdateGroup
{
    public class UpdateGroupCommandHandler : IRequestHandler<UpdateGroupCommandRequest, int>
    {
        private readonly TanuloDBContext _context;

        public UpdateGroupCommandHandler(TanuloDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateGroupCommandRequest request, CancellationToken cancellationToken)
        {
            // 1. Csoport betöltése a diákokkal együtt
            var group = await _context.Groups
                .Include(g => g.Students)
                .FirstOrDefaultAsync(g => g.Id == request.GroupId, cancellationToken);

            if (group == null)
            {
                throw new Exception($"A csoport nem található (ID: {request.GroupId})");
            }

            // 2. Alapadatok és Name frissítése
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                group.Name = request.Name;
            }

            // 3. LessonInfo frissítése
            if (request.Duration.HasValue) group.LessonInfo.Duration = request.Duration.Value;
            if (request.Price.HasValue) group.LessonInfo.Price = request.Price.Value;
            if (request.MeetingLink != null) group.LessonInfo.MeetingLink = request.MeetingLink;
            if (request.AbsentMustPay.HasValue) group.LessonInfo.AbsentMustPay = request.AbsentMustPay.Value;

            // 4. Diákok szinkronizálása (Hozzáadás / Elvétel)
            if (request.StudentIds != null)
            {
                // Kik vannak most benne?
                var currentStudentIds = group.Students.Select(s => s.Id).ToList();

                // Kik azok, akiket el kell távolítani?
                var studentsToRemove = group.Students
                    .Where(s => !request.StudentIds.Contains(s.Id))
                    .ToList();

                foreach (var student in studentsToRemove)
                {
                    group.Students.Remove(student);
                }

                // Kik azok, akiket hozzá kell adni?
                var studentIdsToAdd = request.StudentIds
                    .Where(id => !currentStudentIds.Contains(id))
                    .ToList();

                if (studentIdsToAdd.Any())
                {
                    var newStudents = await _context.Students
                        .Where(s => studentIdsToAdd.Contains(s.Id))
                        .ToListAsync(cancellationToken);

                    foreach (var student in newStudents)
                    {
                        group.Students.Add(student);
                    }
                }
            }

            group.LastUpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            return group.Id;
        }
    }
}