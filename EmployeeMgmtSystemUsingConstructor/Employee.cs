using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMgmtSystemUsingConstructor
{
    public class Employee
    {
        public int Id;
        public string Name;
        public decimal Salary;

        //public Employee()
        //{
        //    Console.WriteLine("Default Employee Constructor ");
        //}

        //public Employee(string Name)
        //{
        //    this.Name = Name;
        //}
        //public Employee(int Id, string Name, decimal Salary)
        //{
        //    this.Id = Id;
        //    this.Name = Name;
        //    this.Salary = Salary;
        //}

        public Employee() : this("Unknown")
            {
            Console.WriteLine("Default");
            }
            
            public Employee(string name):this(0,name,0)
                 {
                     Console.WriteLine("New Constructor");
                 }

        public Employee(int id, string name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
            Console.WriteLine("Main Constructor");
        }

        public Employee(Employee emp)
        {
            Id= emp.Id;
            Name = emp.Name;
            Salary = emp.Salary;
        }
    }
    
    public class PermanantEmployee : Employee
    {
        public string department;
        public PermanantEmployee(int id, string name, decimal salary, string department) :
            base( id,  name, salary)
        {
            this.department = department;
            Console.WriteLine("Permanant Employee Constructor");
        }
    }


}
