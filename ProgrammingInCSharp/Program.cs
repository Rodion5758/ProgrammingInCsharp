namespace ProgrammingInCSharp;
internal enum CardType {
    Adult,
    Junior,
}
public class Contact
{

    public string FirstName { get; private set; }
    public string SecondName { get; private set; }
    public string? Email { get; set; }

    private CardType _type;
    
    internal Contact(string firstName, string secondName, int age, string? email = null)
    {
        this.FirstName = firstName;
        this.SecondName = secondName;
        this.Age = age;
        this.Email = email;

        _type = age > 18 ? CardType.Adult : CardType.Junior;
    }

    private int _age;
    public int Age
    {
        get { return _age; }
        private set
        {
            if (value < 0) throw new ArgumentException();
            else _age = value;
        }
    }


}

