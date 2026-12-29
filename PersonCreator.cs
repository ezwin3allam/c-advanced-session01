namespace C__Advanced_Session01
{
    public class PersonCreator<T> where T : Person, IPrintable, new()
    {
        public T Create(string name)
        {
            T person = new T();
            person.Name = name;
            person.Print();
            return person;
        }
    }
}
