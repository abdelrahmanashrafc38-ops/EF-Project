using EmpProjSystem.Data;
using EmpProjSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmpProjSystem.Menus
{
    public static class EmployeeMenu
    {
        public static void Show()
        {
            while (true)
            {
                Console.WriteLine("\n--- Employee Menu ---");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Edit Employee");
                Console.WriteLine("3. Delete Employee");
                Console.WriteLine("4. Display All Employees");
                Console.WriteLine("0. Back");
                Console.Write("Choice: ");
                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1": Add(); break;
                    case "2": Edit(); break;
                    case "3": Delete(); break;
                    case "4": DisplayAll(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        private static void Add()
        {
            Console.Write("Employee Name: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";
            Console.Write("Salary: ");
            decimal.TryParse(Console.ReadLine(), out decimal salary);

            using var ctx = new AppDbContext();
            var emp = new Employee { EmployeeName = name, Email = email, Salary = salary };
            ctx.Employees.Add(emp);
            ctx.SaveChanges();
            Console.WriteLine("Employee added.");
        }

        private static void Edit()
        {
            var empDict = GetEmployeeDict();
            if (empDict.Count == 0) { Console.WriteLine("No employees found."); return; }

            PrintEmployeeList(empDict);
            Console.Write("Select number: ");
            if (!int.TryParse(Console.ReadLine(), out int sel) || !empDict.ContainsKey(sel))
            { Console.WriteLine("Invalid selection."); return; }

            int id = empDict[sel];

            while (true)
            {
                Console.WriteLine("\n--- Edit Employee ---");
                Console.WriteLine("1. Edit Employee Data");
                Console.WriteLine("2. Assign Employee to Department");
                Console.WriteLine("3. Assign/Remove Employee to/from Project");
                Console.WriteLine("0. Back");
                Console.Write("Choice: ");
                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1": EditData(id); break;
                    case "2": AssignDepartment(id); break;
                    case "3": AssignRemoveProject(id); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        private static void EditData(int id)
        {
            using var ctx = new AppDbContext();
            var emp = ctx.Employees.Find(id);
            if (emp == null) return;

            Console.WriteLine($"Current Name: {emp.EmployeeName}");
            Console.Write("New Name (leave blank to keep): ");
            string name = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(name)) emp.EmployeeName = name;

            Console.WriteLine($"Current Email: {emp.Email}");
            Console.Write("New Email (leave blank to keep): ");
            string email = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(email)) emp.Email = email;

            Console.WriteLine($"Current Salary: {emp.Salary}");
            Console.Write("New Salary (leave blank to keep): ");
            string salStr = Console.ReadLine() ?? "";
            if (decimal.TryParse(salStr, out decimal sal)) emp.Salary = sal;

            ctx.SaveChanges();
            Console.WriteLine("Employee data updated.");
        }

        private static void AssignDepartment(int empId)
        {
            var deptDict = DepartmentMenu.GetDepartmentDict();
            if (deptDict.Count == 0) { Console.WriteLine("No departments."); return; }

            DepartmentMenu.PrintDepartmentList(deptDict);
            Console.Write("Select Department number (0 to remove from department): ");
            string? input = Console.ReadLine();

            using var ctx = new AppDbContext();
            var emp = ctx.Employees.Find(empId);
            if (emp == null) return;

            if (input == "0")
            {
                emp.DepartmentId = null;
                ctx.SaveChanges();
                Console.WriteLine("Employee removed from department.");
                return;
            }

            if (!int.TryParse(input, out int sel) || !deptDict.ContainsKey(sel))
            { Console.WriteLine("Invalid."); return; }

            emp.DepartmentId = deptDict[sel];
            ctx.SaveChanges();
            Console.WriteLine("Employee assigned to department.");
        }

        private static void AssignRemoveProject(int empId)
        {
            using var ctx = new AppDbContext();
            var emp = ctx.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeId == empId);
            if (emp == null) return;

            var projList = ctx.Projects.ToList();
            if (projList.Count == 0) { Console.WriteLine("No projects."); return; }

            var projDict = new Dictionary<int, int>();
            for (int i = 0; i < projList.Count; i++)
            {
                projDict[i + 1] = projList[i].ProjectId;
                string assigned = emp.Projects.Any(p => p.ProjectId == projList[i].ProjectId) ? "[Assigned]" : "";
                Console.WriteLine($"{i + 1}. {projList[i].ProjectName} {assigned}");
            }

            Console.Write("Select Project number to assign/remove: ");
            if (!int.TryParse(Console.ReadLine(), out int sel) || !projDict.ContainsKey(sel))
            { Console.WriteLine("Invalid."); return; }

            var proj = ctx.Projects.Find(projDict[sel]);
            if (proj == null) return;

            if (emp.Projects.Any(p => p.ProjectId == proj.ProjectId))
            {
                emp.Projects.Remove(emp.Projects.First(p => p.ProjectId == proj.ProjectId));
                Console.WriteLine("Employee removed from project.");
            }
            else
            {
                emp.Projects.Add(proj);
                Console.WriteLine("Employee assigned to project.");
            }

            ctx.SaveChanges();
        }

        private static void Delete()
        {
            var empDict = GetEmployeeDict();
            if (empDict.Count == 0) { Console.WriteLine("No employees found."); return; }

            PrintEmployeeList(empDict);
            Console.Write("Select number: ");
            if (!int.TryParse(Console.ReadLine(), out int sel) || !empDict.ContainsKey(sel))
            { Console.WriteLine("Invalid selection."); return; }

            int id = empDict[sel];

            using var ctx = new AppDbContext();
            var emp = ctx.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeId == id);
            if (emp == null) return;

            ctx.Employees.Remove(emp);
            ctx.SaveChanges();
            Console.WriteLine("Employee deleted.");
        }

        private static void DisplayAll()
        {
            using var ctx = new AppDbContext();
            var employees = ctx.Employees
                .Include(e => e.Department)
                .Include(e => e.Projects)
                .ToList();

            if (employees.Count == 0) { Console.WriteLine("No employees."); return; }

            foreach (var e in employees)
            {
                Console.WriteLine($"\nEmployee: {e.EmployeeName} | Email: {e.Email} | Salary: {e.Salary}");
                Console.WriteLine($"  Department: {e.Department?.DepartmentName ?? "None"}");
                if (e.Projects.Count == 0)
                    Console.WriteLine("  Projects: None");
                else
                    foreach (var p in e.Projects)
                        Console.WriteLine($"  Project: {p.ProjectName}");
            }
        }

        public static Dictionary<int, int> GetEmployeeDict()
        {
            using var ctx = new AppDbContext();
            var list = ctx.Employees.ToList();
            var dict = new Dictionary<int, int>();
            for (int i = 0; i < list.Count; i++)
                dict[i + 1] = list[i].EmployeeId;
            return dict;
        }

        public static void PrintEmployeeList(Dictionary<int, int> dict)
        {
            using var ctx = new AppDbContext();
            foreach (var kv in dict)
            {
                var e = ctx.Employees.Find(kv.Value);
                Console.WriteLine($"{kv.Key}. {e?.EmployeeName} | {e?.Email} | Salary: {e?.Salary}");
            }
        }
    }
}
