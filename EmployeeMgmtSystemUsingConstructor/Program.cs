namespace EmployeeMgmtSystemUsingConstructor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine(ApplicationSettings.ConnectionStrings);
            Logger logger = Logger.GetInstance();

            logger.Log("Application Started...");

            Employee e1 = new Employee(1,"Komal",25000);
            Employee e2 = new Employee(e1);

            PermanantEmployee p1 = new PermanantEmployee(1, "komal", 23000, "IT");

            Employee defaultemp = EmployeeFactory.createDefaultEmployee();
            logger.Log("Application Ended...");
        }
    }
}