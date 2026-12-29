namespace C__Advanced_Session01
{
    public class PersonGreeter<T> where T : Person
    {
        public void Greet(T person)
        {
            Console.WriteLine($"Hello {person.Name}");
        }
    }
}
