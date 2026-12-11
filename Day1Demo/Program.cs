namespace Day1Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int x = 50;

            test t = new test(200);
            t.code = 100;

            // t.Version = 200;

        }
    }
    public class test
    {
        public test(int _version)
        {
            Version = _version;
        }
        public const int Edition = 1;
        public readonly int Version;

        public int code;
    }
}
