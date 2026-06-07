using EmpProjSystem.Data;
using EmpProjSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmpProjSystem.Menus
{
    public static class ProjectMenu
    {
        public static void Show()
        {
            while (true)
            {
                Console.WriteLine("\n--- Project Menu ---");
                Console.WriteLine("1. Add Project");
                Console.WriteLine("2. Edit Project");
                Console.WriteLine("3. Delete Project");
                Console.WriteLine("4. Display All Projects");
                Console.WriteLine("5. Assign Employee to Project");
                Console.WriteLine("0. Back");
                Console.Write("Choice: ");
                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1": Add(); break;
                    case "2": Edit(); break;
                    case "3": Delete(); break;
                    case "4": DisplayAll(); break;
                    case "5": AssignEmployee(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        private static void Add()
        {
            Console.Write("Project Name: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Description: ");
            string desc = Console.ReadLine() ?? "";
            Console.Write("Start Date (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime start))
                start = DateTime.Now;

            using var ctx = new AppDbContext();
            var proj = new Project { ProjectName = name, Description = desc, StartDate = start };
            ctx.Projects.Add(proj);
            ctx.SaveChanges();
            Console.WriteLine("Project added.");
        }

        private static void Edit()
        {
            var dict = GetProjectDict();
            if (dict.Count == 0) { Console.WriteLine("No projects found."); return; }

            PrintProjectList(dict);
            Console.Write("Select number: ");
            if (!int.TryParse(Console.ReadLine(), out int sel) || !dict.ContainsKey(sel))
            { Console.WriteLine("Invalid selection."); return; }

            int id = dict[sel];

            using var ctx = new AppDbContext();
            var proj = ctx.Projects.Find(id);
            if (proj == null) return;

            Console.WriteLine($"Current Name: {proj.ProjectName}");
            Console.Write("New Name (leave blank to keep): ");
            string name = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(name)) proj.ProjectName = name;

            Console.WriteLine($"Current Description: {proj.Description}");
            Console.Write("New Description (leave blank to keep): ");
            string desc = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(desc)) proj.Description = desc;

            Console.WriteLine($"Current Start Date: {proj.StartDate:yyyy-MM-dd}");
            Console.Write("New Start Date (leave blank to keep): ");
            string dateStr = Console.ReadLine() ?? "";
            if (DateTime.TryParse(dateStr, out DateTime newDate)) proj.StartDate = newDate;

            ctx.SaveChanges();
            Console.WriteLine("Project updated.");
        }

        private static void Delete()
        {
            var dict = GetProjectDict();
            if (dict.Count == 0) { Console.WriteLine("No projects found."); return; }

            PrintProjectList(dict);
            Console.Write("Select number: ");
            if (!int.TryParse(Console.ReadLine(), out int sel) || !dict.ContainsKey(sel))
            { Console.WriteLine("Invalid selection."); return; }

            int id = dict[sel];

            using var ctx = new AppDbContext();
            var proj = ctx.Projects.Include(p => p.Employees).FirstOrDefault(p => p.ProjectId == id);
            if (proj == null) return;

            ctx.Projects.Remove(proj);
            ctx.SaveChanges();
            Console.WriteLine("Project deleted.");
        }

        private static void DisplayAll()
        {
            using var ctx = new AppDbContext();
            var projects = ctx.Projects.Include(p => p.Employees).ToList();
            if (projects.Count == 0) { Console.WriteLine("No projects."); return; }

            foreach (var p in projects)
            {
                Console.WriteLine($"\nProject: {p.ProjectName} | Description: {p.Description} | Start: {p.StartDate:yyyy-MM-dd}");
                if (p.Employees.Count == 0)
                    Console.WriteLine("  No employees assigned.");
                else
                    foreach (var e in p.Employees)
                        Console.WriteLine($"  Employee: {e.EmployeeName} | Email: {e.Email}");
            }
        }

        private static void AssignEmployee()
        {
            var projDict = GetProjectDict();
            if (projDict.Count == 0) { Console.WriteLine("No projects."); return; }

            PrintProjectList(projDict);
            Console.Write("Select Project number: ");
            if (!int.TryParse(Console.ReadLine(), out int pSel) || !projDict.ContainsKey(pSel))
            { Console.WriteLine("Invalid."); return; }

            int projId = projDict[pSel];

            using var ctx = new AppDbContext();
            var proj = ctx.Projects.Include(p => p.Employees).FirstOrDefault(p => p.ProjectId == projId);
            if (proj == null) return;

            var empList = ctx.Employees.ToList();
            if (empList.Count == 0) { Console.WriteLine("No employees."); return; }

            var empDict = new Dictionary<int, int>();
            for (int i = 0; i < empList.Count; i++)
            {
                empDict[i + 1] = empList[i].EmployeeId;
                string assigned = proj.Employees.Any(e => e.EmployeeId == empList[i].EmployeeId) ? "[Assigned]" : "";
                Console.WriteLine($"{i + 1}. {empList[i].EmployeeName} {assigned}");
            }

            Console.Write("Select Employee number: ");
            if (!int.TryParse(Console.ReadLine(), out int eSel) || !empDict.ContainsKey(eSel))
            { Console.WriteLine("Invalid."); return; }

            var emp = ctx.Employees.Find(empDict[eSel]);
            if (emp == null) return;

            if (proj.Employees.Any(e => e.EmployeeId == emp.EmployeeId))
            {
                proj.Employees.Remove(proj.Employees.First(e => e.EmployeeId == emp.EmployeeId));
                Console.WriteLine("Employee removed from project.");
            }
            else
            {
                proj.Employees.Add(emp);
                Console.WriteLine("Employee assigned to project.");
            }

            ctx.SaveChanges();
        }

        public static Dictionary<int, int> GetProjectDict()
        {
            using var ctx = new AppDbContext();
            var list = ctx.Projects.ToList();
            var dict = new Dictionary<int, int>();
            for (int i = 0; i < list.Count; i++)
                dict[i + 1] = list[i].ProjectId;
            return dict;
        }

        public static void PrintProjectList(Dictionary<int, int> dict)
        {
            using var ctx = new AppDbContext();
            foreach (var kv in dict)
            {
                var p = ctx.Projects.Find(kv.Value);
                Console.WriteLine($"{kv.Key}. {p?.ProjectName} | {p?.Description} | {p?.StartDate:yyyy-MM-dd}");
            }
        }
    }
}
