namespace C__Advanced_Session01
{
    public class Student : Person, IPrintable
    {
        public void Print()
        {
            Console.WriteLine($"Student : {Name}");
        }
    }
}
