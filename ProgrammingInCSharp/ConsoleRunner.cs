namespace ProgrammingInCSharp;
internal class ProgramRunner
{
    static void Main(string[] args)
    {
        Console.Write($"Hello, enter your first name: ");
        var name = Console.ReadLine().Trim();
        Console.WriteLine($"You first name is {name}");

        Console.Write($"Enter your second name: ");
        var name2 = Console.ReadLine();
        Console.WriteLine($"You second name is {name2}");

        Console.Write($"Enter your email: ");
        var email = Console.ReadLine();
        Console.WriteLine($"You emial is {email}");

        bool isGood = false;
        int age;
        do
        {
            Console.Write($"Enter your age: ");
            string input = Console.ReadLine();
            // out - запихни в, якщо вказати int age, то створить нову змінну
            isGood = int.TryParse(input, out age);
        } while (!isGood);
        Console.WriteLine($"You age is {age}");

        Contact? person = null;
        try
        {
        person = new Contact(
            age: age,
            firstName: name,
            secondName: name2,
            email: email
            );
        }
        catch (ArgumentException ae)
        {
            Console.WriteLine("The age is negative");
        }

        if (person != null)
        Console.WriteLine($"Contact: {person.FirstName}" +
            $" {person.SecondName} is {person.Age}." +
            $" Email is {person.Email}");
    }
}

