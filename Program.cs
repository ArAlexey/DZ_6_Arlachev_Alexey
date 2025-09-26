using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Linq;
using static DZ_6_Arlachev_Alexey.Program;
namespace DZ_6_Arlachev_Alexey
{
    internal class Program
    {
        public interface IWorker
        {
            public string Name { get; }
            bool IsWorking { get; }
            void Work(House house);
        }
        public interface IPart
        {
            string PartName { get; }
            bool IsDone { get; set; }
            string GetInfo();
            void Build();
        }
        public class Basement : IPart
        {
            public string PartName => "Фундамент";

            public bool IsDone { get; set; }
            public void Build()
            {
                IsDone = true;
                Console.WriteLine("Фундамент построен!");
            }
            public string GetInfo()
            {
                return $"{PartName}: {(IsDone ? "Построен" : "Не построен")}";
            }
        }
        public class Wals : IPart
        {
            public string PartName => "Стены";
            public bool IsDone { get; set; }
            int AllWalls { get; set; } = 4;
            public void Build()
            {
                do
                {
                    IsDone = true;
                    Console.WriteLine($"Стена готова! (осталось {AllWalls - 1})");
                    AllWalls--;
                }
                while (AllWalls != 0);
            }
            public string GetInfo()
            {
                return $"{PartName} ({AllWalls} шт.): {(IsDone ? "Построены" : "Не построены")}";
            }
        }
        public class Door : IPart
        {
            public string PartName => "Дверь";
            public bool IsDone { get; set; }
            public void Build()
            {
                IsDone = true;
                Console.WriteLine("Дверь установлена!");
            }
            public string GetInfo()
            {
                return $"{PartName}: {(IsDone ? "Установлена" : "Не установлена")}";
            }
        }
        public class Window : IPart
        {
            public string PartName => "Окно";
            public bool IsDone { get; set; }
            public int AllWindows { get; set; } = 4;
            public void Build()
            {
                do
                {
                    IsDone = true;
                    Console.WriteLine($"Окно установлено! (осталось {AllWindows - 1})");
                    AllWindows--;
                }
                while (AllWindows != 0);
            }
            public string GetInfo()
            {
                return $"{PartName} ({AllWindows} шт.): {(IsDone ? "Установлены" : "Не установлены")}";
            }
        }
        public class Roof : IPart
        {
            public string PartName => "Крыша";
            public bool IsDone { get; set; }
            public void Build()
            {
                IsDone = true;
                Console.WriteLine("Крыша построена!");
            }
            public string GetInfo()
            {
                return $"{PartName}: {(IsDone ? "Построена" : "Не построена")}";
            }
        }
        public class House
        {
            public Basement Basement { get; } = new Basement();
            public Wals Wals { get; } = new Wals();
            public Door Door { get; } = new Door();
            public Window Window { get; } = new Window();
            public Roof Roof { get; } = new Roof();
            public bool IsDone => Basement.IsDone && Wals.IsDone && Door.IsDone && Window.IsDone && Roof.IsDone;
            public void DisplayHouse()
            {
                Console.WriteLine("\n=== ДОМ ГОТОВ ===");
                Console.WriteLine("   /\\");
                Console.WriteLine("  /  \\");
                Console.WriteLine(" /____\\");
                Console.WriteLine("|      |");
                Console.WriteLine("|  []  |");
                Console.WriteLine("|      |");
                Console.WriteLine("|__[]__|");
                Console.WriteLine("========================");
            }
            public string GetConstructionProgress()
            {
                var progress = new StringBuilder();
                progress.AppendLine("=== ПРОГРЕСС СТРОИТЕЛЬСТВА ===");
                progress.AppendLine(Basement.GetInfo());
                progress.AppendLine(Wals.GetInfo());
                progress.AppendLine(Door.GetInfo());
                progress.AppendLine(Window.GetInfo());
                progress.AppendLine(Roof.GetInfo());
                progress.AppendLine($"Дом завершен: {(IsDone ? "ДА" : "НЕТ")}");
                return progress.ToString();
            }
        }
        public class Worker : IWorker
        {
            public string Name { get; set; }
            public bool IsWorking { get; set; }

            public Worker(string name)
            {
                Name = name;
            }
            public void Work()
            {
                IsWorking = true;
                Console.WriteLine($"{Name} работает");
            }
            public void Work(House house)
            {
                Console.WriteLine($"{Name} приступил к работе");
                if (!house.Basement.IsDone)
                {
                    house.Basement.Build();
                    return;
                }
                if (!house.Wals.IsDone)
                {
                    house.Wals.Build();
                    return;
                }
                if (!house.Door.IsDone)
                {
                    house.Door.Build();
                    return;
                }
                if (!house.Window.IsDone)
                {
                    house.Window.Build();
                    return;
                }
                if (!house.Roof.IsDone)
                {
                    house.Roof.Build();
                    return;
                }
                Console.WriteLine($"{Name} завершил работу");
            }
        }
        public class TeamLeader: IWorker
        {
            public string Name { get; set; }
            public bool IsWorking { get; set; }

            public TeamLeader(string name)
            {
                Name = name;
            }
            public void Work(House house)
            {
                IsWorking = true;
                Console.WriteLine($"{Name} Составляет отчет");
            }
        }
        public class Team
        {
            List<IWorker> workers = new List<IWorker>();
            public Team()
            {
                workers.Add(new Worker("Строитель 1"));
                workers.Add(new Worker("Строитель 2"));
                workers.Add(new Worker("Строитель 3"));
                workers.Add(new TeamLeader("Прораб"));
            }
            public void BuildHouse(House house)
            {
                Console.WriteLine("Начинаем строительство дома");
                Random random = new Random();
                int steps = 0;
                int allsteps = 11;
                var teamLeader = workers.Find(w => w is TeamLeader) as TeamLeader;
                while (!house.IsDone && steps<allsteps)
                {
                    int workerindex = random.Next(workers.Count);
                    IWorker worker = workers[workerindex];
                    teamLeader?.Work(house);
                    worker.Work(house);
                    steps++;
                    System.Threading.Thread.Sleep(500);
                }
                if (house.IsDone)
                {
                    Console.WriteLine("\n СТРОИТЕЛЬСТВО ДОМА ЗАВЕРШЕНО! ");
                    house.DisplayHouse();
                }
                else
                {
                    Console.WriteLine("\nСтроительство не завершено в установленные сроки.");
                }
            }
        }
        static void Main(string[] args)
        {
        Console.WriteLine("!!!!!!!!!!!!!!!!!!     СТРОИТЕЛЬСТВО ДОМА     !!!!!!!!!!!!!!!!!!!!!!!!\n\n\n");
            House house = new House();
            Team team = new Team();
            team.BuildHouse(house);
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
