![Banking Applications Banner](assets/banner.png)

# [C2] Banking Applications Assignment

**Student:** Belal Fayez (`@bilalfayez`)  
**Program:** Simulation Academy — .NET Diploma (Cycle 5)  
**Branch:** `assignment/1-19`  
**Target Framework:** .NET 10 (`net10.0`)

---

## Repository Structure

```text
.
├── submission/
│   ├── assignment/
│   │   ├── BankAtm/
│   │   │   ├── BankAtm.csproj
│   │   │   └── Program.cs
│   │   └── SmartLoanManagement/
│   │       ├── SmartLoanManagement.csproj
│   │       └── Program.cs
│   └── linkedin/
│       └── posts.md
├── .gitignore
└── README.md
```

---

## Projects Overview

### 1. Bank ATM System (`submission/assignment/BankAtm`)
A single-session C# console simulation of a bank cash machine covering all five user stories:
- **Customer Authentication (1.1):** PIN verification (`1234`) with 3 attempts and lockout on failure.
- **ATM Services Menu (1.2):** Opening balance of `15,000.00 EGP` with a looping menu (`Check Balance`, `Withdraw Cash`, `Deposit Cash`, `Exit`) and safe invalid-input handling.
- **Cash Withdrawal (1.3):** Enforces `100`–`5,000 EGP` per withdrawal, `10,000 EGP` daily limit, multiples of `100 EGP`, balance checks, and exact banknote dispensing (`200 EGP` before `100 EGP` from starting stock of `20 × 200` and `30 × 100`).
- **Cash Deposit (1.4):** Accepts `100` and `200 EGP` banknotes one by one (simulating the ATM cash-validator sensor per specification), enforces the `20,000 EGP` per-deposit limit, and updates both account balance and ATM banknote inventory.
- **Session Summary (1.5):** Displays opening balance, total withdrawn, total deposited, final balance, and balance status (`Increased`, `Decreased`, or `Unchanged`).

### 2. Smart Loan Management System (`submission/assignment/SmartLoanManagement`)
A single-application C# console financing assessment and reporting system covering all six user stories:
- **Customer Information & Validation (2.1):** Reads 12 inputs in order, validates all 10 error rules in strict priority order, normalizes name/email, masks the National ID (`**********XXXX`), generates customer reference (`LN-YYYYMMDD-XXXX`), and calculates exact completed age (years) and employment duration (months) relative to the application date.
- **Financial Assessment (2.2):** Computes disposable income, current and updated debt-to-income (DTI) ratios, total monthly debt after financing, and remaining monthly income.
- **Financing Plans & Comparison (2.3):** Compares **Flat Interest** vs. **Reducing Balance** (including `0%` interest) using `decimal` and `MidpointRounding.AwayFromZero`, displaying differences and the lower-cost plan.
- **Eligibility & Risk Classification (2.4):** Evaluates all 7 bank policies using exact unrounded DTI percentages, lists all broken policies in order when rejected, and assigns a risk level (`Low Risk`, `Medium Risk`, `High Risk`, `Unacceptable Risk`).
- **Repayment Schedule (2.5):** Prints the full reducing-balance monthly repayment schedule for approved applications, adjusting the final payment so the closing balance ends at `0.00` and handling month-end due dates (`AddMonths`).
- **Final Financing Report (2.6):** Outputs one complete, formatted report for both approved and rejected applications.

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

---

## How to Run

From the repository root:

### Run Project 1 — Bank ATM System
```bash
dotnet run --project submission/assignment/BankAtm
```

### Run Project 2 — Smart Loan Management System
```bash
dotnet run --project submission/assignment/SmartLoanManagement
```

### Build Both Projects
```bash
dotnet build submission/assignment/BankAtm/BankAtm.csproj
dotnet build submission/assignment/SmartLoanManagement/SmartLoanManagement.csproj
```

---

## Technical Constraints Followed

- Built with top-level statements in `Program.cs` (no custom classes, structs, records, enums, or user-defined methods).
- No arrays, lists, collections, LINQ, files, databases, or third-party packages.
- Uses `decimal` for all monetary calculations with `MidpointRounding.AwayFromZero` and `CultureInfo.InvariantCulture`.

---

## LinkedIn Post

See [`submission/linkedin/posts.md`](submission/linkedin/posts.md) for the published LinkedIn post link on **String vs StringBuilder**.
