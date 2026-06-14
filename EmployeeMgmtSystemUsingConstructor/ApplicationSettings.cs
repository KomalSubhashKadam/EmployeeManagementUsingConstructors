using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMgmtSystemUsingConstructor
{
    public class ApplicationSettings
    {
        public static string ConnectionStrings;
        static ApplicationSettings()
        {
            Console.WriteLine("Loading Application Settings...");
            ConnectionStrings = "server=localhost;Database=WebApiLearing";
        }
    }
}
