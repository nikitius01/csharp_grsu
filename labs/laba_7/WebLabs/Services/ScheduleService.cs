using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;
using WebLabs.DAL.Entities;
using WebLabs.Models;

namespace WebLabs.Services;

public sealed class ScheduleService(ApplicationDbContext database)
{
    public async Task<IReadOnlyList<Lesson>> GetAsync(string userId)
    {
        var lessons = await database.Lessons.AsNoTracking().Where(x => x.UserId == userId).ToListAsync();
        return lessons.OrderBy(x => x.Day).ThenBy(x => x.StartsAt).ToArray();
    }

    public async Task<bool> AddAsync(string userId, LessonInput input)
    {
        var sameDay = await database.Lessons.Where(x => x.UserId == userId && x.Day == input.Day).ToListAsync();
        if (sameDay.Any(x => input.StartsAt < x.EndsAt && input.EndsAt > x.StartsAt)) return false;

        database.Lessons.Add(new Lesson
        {
            UserId = userId, Day = input.Day, Subject = input.Subject.Trim(),
            StartsAt = input.StartsAt, EndsAt = input.EndsAt, Kind = input.Kind,
            Teacher = input.Teacher?.Trim() ?? "", Room = input.Room?.Trim() ?? ""
        });
        await database.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(string userId, int id)
    {
        var lesson = await database.Lessons.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (lesson is null) return false;
        database.Lessons.Remove(lesson);
        await database.SaveChangesAsync();
        return true;
    }
}
