namespace AreaOfTriangle
{
    internal class Program
    {
        public static int getHeight(){
            Console.WriteLine("What is the height of your triangle? : ");
            int height = int.Parse(Console.ReadLine());

            return height;

        }
        public static int getBase()
        {
            Console.WriteLine("What is the base of your triangle? : ");
            int Base = int.Parse(Console.ReadLine());

            return Base;

        }
        public static int triangleArea() { 
            int product = getHeight() * getBase();
            int triaArea = product / 2;
           
            return triaArea;

        }
        static void Main(string[] args)
        {
            Console.WriteLine($"The area of your triangle is {Program.triangleArea()}");
        }
    }
}
