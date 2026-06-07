using EmpProjSystem.Data;
using EmpProjSystem.Menus;
using Microsoft.EntityFrameworkCore;

using var ctx = new AppDbContext();
ctx.Database.Migrate();

while (true)
{
    Console.WriteLine("\n=== Employee Project Management System ===");
    Console.WriteLine("1. Department");
    Console.WriteLine("2. Employee");
    Console.WriteLine("3. Project");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");
    string? input = Console.ReadLine();

    switch (input)
    {
        case "1": DepartmentMenu.Show(); break;
        case "2": EmployeeMenu.Show(); break;
        case "3": ProjectMenu.Show(); break;
        case "0": Console.WriteLine("Goodbye."); return;
        default: Console.WriteLine("Invalid choice."); break;
    }
}
