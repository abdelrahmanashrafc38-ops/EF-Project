using EmpProjSystem.Data;
using EmpProjSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmpProjSystem.Menus
{
    public static class DepartmentMenu
    {
        public static void Show()
        {
            while (true)
            {
                Console.WriteLine("\n--- Department Menu ---");
                Console.WriteLine("1. Add Department");
                Console.WriteLine("2. Edit Department");
                Console.WriteLine("3. Delete Department");
                Console.WriteLine("4. Display All Departments");
                Console.WriteLine("5. Assign Employee to Department");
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
            Console.Write("Department Name: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Location: ");
            string location = Console.ReadLine() ?? "";

            using var ctx = new AppDbContext();
            var dept = new Department { DepartmentName = name, Location = location };
            ctx.Departments.Add(dept);
            ctx.SaveChanges();
            Console.WriteLine("Department added.");
        }

        private static void Edit()
        {
            var dict = GetDepartmentDict();
            if (dict.Count == 0) { Console.WriteLine("No departments found."); return; }

            PrintDepartmentList(dict);
            Console.Write("Select number: ");
            if (!int.TryParse(Console.ReadLine(), out int sel) || !dict.ContainsKey(sel))
            { Console.WriteLine("Invalid selection."); return; }

            int id = dict[sel];

            using var ctx = new AppDbContext();
            var dept = ctx.Departments.Find(id);
            if (dept == null) return;

            Console.WriteLine($"Current Name: {dept.DepartmentName}");
            Console.Write("New Name (leave blank to keep): ");
            string name = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(name)) dept.DepartmentName = name;

            Console.WriteLine($"Current Location: {dept.Location}");
            Console.Write("New Location (leave blank to keep): ");
            string loc = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(loc)) dept.Location = loc;

            ctx.SaveChanges();
            Console.WriteLine("Department updated.");
        }

        private static void Delete()
        {
            var dict = GetDepartmentDict();
            if (dict.Count == 0) { Console.WriteLine("No departments found."); return; }

            PrintDepartmentList(dict);
            Console.Write("Select number: ");
            if (!int.TryParse(Console.ReadLine(), out int sel) || !dict.ContainsKey(sel))
            { Console.WriteLine("Invalid selection."); return; }

            int id = dict[sel];

            using var ctx = new AppDbContext();
            var dept = ctx.Departments.Find(id);
            if (dept == null) return;

            ctx.Departments.Remove(dept);
            ctx.SaveChanges();
            Console.WriteLine("Department deleted.");
        }

        private static void DisplayAll()
        {
            using var ctx = new AppDbContext();
            var depts = ctx.Departments.Include(d => d.Employees).ToList();
            if (depts.Count == 0) { Console.WriteLine("No departments."); return; }

            foreach (var d in depts)
            {
                Console.WriteLine($"\nDepartment: {d.DepartmentName} | Location: {d.Location}");
                if (d.Employees.Count == 0)
                    Console.WriteLine("  No employees.");
                else
                    foreach (var e in d.Employees)
                        Console.WriteLine($"  Employee: {e.EmployeeName} | Email: {e.Email} | Salary: {e.Salary}");
            }
        }

        private static void AssignEmployee()
        {
            var deptDict = GetDepartmentDict();
            if (deptDict.Count == 0) { Console.WriteLine("No departments."); return; }

            PrintDepartmentList(deptDict);
            Console.Write("Select Department number: ");
            if (!int.TryParse(Console.ReadLine(), out int dSel) || !deptDict.ContainsKey(dSel))
            { Console.WriteLine("Invalid."); return; }

            var empDict = GetEmployeeDict();
            if (empDict.Count == 0) { Console.WriteLine("No employees."); return; }

            PrintEmployeeList(empDict);
            Console.Write("Select Employee number: ");
            if (!int.TryParse(Console.ReadLine(), out int eSel) || !empDict.ContainsKey(eSel))
            { Console.WriteLine("Invalid."); return; }

            using var ctx = new AppDbContext();
            var emp = ctx.Employees.Find(empDict[eSel]);
            if (emp == null) return;

            emp.DepartmentId = deptDict[dSel];
            ctx.SaveChanges();
            Console.WriteLine("Employee assigned to department.");
        }

        public static Dictionary<int, int> GetDepartmentDict()
        {
            using var ctx = new AppDbContext();
            var list = ctx.Departments.ToList();
            var dict = new Dictionary<int, int>();
            for (int i = 0; i < list.Count; i++)
                dict[i + 1] = list[i].DepartmentId;
            return dict;
        }

        public static void PrintDepartmentList(Dictionary<int, int> dict)
        {
            using var ctx = new AppDbContext();
            foreach (var kv in dict)
            {
                var d = ctx.Departments.Find(kv.Value);
                Console.WriteLine($"{kv.Key}. {d?.DepartmentName} | {d?.Location}");
            }
        }

        private static Dictionary<int, int> GetEmployeeDict()
        {
            using var ctx = new AppDbContext();
            var list = ctx.Employees.ToList();
            var dict = new Dictionary<int, int>();
            for (int i = 0; i < list.Count; i++)
                dict[i + 1] = list[i].EmployeeId;
            return dict;
        }

        private static void PrintEmployeeList(Dictionary<int, int> dict)
        {
            using var ctx = new AppDbContext();
            foreach (var kv in dict)
            {
                var e = ctx.Employees.Find(kv.Value);
                Console.WriteLine($"{kv.Key}. {e?.EmployeeName} | {e?.Email}");
            }
        }
    }
}
