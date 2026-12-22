using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo culture = CultureInfo.InvariantCulture;

string intakeTop    = "╔══════════════════════════════════════════════════════════════╗";
string intakeBottom = "╚══════════════════════════════════════════════════════════════╝";

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(intakeTop);
Console.WriteLine("║                SMART LOAN MANAGEMENT SYSTEM                  ║");
Console.WriteLine("║                 Financing Application Form                   ║");
Console.WriteLine(intakeBottom);
Console.ResetColor();
Console.WriteLine();

// 2.1 Read 12 inputs in exact order
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("─── Customer Information ────────────────────────────────────────");
Console.ResetColor();

DateOnly applicationDate;
while (true)
{
    Console.Write("Application date (DD/MM/YYYY): ");
    string? raw = Console.ReadLine();
    if (raw == null) return;
    if (DateOnly.TryParseExact(raw.Trim(), "dd/MM/yyyy", culture, DateTimeStyles.None, out applicationDate))
    {
        break;
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ Invalid date format. Please enter date as DD/MM/YYYY.");
    Console.ResetColor();
}

Console.Write("Full name: ");
string rawFullName = Console.ReadLine() ?? "";

Console.Write("National ID: ");
string nationalId = (Console.ReadLine() ?? "").Trim();

Console.Write("Email: ");
string rawEmail = Console.ReadLine() ?? "";

DateOnly dateOfBirth;
while (true)
{
    Console.Write("Date of birth (DD/MM/YYYY): ");
    string? raw = Console.ReadLine();
    if (raw == null) return;
    if (DateOnly.TryParseExact(raw.Trim(), "dd/MM/yyyy", culture, DateTimeStyles.None, out dateOfBirth))
    {
        break;
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ Invalid date format. Please enter date as DD/MM/YYYY.");
    Console.ResetColor();
}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("─── Employment & Income ─────────────────────────────────────────");
Console.ResetColor();

DateOnly employmentStartDate;
while (true)
{
    Console.Write("Employment start date (DD/MM/YYYY): ");
    string? raw = Console.ReadLine();
    if (raw == null) return;
    if (DateOnly.TryParseExact(raw.Trim(), "dd/MM/yyyy", culture, DateTimeStyles.None, out employmentStartDate))
    {
        break;
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ Invalid date format. Please enter date as DD/MM/YYYY.");
    Console.ResetColor();
}

decimal monthlyNetIncome;
while (true)
{
    Console.Write("Monthly net income (EGP): ");
    string? raw = Console.ReadLine();
    if (raw == null) return;
    if (decimal.TryParse(raw.Trim(), NumberStyles.Number, culture, out monthlyNetIncome))
    {
        break;
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ Invalid number. Please enter a numeric value.");
    Console.ResetColor();
}

decimal monthlyLivingExpenses;
while (true)
{
    Console.Write("Monthly living expenses (EGP): ");
    string? raw = Console.ReadLine();
    if (raw == null) return;
    if (decimal.TryParse(raw.Trim(), NumberStyles.Number, culture, out monthlyLivingExpenses))
    {
        break;
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ Invalid number. Please enter a numeric value.");
    Console.ResetColor();
}

decimal existingMonthlyDebt;
while (true)
{
    Console.Write("Existing monthly debt payments (EGP): ");
    string? raw = Console.ReadLine();
    if (raw == null) return;
    if (decimal.TryParse(raw.Trim(), NumberStyles.Number, culture, out existingMonthlyDebt))
    {
        break;
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ Invalid number. Please enter a numeric value.");
    Console.ResetColor();
}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("─── Financing Request ───────────────────────────────────────────");
Console.ResetColor();

decimal requestedAmount;
while (true)
{
    Console.Write("Requested financing amount (EGP): ");
    string? raw = Console.ReadLine();
    if (raw == null) return;
    if (decimal.TryParse(raw.Trim(), NumberStyles.Number, culture, out requestedAmount))
    {
        break;
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ Invalid number. Please enter a numeric value.");
    Console.ResetColor();
}

int durationMonths;
while (true)
{
    Console.Write("Financing duration (months): ");
    string? raw = Console.ReadLine();
    if (raw == null) return;
    if (int.TryParse(raw.Trim(), NumberStyles.Integer, culture, out durationMonths))
    {
        break;
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ Invalid number. Please enter a whole number of months.");
    Console.ResetColor();
}

decimal annualInterestRate;
while (true)
{
    Console.Write("Annual interest rate (%): ");
    string? raw = Console.ReadLine();
    if (raw == null) return;
    if (decimal.TryParse(raw.Trim(), NumberStyles.Number, culture, out annualInterestRate))
    {
        break;
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ Invalid number. Please enter a numeric interest rate.");
    Console.ResetColor();
}

Console.WriteLine();

// 2.1 Validate all inputs in exact required order
bool isValidNationalId = nationalId.Length == 14;
if (isValidNationalId)
{
    for (int i = 0; i < nationalId.Length; i++)
    {
        if (nationalId[i] < '0' || nationalId[i] > '9')
        {
            isValidNationalId = false;
            break;
        }
    }
}

if (!isValidNationalId)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    Console.ResetColor();
    return;
}

if (dateOfBirth > applicationDate)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Date of birth cannot be in the future.");
    Console.ResetColor();
    return;
}

if (employmentStartDate > applicationDate)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Employment start date cannot be in the future.");
    Console.ResetColor();
    return;
}

if (employmentStartDate < dateOfBirth)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
    Console.ResetColor();
    return;
}

if (monthlyNetIncome <= 0m)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    Console.ResetColor();
    return;
}

if (monthlyLivingExpenses < 0m)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    Console.ResetColor();
    return;
}

if (existingMonthlyDebt < 0m)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    Console.ResetColor();
    return;
}

if (requestedAmount <= 0m)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    Console.ResetColor();
    return;
}

if (durationMonths <= 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    Console.ResetColor();
    return;
}

if (annualInterestRate < 0m)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    Console.ResetColor();
    return;
}

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("✔ Application inputs validated. Generating financing report...");
Console.ResetColor();
Console.WriteLine();

// 2.1 Clean and derive customer information
string trimmedName = rawFullName.Trim();
StringBuilder cleanNameBuilder = new StringBuilder();
bool isStartOfWord = true;
bool lastWasSpace = false;

for (int i = 0; i < trimmedName.Length; i++)
{
    char ch = trimmedName[i];
    if (char.IsWhiteSpace(ch))
    {
        if (!lastWasSpace)
        {
            cleanNameBuilder.Append(' ');
            lastWasSpace = true;
            isStartOfWord = true;
        }
    }
    else
    {
        if (isStartOfWord)
        {
            cleanNameBuilder.Append(char.ToUpperInvariant(ch));
            isStartOfWord = false;
        }
        else
        {
            cleanNameBuilder.Append(char.ToLowerInvariant(ch));
        }

        lastWasSpace = false;
    }
}

string fullName = cleanNameBuilder.ToString();
string email = rawEmail.Trim().ToLowerInvariant();
int atIndex = email.IndexOf('@');
string emailProvider = (atIndex >= 0 && atIndex < email.Length - 1) ? email.Substring(atIndex + 1) : "";

string lastFourDigits = nationalId.Substring(10, 4);
string maskedNationalId = "**********" + lastFourDigits;
string customerReference = $"LN-{applicationDate.ToString("yyyyMMdd", culture)}-{lastFourDigits}";

int ageYears = applicationDate.Year - dateOfBirth.Year;
if (applicationDate.Month < dateOfBirth.Month ||
    (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
{
    ageYears--;
}

int employmentMonths = ((applicationDate.Year - employmentStartDate.Year) * 12)
                     + (applicationDate.Month - employmentStartDate.Month);
if (applicationDate.Day < employmentStartDate.Day)
{
    employmentMonths--;
}

// 2.3 Financing Plans and Comparison
decimal annualRate = annualInterestRate / 100m;
decimal monthlyRate = annualRate / 12m;

// Flat interest plan
decimal flatTotalInterest = Math.Round(requestedAmount * annualRate * durationMonths / 12m, 2, MidpointRounding.AwayFromZero);
decimal flatTotalRepayment = Math.Round(requestedAmount + flatTotalInterest, 2, MidpointRounding.AwayFromZero);
decimal flatMonthlyInstallment = Math.Round(flatTotalRepayment / durationMonths, 2, MidpointRounding.AwayFromZero);

// Reducing balance plan
decimal reducingMonthlyInstallment;
if (annualInterestRate == 0m)
{
    reducingMonthlyInstallment = Math.Round(requestedAmount / durationMonths, 2, MidpointRounding.AwayFromZero);
}
else if (durationMonths <= 120 && annualInterestRate <= 1000m)
{
    decimal growthFactor = 1m;
    decimal onePlusRate = 1m + monthlyRate;
    for (int i = 0; i < durationMonths; i++)
    {
        growthFactor *= onePlusRate;
    }

    reducingMonthlyInstallment = Math.Round(
        requestedAmount * monthlyRate * growthFactor / (growthFactor - 1m),
        2,
        MidpointRounding.AwayFromZero);
}
else
{
    double rDouble = (double)annualInterestRate / 100.0 / 12.0;
    double factorDouble = Math.Pow(1.0 + rDouble, durationMonths);
    if (double.IsInfinity(factorDouble))
    {
        reducingMonthlyInstallment = Math.Round(requestedAmount * monthlyRate, 2, MidpointRounding.AwayFromZero);
    }
    else
    {
        double rawInstallment = (double)requestedAmount * rDouble * factorDouble / (factorDouble - 1.0);
        reducingMonthlyInstallment = Math.Round((decimal)rawInstallment, 2, MidpointRounding.AwayFromZero);
    }
}

// Calculate reducing balance total interest from repayment schedule simulation
decimal reducingTotalInterest = 0m;
decimal simBalance = requestedAmount;
for (int month = 1; month <= durationMonths; month++)
{
    decimal monthInterest = Math.Round(simBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
    reducingTotalInterest += monthInterest;

    if (month < durationMonths)
    {
        decimal monthPrincipal = reducingMonthlyInstallment - monthInterest;
        simBalance -= monthPrincipal;
    }
    else
    {
        simBalance = 0m;
    }
}

decimal reducingTotalRepayment = Math.Round(requestedAmount + reducingTotalInterest, 2, MidpointRounding.AwayFromZero);

decimal installmentDifference = Math.Abs(flatMonthlyInstallment - reducingMonthlyInstallment);
decimal interestDifference = Math.Abs(flatTotalInterest - reducingTotalInterest);
decimal repaymentDifference = Math.Abs(flatTotalRepayment - reducingTotalRepayment);

string lowerTotalCostPlan;
if (reducingTotalRepayment < flatTotalRepayment)
{
    lowerTotalCostPlan = "Reducing Balance";
}
else if (flatTotalRepayment < reducingTotalRepayment)
{
    lowerTotalCostPlan = "Flat Interest";
}
else
{
    lowerTotalCostPlan = "Both plans cost the same";
}

// 2.2 Financial Assessment
decimal disposableIncomeBefore = Math.Round(monthlyNetIncome - monthlyLivingExpenses - existingMonthlyDebt, 2, MidpointRounding.AwayFromZero);
decimal currentDtiExact = (existingMonthlyDebt / monthlyNetIncome) * 100m;
decimal totalMonthlyDebtAfter = Math.Round(existingMonthlyDebt + reducingMonthlyInstallment, 2, MidpointRounding.AwayFromZero);
decimal updatedDtiExact = (totalMonthlyDebtAfter / monthlyNetIncome) * 100m;
decimal remainingMonthlyIncome = Math.Round(monthlyNetIncome - monthlyLivingExpenses - totalMonthlyDebtAfter, 2, MidpointRounding.AwayFromZero);

decimal currentDtiDisplay = Math.Round(currentDtiExact, 2, MidpointRounding.AwayFromZero);
decimal updatedDtiDisplay = Math.Round(updatedDtiExact, 2, MidpointRounding.AwayFromZero);

// 2.4 Eligibility and Risk
StringBuilder rejectionReasons = new StringBuilder();

if (ageYears < 21 || ageYears > 60)
{
    rejectionReasons.AppendLine("- Customer age must be between 21 and 60 years.");
}

if (monthlyNetIncome < 5000m)
{
    rejectionReasons.AppendLine("- Monthly net income must be at least 5,000.00 EGP.");
}

if (employmentMonths < 6)
{
    rejectionReasons.AppendLine("- Employment duration must be at least 6 completed months.");
}

if (durationMonths < 6 || durationMonths > 60)
{
    rejectionReasons.AppendLine("- Financing duration must be between 6 and 60 months.");
}

if (requestedAmount > 500000m)
{
    rejectionReasons.AppendLine("- Requested financing amount must not exceed 500,000.00 EGP.");
}

if (updatedDtiExact > 40m)
{
    rejectionReasons.AppendLine("- Updated debt-to-income ratio must not exceed 40.00%.");
}

if (remainingMonthlyIncome < 2000m)
{
    rejectionReasons.AppendLine("- Remaining monthly income must be at least 2,000.00 EGP.");
}

bool isApproved = rejectionReasons.Length == 0;
string applicationDecision = isApproved ? "APPROVED" : "REJECTED";

string riskLevel;
if (updatedDtiExact <= 20m)
{
    riskLevel = "Low Risk";
}
else if (updatedDtiExact <= 30m)
{
    riskLevel = "Medium Risk";
}
else if (updatedDtiExact <= 40m)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}

// 2.6 Final Financing Report
string reportTop    = "╔" + new string('═', 92) + "╗";
string reportBottom = "╚" + new string('═', 92) + "╝";
string sectionLine  = new string('─', 94);

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(reportTop);
Console.WriteLine($"║{"SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT",69}{"",23}║");
Console.WriteLine(reportBottom);
Console.ResetColor();

Console.WriteLine($"{"Customer Reference",-36}: {customerReference}");
Console.WriteLine($"{"Application Date",-36}: {applicationDate.ToString("dd/MM/yyyy", culture)}");

Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine(sectionLine);
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("CUSTOMER PROFILE");
Console.ResetColor();
Console.WriteLine($"{"Full Name",-36}: {fullName}");
Console.WriteLine($"{"National ID",-36}: {maskedNationalId}");
Console.WriteLine($"{"Email",-36}: {email}");
Console.WriteLine($"{"Email Provider",-36}: {emailProvider}");
Console.WriteLine($"{"Date of Birth",-36}: {dateOfBirth.ToString("dd/MM/yyyy", culture)}");
Console.WriteLine($"{"Age",-36}: {ageYears} years");
Console.WriteLine($"{"Employment Start Date",-36}: {employmentStartDate.ToString("dd/MM/yyyy", culture)}");
Console.WriteLine($"{"Employment Duration",-36}: {employmentMonths} months");

Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine(sectionLine);
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("REQUESTED FINANCING");
Console.ResetColor();
Console.WriteLine($"{"Financing Amount",-36}: {Math.Round(requestedAmount, 2, MidpointRounding.AwayFromZero).ToString("N2", culture)} EGP");
Console.WriteLine($"{"Financing Duration",-36}: {durationMonths} months");
Console.WriteLine($"{"Annual Interest Rate",-36}: {Math.Round(annualInterestRate, 2, MidpointRounding.AwayFromZero).ToString("F2", culture)}%");

Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine(sectionLine);
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("FINANCIAL POSITION");
Console.ResetColor();
Console.WriteLine($"{"Monthly Net Income",-36}: {Math.Round(monthlyNetIncome, 2, MidpointRounding.AwayFromZero).ToString("N2", culture)} EGP");
Console.WriteLine($"{"Monthly Living Expenses",-36}: {Math.Round(monthlyLivingExpenses, 2, MidpointRounding.AwayFromZero).ToString("N2", culture)} EGP");
Console.WriteLine($"{"Existing Monthly Debt Payments",-36}: {Math.Round(existingMonthlyDebt, 2, MidpointRounding.AwayFromZero).ToString("N2", culture)} EGP");

Console.Write($"{"Disposable Income Before Financing",-36}: ");
if (disposableIncomeBefore < 0m) Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine($"{disposableIncomeBefore.ToString("N2", culture)} EGP");
Console.ResetColor();

Console.WriteLine($"{"Current Debt-to-Income Ratio",-36}: {currentDtiDisplay.ToString("F2", culture)}%");
Console.WriteLine($"{"Total Monthly Debt After Financing",-36}: {totalMonthlyDebtAfter.ToString("N2", culture)} EGP");

Console.Write($"{"Updated Debt-to-Income Ratio",-36}: ");
if (updatedDtiExact > 40m) Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine($"{updatedDtiDisplay.ToString("F2", culture)}%");
Console.ResetColor();

Console.Write($"{"Remaining Monthly Income",-36}: ");
if (remainingMonthlyIncome < 2000m) Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine($"{remainingMonthlyIncome.ToString("N2", culture)} EGP");
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine(sectionLine);
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("FINANCING PLANS COMPARISON");
Console.ResetColor();
Console.WriteLine($"{"EGP",-24} {"Flat Interest",18} {"Reducing Balance",22} {"Difference",18}");
Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine(new string('─', 85));
Console.ResetColor();
Console.WriteLine($"{"Monthly Installment",-24} {flatMonthlyInstallment.ToString("N2", culture),18} {reducingMonthlyInstallment.ToString("N2", culture),22} {installmentDifference.ToString("N2", culture),18}");
Console.WriteLine($"{"Total Interest",-24} {flatTotalInterest.ToString("N2", culture),18} {reducingTotalInterest.ToString("N2", culture),22} {interestDifference.ToString("N2", culture),18}");
Console.WriteLine($"{"Total Repayment",-24} {flatTotalRepayment.ToString("N2", culture),18} {reducingTotalRepayment.ToString("N2", culture),22} {repaymentDifference.ToString("N2", culture),18}");
Console.WriteLine();
Console.Write($"{"Lower Total Cost",-36}: ");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine(lowerTotalCostPlan);
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine(sectionLine);
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("RISK AND ELIGIBILITY");
Console.ResetColor();

Console.Write($"{"Risk Classification",-36}: ");
if (riskLevel == "Low Risk")
{
    Console.ForegroundColor = ConsoleColor.Green;
}
else if (riskLevel == "Unacceptable Risk")
{
    Console.ForegroundColor = ConsoleColor.Red;
}
Console.WriteLine(riskLevel);
Console.ResetColor();

Console.Write($"{"Application Decision",-36}: ");
Console.ForegroundColor = isApproved ? ConsoleColor.Green : ConsoleColor.Red;
Console.WriteLine(applicationDecision);
Console.ResetColor();

if (isApproved)
{
    DateOnly firstPaymentDate = applicationDate.AddMonths(1);
    DateOnly finalPaymentDate = applicationDate.AddMonths(durationMonths);

    Console.WriteLine($"{"First Payment Date",-36}: {firstPaymentDate.ToString("dd/MM/yyyy", culture)}");
    Console.WriteLine($"{"Final Payment Date",-36}: {finalPaymentDate.ToString("dd/MM/yyyy", culture)}");

    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine(sectionLine);
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.ResetColor();
    Console.WriteLine($"{"No.",-4} {"Due Date",-12} {"Opening Balance",16} {"Payment",12} {"Interest",12} {"Principal",14} {"Closing Balance",16}");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine(new string('─', 92));
    Console.ResetColor();

    decimal openingBalance = requestedAmount;
    for (int month = 1; month <= durationMonths; month++)
    {
        DateOnly dueDate = applicationDate.AddMonths(month);
        decimal interest = Math.Round(openingBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
        decimal payment;
        decimal principal;
        decimal closingBalance;

        if (month < durationMonths)
        {
            payment = reducingMonthlyInstallment;
            principal = payment - interest;
            closingBalance = openingBalance - principal;
        }
        else
        {
            principal = openingBalance;
            payment = openingBalance + interest;
            closingBalance = 0m;
        }

        Console.WriteLine($"{month,-4} {dueDate.ToString("dd/MM/yyyy", culture),-12} {openingBalance.ToString("N2", culture),16} {payment.ToString("N2", culture),12} {interest.ToString("N2", culture),12} {principal.ToString("N2", culture),14} {closingBalance.ToString("N2", culture),16}");

        openingBalance = closingBalance;
    }
}
else
{
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine(sectionLine);
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("REJECTION REASONS");
    Console.Write(rejectionReasons.ToString());
    Console.ResetColor();
}

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(reportBottom);
Console.ResetColor();