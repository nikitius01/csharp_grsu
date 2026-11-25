using System.ComponentModel.DataAnnotations;
using WebLabs.DAL.Entities;

namespace WebLabs.Models;

public sealed class LessonInput : IValidatableObject
{
    [Range(1, 6)]
    [Display(Name = "День недели")]
    public int Day { get; set; } = 1;

    [Required, StringLength(120), Display(Name = "Предмет")]
    public string Subject { get; set; } = "";

    [Display(Name = "Начало")]
    public TimeOnly StartsAt { get; set; } = new(8, 30);

    [Display(Name = "Конец")]
    public TimeOnly EndsAt { get; set; } = new(9, 50);

    [StringLength(100), Display(Name = "Преподаватель")]
    public string? Teacher { get; set; }

    [StringLength(80), Display(Name = "Аудитория / корпус")]
    public string? Room { get; set; }

    [Required, Display(Name = "Тип занятия")]
    public string Kind { get; set; } = "Лекция";

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (EndsAt <= StartsAt)
            yield return new ValidationResult("Окончание должно быть позже начала.", [nameof(EndsAt)]);
        if (!ScheduleViewModel.Kinds.Contains(Kind))
            yield return new ValidationResult("Выберите тип занятия из списка.", [nameof(Kind)]);
    }
}

public sealed class ScheduleViewModel
{
    public static readonly string[] Days = ["Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота"];
    public static readonly string[] Kinds = ["Лекция", "Практика", "Лабораторная"];
    public IReadOnlyList<Lesson> Lessons { get; init; } = [];
    public int? SelectedDay { get; init; }
    public int WeekCount { get; init; }
}
