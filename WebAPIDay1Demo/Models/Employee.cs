namespace WebAPIDay1Demo.Models
{
    //Class Single but table name is plural
    public class Employee
    {
        public static List<Employee> employees = new List<Employee>()
        {
            new Employee(){Id=1, Name="John", Salary=1000},
            new Employee(){Id=2, Name="Mary", Salary=2000},
            new Employee(){Id=3, Name="Steve", Salary=3000},
        };

        public int Id { get; set; } // = 0;
        public string Name { get; set; }  //= string.Empty;
        public double Salary { get; set; }
        //private int myVar;
        //public int MyProperty
        //{
        //    get { 
        //        if(myVar<0)
        //            return 0;
        //            else
        //            return myVar; 
        //    }
        //    set { myVar = value; }
        //}
    }
}
