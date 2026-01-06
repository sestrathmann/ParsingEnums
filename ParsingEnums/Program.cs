// See https://aka.ms/new-console-template for more information
//start of try/cathc block
try
{
    //prompt user for day of the week
    Console.WriteLine("Enter a day of the week:");
    //read user input the "?" is to allow for null values
    string? input = Console.ReadLine();

    Days day =                      // variable of type Days enum
    (Days)                          // cast parse object result to Days enum
    Enum.Parse(                     // convert string into enum value (which is returned as an object)
        typeof(Days),               // which enum type?
        input,                      // user input
        true                        // ignore case differences
    );

    Console.WriteLine($"You entered: {day}");
}
catch (Exception)
{
    Console.WriteLine($"Please enter an actual day of the week");
}

//enum for days of the week, can't put on top because it's not a top-level statement
public enum Days
{
    Sunday,
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday
}
