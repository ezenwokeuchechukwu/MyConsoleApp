// Prints "Hello, World!"
Console.WriteLine("Hello, World!");

// Use string interpolation to output the current date and time
Console.WriteLine($"The current time is {DateTime.Now}");

// Get the current date
DateTime today = DateTime.Now;

// Find the next Christmas date
DateTime nextChristmas = new DateTime(today.Year, 12, 25);

// If today's date is past Christmas, set next Christmas to next year
if (today > nextChristmas)
{
    nextChristmas = new DateTime(today.Year + 1, 12, 25);
}

// Calculate the difference in days
int daysUntilChristmas = (nextChristmas - today).Days;

// Print the number of days until Christmas using string interpolation
Console.WriteLine($"There are {daysUntilChristmas} days until Christmas.");
