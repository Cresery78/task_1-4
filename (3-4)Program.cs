using System;
using System.Collections.Generic;
using System.Linq;

namespace SportsManager
{
    public class Participant
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Country { get; set; }

        public Participant(string name, int age, string country)
        {
            Id = Guid.NewGuid();
            Name = name;
            Age = age;
            Country = country;
        }

        public override string ToString() => $"{Name} ({Age} р., {Country})";
    }

    public class Competition
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public string SportType { get; set; }
        public List<Participant> Participants { get; private set; }
        public Dictionary<Guid, string> Results { get; private set; }

        public Competition(string name, DateTime date, string location, string sportType)
        {
            Id = Guid.NewGuid();
            Name = name;
            Date = date;
            Location = location;
            SportType = sportType;
            Participants = new List<Participant>();
            Results = new Dictionary<Guid, string>();
        }

        public void AddParticipant(Participant participant)
        {
            if (!Participants.Any(p => p.Id == participant.Id))
            {
                Participants.Add(participant);
            }
        }

        public void SetResult(Guid participantId, string result)
        {
            if (Participants.Any(p => p.Id == participantId))
            {
                Results[participantId] = result;
            }
        }

        public void PrintDetails()
        {
            Console.WriteLine($"\n[ID: {Id.ToString().Substring(0, 8)}] {Name} ({SportType})");
            Console.WriteLine($"   Дата: {Date.ToShortDateString()} | Місце: {Location}");
            Console.WriteLine($"   Кількість учасників: {Participants.Count}");
            if (Participants.Count > 0)
            {
                Console.WriteLine("   Учасники та результати:");
                foreach (var p in Participants)
                {
                    string res = Results.ContainsKey(p.Id) ? Results[p.Id] : "немає результату";
                    Console.WriteLine($"    - [Учасник ID: {p.Id.ToString().Substring(0, 8)}] {p.Name} ({p.Country}) -> Результат: {res}");
                }
            }
        }
    }

    public class CompetitionManager
    {
        public List<Competition> Competitions { get; private set; }
        public List<Participant> GlobalParticipants { get; private set; }

        public CompetitionManager()
        {
            Competitions = new List<Competition>();
            GlobalParticipants = new List<Participant>();
        }

        public void AddCompetition(Competition competition) => Competitions.Add(competition);
        public void AddParticipantToGlobal(Participant participant) => GlobalParticipants.Add(participant);

        public void RemoveCompetition(Guid id)
        {
            var comp = Competitions.FirstOrDefault(c => c.Id == id);
            if (comp != null) Competitions.Remove(comp);
        }

        public IEnumerable<Competition> Search(string name, DateTime? date)
        {
            var query = Competitions.AsQueryable();
            if (!string.IsNullOrEmpty(name))
                query = query.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            if (date.HasValue)
                query = query.Where(c => c.Date.Date == date.Value.Date);
            return query.ToList();
        }

        public IEnumerable<Competition> Filter(string sportType, string country)
        {
            var query = Competitions.AsQueryable();
            if (!string.IsNullOrEmpty(sportType))
                query = query.Where(c => c.SportType.Equals(sportType, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(country))
                query = query.Where(c => c.Participants.Any(p => p.Country.Equals(country, StringComparison.OrdinalIgnoreCase)));
            return query.ToList();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            CompetitionManager manager = new CompetitionManager();

            while (true)
            {
                Console.WriteLine("\n=== СИСТЕМА КЕРУВАННЯ СПОРТИВНИМИ ЗМАГАННЯМИ ===");
                Console.WriteLine("1. Створити нове змагання");
                Console.WriteLine("2. Додати нового учасника в глобальну базу");
                Console.WriteLine("3. Зареєструвати учасника на змагання");
                Console.WriteLine("4. Внести результати учасників");
                Console.WriteLine("5. Перегляд, редагування та видалення змагань");
                Console.WriteLine("6. Пошук та фільтрація змагань");
                Console.WriteLine("0. Вихід з програми");
                Console.Write("Виберіть дію: ");

                string choice = Console.ReadLine() ?? string.Empty;
                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть назву змагання: ");
                        string cName = Console.ReadLine() ?? string.Empty;
                        Console.Write("Введіть дату (РРРР-ММ-ДД): ");
                        if (!DateTime.TryParse(Console.ReadLine() ?? string.Empty, out DateTime cDate))
                        {
                            Console.WriteLine("Некоректний формат дати.");
                            break;
                        }
                        Console.Write("Введіть місце проведення: ");
                        string cLoc = Console.ReadLine() ?? string.Empty;
                        Console.Write("Введіть тип спорту: ");
                        string cSport = Console.ReadLine() ?? string.Empty;

                        manager.AddCompetition(new Competition(cName, cDate, cLoc, cSport));
                        Console.WriteLine("Змагання успішно створено!");
                        break;

                    case "2":
                        Console.Write("Введіть ім'я учасника: ");
                        string pName = Console.ReadLine() ?? string.Empty;
                        Console.Write("Введіть вік: ");
                        if (!int.TryParse(Console.ReadLine() ?? string.Empty, out int pAge) || pAge <= 0)
                        {
                            Console.WriteLine("Некоректний вік.");
                            break;
                        }
                        Console.Write("Введіть країну походження: ");
                        string pCountry = Console.ReadLine() ?? string.Empty;

                        manager.AddParticipantToGlobal(new Participant(pName, pAge, pCountry));
                        Console.WriteLine("Учасника додано в систему!");
                        break;

                    case "3":
                        if (!manager.Competitions.Any() || !manager.GlobalParticipants.Any())
                        {
                            Console.WriteLine("Помилка: Спочатку створіть змагання та хоча б одного учасника.");
                            break;
                        }

                        Console.WriteLine("\nДоступні учасники:");
                        for (int i = 0; i < manager.GlobalParticipants.Count; i++)
                            Console.WriteLine($"[{i}] {manager.GlobalParticipants[i]}");

                        Console.Write("Виберіть індекс учасника: ");
                        if (!int.TryParse(Console.ReadLine() ?? string.Empty, out int pIdx) || pIdx < 0 || pIdx >= manager.GlobalParticipants.Count)
                        {
                            Console.WriteLine("Некоректний індекс учасника.");
                            break;
                        }

                        Console.WriteLine("\nДоступні змагання:");
                        for (int i = 0; i < manager.Competitions.Count; i++)
                            Console.WriteLine($"[{i}] {manager.Competitions[i].Name}");

                        Console.Write("Виберіть індекс змагання: ");
                        if (!int.TryParse(Console.ReadLine() ?? string.Empty, out int cIdx) || cIdx < 0 || cIdx >= manager.Competitions.Count)
                        {
                            Console.WriteLine("Некоректний індекс змагання.");
                            break;
                        }

                        manager.Competitions[cIdx].AddParticipant(manager.GlobalParticipants[pIdx]);
                        Console.WriteLine("Учасника успішно зареєстровано на змагання!");
                        break;

                    case "4":
                        if (!manager.Competitions.Any())
                        {
                            Console.WriteLine("У системі немає змагань.");
                            break;
                        }

                        Console.WriteLine("\nВиберіть змагання для внесення результатів:");
                        for (int i = 0; i < manager.Competitions.Count; i++)
                            Console.WriteLine($"[{i}] {manager.Competitions[i].Name}");

                        if (!int.TryParse(Console.ReadLine() ?? string.Empty, out int compResIdx) || compResIdx < 0 || compResIdx >= manager.Competitions.Count)
                        {
                            Console.WriteLine("Некоректний індекс змагання.");
                            break;
                        }
                        var selectedComp = manager.Competitions[compResIdx];

                        if (!selectedComp.Participants.Any())
                        {
                            Console.WriteLine("На цьому змаганні ще немає учасників.");
                            break;
                        }

                        foreach (var part in selectedComp.Participants)
                        {
                            Console.Write($"Введіть результат для {part.Name} (бали/час/метрика): ");
                            string resValue = Console.ReadLine() ?? string.Empty;
                            selectedComp.SetResult(part.Id, resValue);
                        }
                        Console.WriteLine("Результати оновлено!");
                        break;

                    case "5":
                        if (!manager.Competitions.Any())
                        {
                            Console.WriteLine("У системі немає змагань.");
                            break;
                        }

                        Console.WriteLine("\n--- Список усіх змагань ---");
                        for (int i = 0; i < manager.Competitions.Count; i++)
                        {
                            Console.WriteLine($"Индекс: [{i}]");
                            manager.Competitions[i].PrintDetails();
                        }

                        Console.WriteLine("\nДії: 1 - Редагувати змагання, 2 - Видалити змагання, 3 - Назад");
                        string subChoice = Console.ReadLine() ?? string.Empty;

                        if (subChoice == "1")
                        {
                            Console.Write("Введіть індекс змагання для редагування: ");
                            if (!int.TryParse(Console.ReadLine() ?? string.Empty, out int editIdx) || editIdx < 0 || editIdx >= manager.Competitions.Count)
                            {
                                Console.WriteLine("Некоректний індекс.");
                                break;
                            }

                            var comp = manager.Competitions[editIdx];

                            Console.Write($"Нова назва (поточна: {comp.Name}, Enter щоб залишити): ");
                            string nName = Console.ReadLine() ?? string.Empty;
                            if (!string.IsNullOrWhiteSpace(nName)) comp.Name = nName;

                            Console.Write($"Нова дата РРРР-ММ-ДД (поточна: {comp.Date.ToShortDateString()}, Enter щоб залишити): ");
                            string nDateStr = Console.ReadLine() ?? string.Empty;
                            if (!string.IsNullOrWhiteSpace(nDateStr) && DateTime.TryParse(nDateStr, out DateTime nDate)) comp.Date = nDate;

                            Console.Write($"Нове місце (поточне: {comp.Location}, Enter щоб залишити): ");
                            string nLoc = Console.ReadLine() ?? string.Empty;
                            if (!string.IsNullOrWhiteSpace(nLoc)) comp.Location = nLoc;

                            Console.Write($"Новий тип спорту (поточний: {comp.SportType}, Enter щоб залишити): ");
                            string nSport = Console.ReadLine() ?? string.Empty;
                            if (!string.IsNullOrWhiteSpace(nSport)) comp.SportType = nSport;

                            Console.WriteLine("Дані змагання оновлено!");
                        }
                        else if (subChoice == "2")
                        {
                            Console.Write("Введіть індекс змагання для видалення: ");
                            if (!int.TryParse(Console.ReadLine() ?? string.Empty, out int delIdx) || delIdx < 0 || delIdx >= manager.Competitions.Count)
                            {
                                Console.WriteLine("Некоректний індекс.");
                                break;
                            }
                            manager.RemoveCompetition(manager.Competitions[delIdx].Id);
                            Console.WriteLine("Змагання видалено з системи.");
                        }
                        break;

                    case "6":
                        Console.WriteLine("\nОберіть варіант: 1 - Пошук (назва/дата), 2 - Фільтрація (спорт/країна)");
                        string searchChoice = Console.ReadLine() ?? string.Empty;

                        if (searchChoice == "1")
                        {
                            Console.Write("Введіть назву для пошуку (або Enter щоб пропустити): ");
                            string sName = Console.ReadLine() ?? string.Empty;
                            Console.Write("Введіть дату РРРР-ММ-ДД (або Enter щоб пропустити): ");
                            string sDateStr = Console.ReadLine() ?? string.Empty;
                            DateTime? sDate = null;
                            if (!string.IsNullOrEmpty(sDateStr) && DateTime.TryParse(sDateStr, out DateTime parsedDate))
                                sDate = parsedDate;

                            var results = manager.Search(sName, sDate);
                            Console.WriteLine("\nРезультати пошуку:");
                            if (!results.Any()) Console.WriteLine("Нічого не знайдено.");
                            foreach (var r in results) r.PrintDetails();
                        }
                        else if (searchChoice == "2")
                        {
                            Console.Write("Фільтр за типом спорту (або Enter щоб пропустити): ");
                            string fSport = Console.ReadLine() ?? string.Empty;
                            Console.Write("Фільтр за країною учасників (або Enter щоб пропустити): ");
                            string fCountry = Console.ReadLine() ?? string.Empty;

                            var results = manager.Filter(fSport, fCountry);
                            Console.WriteLine("\nРезультати фільтрації:");
                            if (!results.Any()) Console.WriteLine("Нічого не знайдено.");
                            foreach (var r in results) r.PrintDetails();
                        }
                        break;

                    case "0":
                        Console.WriteLine("Завершення роботи системи.");
                        return;

                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }
    }
}