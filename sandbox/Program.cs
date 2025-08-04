namespace Sandbox;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to my sandbox.");
        
        Console.Write("Please enter your name: ");
        string? name = Console.ReadLine();
        
        // Get current time and determine greeting
        DateTime now = DateTime.Now;
        string greeting;
        
        if (now.Hour < 12)
        {
            greeting = "Good morning";
        }
        else if (now.Hour < 17)
        {
            greeting = "Good afternoon";
        }
        else
        {
            greeting = "Good evening";
        }
        
        Console.WriteLine($"{greeting}, {name}! Current time: {now:HH:mm:ss}");
        
        // Create list of people and populate with 100 default objects
        var people = new List<Person>();
        
        for (int i = 0; i < 100; i++)
        {
            people.Add(new Person(){
                FirstName = $"Person{i + 1}",
                LastName = $"LastName{i + 1}",
                DateOfBirth = DateTime.Now.AddYears(-25 - i),
                PhoneNumber = $"555-{i + 1:D4}"
            });
        }
        
        Console.WriteLine($"Created {people.Count} people in the list.");
        
        // Ask for input to populate the first person
        Console.WriteLine("\nLet's update the first person with your input:");
        
        Console.Write("Enter first name: ");
        string? firstName = Console.ReadLine();
        
        Console.Write("Enter last name: ");
        string? lastName = Console.ReadLine();
        
        Console.Write("Enter date of birth (yyyy-MM-dd): ");
        var dobInput = Console.ReadLine();
        
        Console.Write("Enter phone number: ");
        string? phoneNumber = Console.ReadLine();
        
        // Update the first person
        if (people.Count > 0)
        {
            people[0].FirstName = firstName ?? "Unknown";
            people[0].LastName = lastName ?? "Unknown";
            
            if (DateTime.TryParse(dobInput, out DateTime dob))
            {
                people[0].DateOfBirth = dob;
            }
            
            people[0].PhoneNumber = phoneNumber ?? "Unknown";
            
            Console.WriteLine($"\nUpdated first person: {people[0].FirstName} {people[0].LastName}");
            Console.WriteLine($"Date of Birth: {people[0].DateOfBirth:yyyy-MM-dd}");
            Console.WriteLine($"Phone: {people[0].PhoneNumber}");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
