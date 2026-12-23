using System.Globalization;
using System.Text;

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

// 1.2 ATM Services
const decimal openingBalance = 15000m;
const decimal minWithdrawal = 100m;
const decimal maxWithdrawal = 5000m;
const decimal dailyWithdrawalLimit = 10000m;
const decimal maxDepositLimit = 20000m;

int notes200 = 20;
int notes100 = 30;
decimal balance = openingBalance;
decimal totalWithdrawn = 0m;
decimal totalDeposited = 0m;

CultureInfo culture = CultureInfo.InvariantCulture;
bool isSessionActive = true;

while (isSessionActive)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(topBorder);
    Console.WriteLine("║                      BANK ATM SCREEN                       ║");
    Console.WriteLine("║                  Please Select a Service                   ║");
    Console.WriteLine(midBorder);
    Console.Write("║");
    Console.ResetColor();
    Console.Write($" {"◄ [1] Check Balance",-29}{"Withdraw Cash [2] ►",29} ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("║");
    Console.WriteLine("║                                                            ║");
    Console.Write("║");
    Console.ResetColor();
    Console.Write($" {"◄ [3] Deposit Cash",-29}{"Exit [4] ►",29} ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("║");
    Console.WriteLine(bottomBorder);
    Console.ResetColor();

    Console.Write("Choose (1-4): ");
    string choice = (Console.ReadLine() ?? "").Trim();

    switch (choice)
    {
        case "1":
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(topBorder);
            Console.WriteLine("║                      ACCOUNT BALANCE                       ║");
            Console.WriteLine(thinBorder);
            Console.Write("║  ");
            Console.ResetColor();
            Console.Write("Current Balance : ");
            Console.ForegroundColor = ConsoleColor.Green;
            string balanceText = $"{balance.ToString("N2", culture)} EGP";
            Console.Write($"{balanceText,-38}");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ║");
            Console.WriteLine(bottomBorder);
            Console.ResetColor();
            break;

        case "2":
            // 1.3 Cash Withdrawal
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("─── Cash Withdrawal ──────────────────────────────────────────");
            Console.ResetColor();
            Console.WriteLine($"Limits: {minWithdrawal.ToString("N0", culture)}–{maxWithdrawal.ToString("N0", culture)} EGP per transaction | Multiples of 100 EGP");
            Console.Write("Amount to withdraw: ");
            string withdrawInput = (Console.ReadLine() ?? "").Trim();

            if (!decimal.TryParse(withdrawInput, NumberStyles.Number, culture, out decimal withdrawAmount))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✖ Withdrawal rejected: please enter a valid numeric amount.");
                Console.ResetColor();
                break;
            }

            if (withdrawAmount < minWithdrawal)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✖ Withdrawal rejected: minimum withdrawal is {minWithdrawal.ToString("N2", culture)} EGP.");
                Console.ResetColor();
                break;
            }

            if (withdrawAmount > maxWithdrawal)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✖ Withdrawal rejected: maximum withdrawal per transaction is {maxWithdrawal.ToString("N2", culture)} EGP.");
                Console.ResetColor();
                break;
            }

            if (withdrawAmount % 100m != 0m)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✖ Withdrawal rejected: amount must be a multiple of 100 EGP.");
                Console.ResetColor();
                break;
            }

            if (withdrawAmount > balance)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✖ Withdrawal rejected: not enough balance. Current balance is {balance.ToString("N2", culture)} EGP.");
                Console.ResetColor();
                break;
            }

            if (totalWithdrawn + withdrawAmount > dailyWithdrawalLimit)
            {
                decimal remainingDailyLimit = dailyWithdrawalLimit - totalWithdrawn;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✖ Withdrawal rejected: daily limit exceeded. Remaining daily limit is {remainingDailyLimit.ToString("N2", culture)} EGP.");
                Console.ResetColor();
                break;
            }

            int needed200 = (int)(withdrawAmount / 200m);
            int used200 = needed200 < notes200 ? needed200 : notes200;
            decimal remainingAmount = withdrawAmount - (used200 * 200m);
            int needed100 = (int)(remainingAmount / 100m);

            if (needed100 > notes100)
            {
                decimal availableCash = (notes200 * 200m) + (notes100 * 100m);
                Console.ForegroundColor = ConsoleColor.Red;
                if (withdrawAmount > availableCash)
                {
                    Console.WriteLine($"✖ Withdrawal rejected: only {availableCash.ToString("N2", culture)} EGP is left in the ATM.");
                }
                else
                {
                    Console.WriteLine("✖ Withdrawal rejected: ATM cannot dispense the exact amount with the available banknotes.");
                }
                Console.ResetColor();
                break;
            }

            notes200 -= used200;
            notes100 -= needed100;
            balance -= withdrawAmount;
            totalWithdrawn += withdrawAmount;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✔ Withdrawal successful: {withdrawAmount.ToString("N2", culture)} EGP");
            Console.WriteLine($"  Take: {used200} x 200, {needed100} x 100");
            Console.ResetColor();
            break;

        case "3":
            // 1.4 Cash Deposit
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("─── Cash Deposit ─────────────────────────────────────────────");
            Console.ResetColor();
            Console.WriteLine($"Accepted banknotes: 100 EGP, 200 EGP | Max deposit: {maxDepositLimit.ToString("N0", culture)} EGP");
            Console.Write("How many banknotes do you want to deposit? ");
            string countInput = (Console.ReadLine() ?? "").Trim();

            if (!int.TryParse(countInput, NumberStyles.Integer, culture, out int noteCount) || noteCount <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✖ Invalid number of banknotes. No deposit was made.");
                Console.ResetColor();
                break;
            }

            decimal acceptedTotal = 0m;
            int deposited200 = 0;
            int deposited100 = 0;

            for (int i = 1; i <= noteCount; i++)
            {
                Console.Write($"Insert banknote {i} of {noteCount} (100 or 200): ");
                string noteInput = (Console.ReadLine() ?? "").Trim();

                if (!int.TryParse(noteInput, NumberStyles.Integer, culture, out int noteValue) ||
                    (noteValue != 100 && noteValue != 200))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✖ Banknote rejected: only 100 and 200 EGP banknotes are accepted.");
                    Console.ResetColor();
                    continue;
                }

                if (acceptedTotal + noteValue > maxDepositLimit)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"✖ Banknote rejected: one deposit cannot exceed {maxDepositLimit.ToString("N2", culture)} EGP. Stopping deposit.");
                    Console.ResetColor();
                    break;
                }

                acceptedTotal += noteValue;
                if (noteValue == 200)
                {
                    deposited200++;
                }
                else
                {
                    deposited100++;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✔ Accepted {noteValue} EGP (running total: {acceptedTotal.ToString("N2", culture)} EGP).");
                Console.ResetColor();
            }

            if (acceptedTotal == 0m)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✖ No deposit was made.");
                Console.ResetColor();
            }
            else
            {
                notes200 += deposited200;
                notes100 += deposited100;
                balance += acceptedTotal;
                totalDeposited += acceptedTotal;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✔ Deposit accepted: {acceptedTotal.ToString("N2", culture)} EGP.");
                Console.ResetColor();
            }
            break;

        case "4":
            isSessionActive = false;
            break;

        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✖ Invalid choice. Please choose 1, 2, 3, or 4.");
            Console.ResetColor();
            break;
    }
}

// 1.5 Session Summary
string balanceStatus;
if (balance > openingBalance)
{
    balanceStatus = "Increased";
}
else if (balance < openingBalance)
{
    balanceStatus = "Decreased";
}
else
{
    balanceStatus = "Unchanged";
}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(topBorder);
Console.WriteLine("║                      SESSION SUMMARY                       ║");
Console.WriteLine(midBorder);
Console.ResetColor();

string openingText = $"{openingBalance.ToString("N2", culture)} EGP";
string withdrawnText = $"{totalWithdrawn.ToString("N2", culture)} EGP";
string depositedText = $"{totalDeposited.ToString("N2", culture)} EGP";
string finalText = $"{balance.ToString("N2", culture)} EGP";

Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("║  "); Console.ResetColor();
Console.Write($"{"Opening balance",-18}: {openingText,-36}");
Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("  ║"); Console.ResetColor();

Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("║  "); Console.ResetColor();
Console.Write($"{"Total withdrawn",-18}: {withdrawnText,-36}");
Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("  ║"); Console.ResetColor();

Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("║  "); Console.ResetColor();
Console.Write($"{"Total deposited",-18}: {depositedText,-36}");
Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("  ║"); Console.ResetColor();

Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine(thinBorder); Console.ResetColor();

Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("║  "); Console.ResetColor();
Console.Write($"{"Final balance",-18}: {finalText,-36}");
Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("  ║"); Console.ResetColor();

Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("║  "); Console.ResetColor();
Console.Write($"{"Balance status",-18}: ");
if (balanceStatus == "Increased")
{
    Console.ForegroundColor = ConsoleColor.Green;
}
else if (balanceStatus == "Decreased")
{
    Console.ForegroundColor = ConsoleColor.Red;
}
Console.Write($"{balanceStatus,-36}");
Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("  ║");
Console.WriteLine(bottomBorder);
Console.ResetColor();