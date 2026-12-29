namespace C__Advanced_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 2

            Container<string> container = new Container<string>();
            container.Add("apple");
            container.Add("banana");

            Console.WriteLine(container.Get(0));
            Console.WriteLine(container.Get(1));

            #endregion


            #region 3

            Pair<int, string> pair = new Pair<int, string>(1, "one");
            Console.WriteLine($"{pair.Key} : {pair.Value}");

            #endregion


            #region 4

            int x = 5;
            int y = 10;

            GenericMethods.Swap(ref x, ref y);
            Console.WriteLine($"x = {x}, y = {y}");

            #endregion


            #region 5

            int[] numbers = { 3, 9, 4, 7 };
            Console.WriteLine(GenericMethods.FindMax(numbers));

            #endregion


            #region 7

            ValueBox<int> valueBox = new ValueBox<int>(20);
            Console.WriteLine(valueBox.Value);

            #endregion


            #region 8

            ReferenceBox<string> referenceBox = new ReferenceBox<string>("hello");
            Console.WriteLine(referenceBox.Value);

            #endregion


            #region 9

            Factory<Student> factory = new Factory<Student>();
            Student student = factory.Create();
            Console.WriteLine(student.Name);

            #endregion


            #region 10

            student.Name = "sara";

            Printer<Student> printer = new Printer<Student>();
            printer.PrintItem(student);

            #endregion


            #region 11

            PersonGreeter<Student> greeter = new PersonGreeter<Student>();
            greeter.Greet(student);

            #endregion


            #region 12

            PersonCreator<Student> creator = new PersonCreator<Student>();
            creator.Create("omar");

            #endregion


            #region 14

            SafeList<int> safeList = new SafeList<int>();
            safeList.Add(50);

            Console.WriteLine(safeList.Get(0));
            Console.WriteLine(safeList.Get(8));

            #endregion


            #region 20

            Cache<string, int> cache = new Cache<string, int>();
            cache.Add("math", 95, TimeSpan.FromSeconds(1));
            cache.Add("physics", 88, TimeSpan.FromMinutes(5));
            cache.Add("english", 76, TimeSpan.FromMinutes(5));

            Console.WriteLine(cache.Get("math"));
            Console.WriteLine(cache.Contains("math"));

            cache.Remove("english");
            Console.WriteLine(cache.Contains("english"));

            Thread.Sleep(1500);

            Console.WriteLine(cache.Contains("math"));
            Console.WriteLine(cache.Get("math"));
            Console.WriteLine(cache.Get("physics"));

            #endregion

        }
    }
}
