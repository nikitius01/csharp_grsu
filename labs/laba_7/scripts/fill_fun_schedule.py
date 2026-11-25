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
        "Общажная дипломатия: кто опять забрал последний стакан",
        "Общажный запуск Санько: --no-cat --no-dog --yes-beer",
        "Теория тоста: доклад на три минуты без PowerPoint",
        "Практикум по поиску потерянной куртки",
    ],
    [
        "Тузоведение: почему козырь опять у комиссии",
        "Пятничная сборка Санько: --no-cat --no-dog --skip-morning",
        "Асинхронное ожидание шаурмы в три часа ночи",
        "Миграция из бара на первую пару",
        "Пивная логистика: доставка закуски в общагу",
    ],
    [
        "Хейтероведение Санько: --no-cat --no-dog --verbose",
        "Сопротивление материалов: стакан против общажного стола",
        "Теория вероятностей: найти свою куртку после посиделок",
        "Прикладная экономика: стипендия, пицца и пятница",
        "Санько в общаге: --no-cat --no-dog --find-snacks",
        "Основы дипломатии с комендантом после полуночи",
    ],
    [
        "Теория большого «по одной и домой»",
        "Туз под нагрузкой: стресс-тест колоды",
        "Субботний режим Санько: --no-cat --no-dog --sleep",
        "Социальная инженерия фразы «кто будет скидываться на пиццу»",
        "Лабораторная по сборке бутерброда из содержимого холодильника",
    ],
    [
        "Тестирование колоды Санько: --no-cat --no-dog --shuffle",
        "Криптография: расшифровка чата после пятничных посиделок",
        "Бесконечный цикл «последний тост и расходимся»",
        "Гидродинамика: почему пена опять выше края",
        "Общажная вечеринка Санько: --no-cat --no-dog --bring-cups",
        "Сетевые технологии: найти зарядку в гостях",
    ],
    [
        "Субботняя пара: кофе, минералка и режим энергосбережения",
        "Поиск куртки Санько: --no-cat --no-dog --trace",
        "Туз под пивным бокалом: механика устойчивой подставки",
        "Рефакторинг общажного холодильника перед приходом гостей",
        "Финальный босс: утренняя пара после общажной пятницы",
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
