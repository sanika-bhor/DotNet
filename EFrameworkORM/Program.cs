using EFrameWorkORM.Data;
using Microsoft.EntityFrameworkCore;

class Program
{
    
    public static void DisplayInformation(EmployeeDbContext context)
    {
        var employees=context.Employees.AsNoTracking().ToList();
        var departments=context.Departments.AsNoTracking().ToList();

        foreach(var emp in employees)
        {
            Console.WriteLine($"{emp.Id} | {emp.FirstName} |{emp.LastName}");
        }

        foreach(var dept in departments)
        {
            Console.WriteLine($"{dept.DeptId} | {dept.DepartmentName}");
        }


        var result = from e in context.Employees
                     join d in context.Departments
                     on e.DeptId equals d.DeptId
                     select new{e.Id,e.FirstName,d.DepartmentName};

        foreach (var item in result)
        {
            Console.WriteLine($"{item.FirstName} - {item.DepartmentName}");
        }
    }


    public static void Main()
    {
        EmployeeDbContext employeeDbContext=new EmployeeDbContext();

        DisplayInformation(employeeDbContext);
        
    }
}
