 
Console.OutputEncoding = Encoding.UTF8;
string topBorder    = "╔════════════════════════════════════════════════════════════╗";
string midBorder    = "╠════════════════════════════════════════════════════════════╣";
string thinBorder   = "╟────────────────────────────────────────────────────────────╢";
string bottomBorder = "╚════════════════════════════════════════════════════════════╝";


const string correctPin = "1234";
const int maxPinAttempts = 3;

// Welcome & Authentication Header
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(topBorder);
Console.WriteLine("║                      BANK ATM SYSTEM                       ║");
Console.WriteLine("║                Welcome — Card Inserted                     ║");
Console.WriteLine(bottomBorder);
Console.ResetColor();
Console.WriteLine();

// 1.1 Customer Authentication
bool isAuthenticated = false;
int attemptsLeft = maxPinAttempts;

while (attemptsLeft > 0)
{
    Console.Write("Enter PIN: ");
    string enteredPin = (Console.ReadLine() ?? "").Trim();

    if (enteredPin == correctPin)
    {
        isAuthenticated = true;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✔ PIN accepted. Access granted.");
        Console.ResetColor();
        break;
    }

    attemptsLeft--;
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"✖ Wrong PIN. Attempts left: {attemptsLeft}");
    Console.ResetColor();
}

if (!isAuthenticated)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(topBorder);
    Console.WriteLine("║         ✖ ACCESS BLOCKED — TOO MANY WRONG ATTEMPTS         ║");
    Console.WriteLine(bottomBorder);
    Console.ResetColor();
    return;
}
