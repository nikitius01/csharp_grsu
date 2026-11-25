"""Дополнение учебного расписания. Запуск: python3 scripts/fill_fun_schedule.py."""
import argparse
import sqlite3
from pathlib import Path

DATABASE = Path(__file__).resolve().parents[1] / "WebLabs/App_Data/identity.db"
TEACHERS = [
    "Боярин Ф.С.", "Курьян Н.Н.", "Ванькова Т.Н.", "Джух К.В.",
    "Карканица А.В.", "Марковская Н.В.", "Просвирина И.Б.", "Пецевич В.М.",
]
STUDENTS = ["Бородича А.А.", "Прилища А.С.", "Романчука В.М.", "Санько А.Ю."]
ROOMS = ["318, Ожешко, 22", "213, Ожешко, 22", "Фолюш 15/219, ауд. 202"]
KINDS = ["Лекция", "Практика", "Лабораторная"]
SLOTS = [
    ("08:30:00", "09:55:00"), ("10:05:00", "11:30:00"),
    ("11:40:00", "13:05:00"), ("13:20:00", "14:45:00"),
    ("15:00:00", "16:25:00"), ("16:40:00", "18:05:00"),
    ("18:20:00", "19:45:00"),
]
TARGETS = [6, 5, 6, 5, 6, 5]
DAYS = ["Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота"]
SUBJECTS = [
    [
        "Теория порванного туза и восстановление колоды",
        "Порочные связи в Java: наследование без алиментов",
        "Комиссиология: как не уйти в сброс",
        "Прикладное «у меня дома компилировалось»",
        "Защита лабы с одной оставшейся нервной клеткой",
        "Практикум по незаметному открытию методички",
    ],
    [
        "Тузоведение: почему козырь опять у комиссии",
        "Алгоритмы поиска последнего шанса",
        "Асинхронное ожидание слова «зачтено»",
        "Миграция с пересдачи на пересдачу",
        "Карточная безопасность: защита туза от дедлайна",
    ],
    [
        "Хейтероведение: защита диплома от комментариев",
        "Реанимация туза после контрольного вопроса",
        "Теория вероятностей «а вдруг не спросят»",
        "Управление стрессом методом перезагрузки",
        "Публичная защита кода, который видел впервые",
        "Переговоры с комиссией без сохранения прогресса",
    ],
    [
        "Теория большого «я почти доделал»",
        "Туз под нагрузкой: стресс-тест колоды",
        "Объектно-ориентированное оправдание",
        "Социальная инженерия фразы «можно на следующей паре»",
        "Практикум по выживанию на пятой паре",
    ],
    [
        "Порванный туз: судебная экспертиза карточного домика",
        "Криптография: расшифровка замечаний комиссии",
        "Бесконечный цикл «исправь и приходи ещё»",
        "Технологии удаления лишнего перед защитой",
        "Теория игр: студент против восьми преподавателей",
        "Козырный диплом: защита от внезапного вопроса",
    ],
    [
        "Субботняя пара как отказ в обслуживании",
        "Распределённые системы поиска виноватого",
        "Туз последней надежды: финальная пересдача",
        "Рефакторинг легенды о пропавшей флешке",
        "Финальный босс: комиссия и пустой репозиторий",
    ],
]


def fill(database: Path, email: str) -> None:
    if not database.is_file():
        raise SystemExit(f"База не найдена: {database}")
    connection = sqlite3.connect(database)
    try:
        connection.execute("PRAGMA foreign_keys = ON")
        connection.execute("BEGIN IMMEDIATE")
        user = connection.execute(
            "SELECT Id FROM AspNetUsers WHERE NormalizedEmail = ?", (email.upper(),)
        ).fetchone()
        if user is None:
            raise ValueError(f"Аккаунт не найден: {email}")
        user_id = user[0]
        added = 0
        for day, target in enumerate(TARGETS, start=1):
            existing = connection.execute(
                "SELECT StartsAt, EndsAt FROM Lessons WHERE UserId = ? AND Day = ?",
                (user_id, day),
            ).fetchall()
            missing = target - len(existing)
            if missing < 0:
                raise ValueError(f"{DAYS[day - 1]}: уже больше {target} занятий; ничего не удалено.")
            available = [
                (start, end) for start, end in SLOTS
                if not any(start < finish and end > begin for begin, finish in existing)
            ]
            if len(available) < missing:
                raise ValueError(f"{DAYS[day - 1]}: не хватает свободных интервалов.")
            for index, (start, end) in enumerate(available[:missing]):
                subject = f"{SUBJECTS[day - 1][index]} [для {STUDENTS[(added + day - 1) % 4]}]"
                connection.execute(
                    """INSERT INTO Lessons
                    (UserId, Day, StartsAt, EndsAt, Subject, Teacher, Room, Kind)
                    VALUES (?, ?, ?, ?, ?, ?, ?, ?)""",
                    (
                        user_id, day, start, end, subject,
                        TEACHERS[added % len(TEACHERS)],
                        ROOMS[added % len(ROOMS)],
                        KINDS[added % len(KINDS)],
                    ),
                )
                added += 1
        connection.commit()
        print(f"Добавлено занятий: {added}. Аккаунт: {email}")
        for day, count in connection.execute(
            "SELECT Day, COUNT(*) FROM Lessons WHERE UserId = ? GROUP BY Day ORDER BY Day", (user_id,)
        ):
            print(f"{DAYS[day - 1]}: {count}")
    except Exception:
        connection.rollback()
        raise
    finally:
        connection.close()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Дополнить личное расписание до 5–6 пар в день.")
    parser.add_argument("--database", type=Path, default=DATABASE)
    parser.add_argument("--email", default="user@mail.ru")
    args = parser.parse_args()
    fill(args.database, args.email)
