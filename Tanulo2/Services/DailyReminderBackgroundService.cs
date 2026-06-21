using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using Tanulo2.Bll.Features.Lessons.Commands.SendRemindersByDate;
using Tanulo2.Dal.Model;

namespace Tanulo2.ApiService.Services
{
    public class DailyReminderBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DailyReminderBackgroundService> _logger;

        public DailyReminderBackgroundService(IServiceScopeFactory scopeFactory, ILogger<DailyReminderBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var reminderTime = await GetReminderTimeAsync(stoppingToken);

                    if (reminderTime == null)
                    {
                       await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                        continue;
                    }

                    // Mindig budapesti időben számolunk, mert a DailyReminderTime és
                    // a lecke StartDate-ek is budapesti helyi időt tárolnak.
                    var budapestTz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Budapest");
                    var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, budapestTz);
                    var todayRun = now.Date.Add(reminderTime.Value.ToTimeSpan());
                    var nextRun = todayRun > now ? todayRun : todayRun.AddDays(1);
                    var delay = nextRun - now;

                    _logger.LogInformation("[DailyReminder] Következő küldés: {NextRun} (Budapest)", nextRun.ToString("yyyy-MM-dd HH:mm"));

                    // Max 1 óránként ébred fel, hogy a beállítás-változás hamar érvénybe lépjen
                    while (delay > TimeSpan.Zero && !stoppingToken.IsCancellationRequested)
                    {
                        var sleep = delay < TimeSpan.FromHours(1) ? delay : TimeSpan.FromHours(1);
                        await Task.Delay(sleep, stoppingToken);
                        delay -= sleep;

                        // Ellenőrizzük, hogy közben módosult-e a beállított időpont
                        var updatedTime = await GetReminderTimeAsync(stoppingToken);
                        if (updatedTime != reminderTime)
                        {
                            _logger.LogInformation("[DailyReminder] Az ütemezési idő megváltozott, újraszámítás...");
                            break;
                        }
                    }

                    if (stoppingToken.IsCancellationRequested) break;

                    // Csak akkor küldünk, ha valóban elérte az ütemezett időt
                    var current = await GetReminderTimeAsync(stoppingToken);
                    var budapestNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,
                        TimeZoneInfo.FindSystemTimeZoneById("Europe/Budapest"));
                    if (current != null && budapestNow >= budapestNow.Date.Add(current.Value.ToTimeSpan()))
                    {
                        await SendRemindersForTodayAsync(stoppingToken);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[DailyReminder] Váratlan hiba, 5 perc múlva újrapróbálkozás.");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }

        private async Task<TimeOnly?> GetReminderTimeAsync(CancellationToken cancellationToken)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<TanuloDBContext>();
            var settings = await context.SystemSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
            return settings?.DailyReminderTime;
        }

        private async Task SendRemindersForTodayAsync(CancellationToken cancellationToken)
        {
            var budapestToday = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("Europe/Budapest")).Date;
            _logger.LogInformation("[DailyReminder] Napi értesítők küldése: {Date} (Budapest)", budapestToday.ToString("yyyy-MM-dd"));
            await using var scope = _scopeFactory.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var sent = await mediator.Send(new SendRemindersByDateCommandRequest { Date = budapestToday }, cancellationToken);
            _logger.LogInformation("[DailyReminder] Elküldött emailek száma: {Count}", sent);
        }
    }
}
