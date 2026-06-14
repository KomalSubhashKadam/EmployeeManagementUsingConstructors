using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMgmtSystemUsingConstructor
{
    public static class EmployeeFactory
    {
        public static Employee createDefaultEmployee()
        {
            return new Employee
                (
                0,"New Employee",
                25000
                );
        }
    }
}
