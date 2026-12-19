using EFrameWorkORM.Data;
using EFrameWorkORM.Entity;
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


    public static void AddEmployeeInformation(EmployeeDbContext context)
    {
        Console.Write("Enter Employee Id: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter first Name: ");
        string? firstName = Console.ReadLine();

        Console.Write("Enter last Name: ");
        string? lastName = Console.ReadLine();

        Console.Write("Enter salary: ");
        double salary = double.Parse(Console.ReadLine());

        Console.Write("Enter department: ");
        string? dept_name = Console.ReadLine();

        Console.Write("Enter Email: ");
        string? email = Console.ReadLine();

        var departments = context.Departments.AsNoTracking().ToList();
        int deptId = context.Departments
                   .Where(d => d.DepartmentName == dept_name)
                   .Select(d => d.DeptId)
                   .FirstOrDefault();
        
        Employee emp=new Employee
        {
            Id=id,
            FirstName=firstName,
            LastName=lastName,
            Salary=salary,
            DeptId=deptId,
            Email=email
        };

        context.Employees.Add(emp);
        context.SaveChanges();

    }
    public static void Main()
    {
        EmployeeDbContext employeeDbContext=new EmployeeDbContext();

        DisplayInformation(employeeDbContext);

        AddEmployeeInformation(employeeDbContext);


    }
}
