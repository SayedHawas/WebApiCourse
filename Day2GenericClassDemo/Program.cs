namespace Day2GenericClassDemo
{
    internal class Program
    {

        static Employee GetEmployee()
        {
            List<Employee> employees = new List<Employee>();
            return new Employee { Id = 1, Name = "John Doe", Salary = 50000.00m };
        }
        static void Main(string[] args)
        {



            Console.WriteLine("Hello, World!");
            MyCollection<int> myCollection = new MyCollection<int>(5);
            myCollection.Add(10);
            myCollection.Add(20);
            myCollection.Add(30);
            myCollection.Add(40);
            myCollection.Add(50);
            Console.WriteLine(myCollection.Get(0));
            Console.WriteLine(myCollection.Get(1));
            Console.WriteLine(myCollection.Get(2));
            Console.WriteLine(myCollection.Get(3));
            Console.WriteLine(myCollection.Get(4));
            //------------------------------------------
            MyCollection<decimal> myCollection2 = new MyCollection<decimal>(5);
            myCollection2.Add(10.5m);
            myCollection2.Add(20.5m);
            myCollection2.Add(30.5m);
            myCollection2.Add(40.5m);
            myCollection2.Add(50.5m);
            Console.WriteLine(myCollection2.Get(0));
            Console.WriteLine(myCollection2.Get(1));
            Console.WriteLine(myCollection2.Get(2));
            Console.WriteLine(myCollection2.Get(3));
            Console.WriteLine(myCollection2.Get(4));
            //------------------------------------------
            MyCollection<string> myCollection3 = new MyCollection<string>(5);
            myCollection3.Add("Number 1");
            myCollection3.Add("Number 2");
            myCollection3.Add("Number 3");
            myCollection3.Add("Number 4");
            myCollection3.Add("Number 5");
            Console.WriteLine(myCollection3.Get(0));
            Console.WriteLine(myCollection3.Get(1));
            Console.WriteLine(myCollection3.Get(2));
            Console.WriteLine(myCollection3.Get(3));
            Console.WriteLine(myCollection3.Get(4));

            MyCollection<Employee> myCollection4 = new MyCollection<Employee>(5);
            myCollection4.Add(GetEmployee());
            Console.WriteLine(myCollection4.Get(0));


            // [Type Can Be Data Type] , Class , Interface , Struct , Enum

            int x = 5;
            object obj = x; // Boxing
            int z = x + (int)obj; // Unboxing

            Console.ReadLine();
        }
    }
    public class MyCollection<T> //Generic Class
    {
        private int _length = 0;
        public int Length { get => _length; set => _length = value; }
        int index = 0;

        public MyCollection(int length)
        {
            Length = length;
        }
        //Array
        List<T> arr = new List<T>();  // Generic Collection  
        //Read
        public T Get(int index)     //Generic Method
        {
            if (index < Length)
            {
                return arr[index];
            }
            else
            {
                Console.WriteLine("Index is out of range");
                throw new IndexOutOfRangeException();
                //return -1;
            }
        }
        //Write
        public void Add(T value) //Generic Parameter
        {
            //Lenght
            if (index < Length)
            {
                arr.Add(value);
                index++;
            }
            else
            {
                Console.WriteLine("Array is full");
            }
        }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
    }
}
//Class sealed , Partial , Normal , Abstract , static , Generic

