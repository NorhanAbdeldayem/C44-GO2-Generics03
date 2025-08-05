using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session3
{
    internal class Employee:IComparable<Employee>
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public decimal Salary { get; set; }


        public Employee(int _Id, string? _Name, decimal _Salary)
        {
            Id = _Id;

            Name = _Name;

            Salary = _Salary;
        }



        public override string ToString()
        {
            return $"Id:{Id}\nName:{Name}\nSalary:{Salary:c}";
        }

        public override bool Equals(object? obj)
        {
            Employee? employee = obj as Employee;
            if (employee is null) return false;
            return Id == employee.Id && Name == employee.Name && Salary == employee.Salary;

        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Salary);
        }

        public int CompareTo(Employee? employee)
        {
            if(employee is null) return 1; // null is less than any other value
            return this.Id.CompareTo(employee.Id); // compare by Id
        }
    }
}
