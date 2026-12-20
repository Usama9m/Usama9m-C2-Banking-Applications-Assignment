

using System;

Console.WriteLine("Enter Application Date,");
if (!DateTime.TryParse(Console.ReadLine(), out DateTime applicationDate))
{
    Console.WriteLine("Enter a valid date");

}



Console.WriteLine("FullName");
string fullName = Console.ReadLine() ?? string.Empty;
fullName.Trim();
string[] fullNameParts = fullName.Split(" ", StringSplitOptions.RemoveEmptyEntries);
for (int i = 0; i < fullNameParts.Length; i++)
{
    fullNameParts[i] = char.ToLower(fullNameParts[i][0]) + fullNameParts[i].Substring(1).ToLower();
}
fullName = string.Join(" ", fullNameParts);




Console.WriteLine("National ID");
string nationalId = Console.ReadLine();
string nationalIdAstrisk = new string('*', nationalId.Length - 4) + nationalId.Substring(nationalId.Length - 4);

string customerReference = "LN-" + applicationDate.ToString("yyyyMMdd") + "-" + nationalId.Substring(nationalId.Length - 4);

Console.WriteLine("Email");
string email = Console.ReadLine() ?? string.Empty;
email.Trim().ToLower();
int emailIndex = email.IndexOf("@");
string emailDomain = email.Substring(emailIndex + 1);


Console.WriteLine("birthDate");
if (DateTime.TryParse(Console.ReadLine(), out DateTime birthDate))


    Console.WriteLine("Enter Employment start date");
if (DateOnly.TryParse(Console.ReadLine(), out DateOnly employmentStartDate))
    Console.ReadLine();



int age = applicationDate.Year - birthDate.Year;

Console.WriteLine("EnterMonthly net income");
decimal monthlyNetIncome = decimal.TryParse(Console.ReadLine(), out decimal income) ? income : 0;

Console.WriteLine("Enter Monthly living Expenses");
decimal monthlyLivingExpenses = decimal.TryParse(Console.ReadLine(), out decimal expenses) ? expenses : 0;

Console.WriteLine("Enter Existing monthly debt payments");
decimal existingMonthlyDebtPayments = decimal.TryParse(Console.ReadLine(), out decimal debtPayments) ? debtPayments : 0;

Console.WriteLine("Enter Requested amount");
decimal requestedAmount = decimal.TryParse(Console.ReadLine(), out decimal amount) ? amount : 0;

Console.WriteLine("Enter Duration in months");
int durationInMonths = int.TryParse(Console.ReadLine(), out int duration) ? duration : 0;

Console.WriteLine("Annual interest rate 18");
decimal enterAnnualRate = decimal.TryParse(Console.ReadLine(), out decimal interestRate) ? interestRate : 0;




decimal disposableIncomeBeforeFinancing = monthlyNetIncome - (monthlyLivingExpenses + existingMonthlyDebtPayments);


decimal currentDebtToIncomeRatio = (existingMonthlyDebtPayments / monthlyNetIncome) * 100;

decimal totalMonthlyDebtAfterFinancing = existingMonthlyDebtPayments + (requestedAmount / durationInMonths);

decimal newDebtToIncomeRatio = (totalMonthlyDebtAfterFinancing / monthlyNetIncome) * 100;
decimal remainingMonthlyIncomeAfterFinancing = monthlyNetIncome - (monthlyLivingExpenses + totalMonthlyDebtAfterFinancing);

///As a financing officer, I want to calculate our two plans and compare them, so that the customer
///sees the real cost of each one

///Flat interest --> fi

decimal P = amount;
int n = duration;
decimal r = interestRate / (12 * 100);

decimal fi_totalInterest = P * interestRate * n / 12;
decimal fi_monthlyInstallment = (P + fi_totalInterest) / n;
decimal fi_totalRepayment = P + fi_totalInterest;


///Reducing balance --> rb
///
decimal pow = (decimal)Math.Pow(1 + (double)r, n);
decimal rb_monthlyInstallment = 0m;
if (r == 0m)
{
    rb_monthlyInstallment = P / n;
}
else
{

    rb_monthlyInstallment = (P * r * pow) / (pow - 1);   //P x r ×( 1 + r)^n ÷ ((1 + r)^n -1 )
}

decimal rb_totalRepyment = rb_monthlyInstallment * n;
decimal rb_totalInterest = rb_totalRepyment - P;
decimal differnceMonthlyInstallment = fi_monthlyInstallment - rb_monthlyInstallment;
decimal differnceTotalInterest = fi_totalInterest - rb_totalInterest;
decimal differnceTotalRepayment = fi_totalRepayment - rb_totalRepyment;


Console.WriteLine("-FINANCING PLANS COMPARISON");
Console.WriteLine("EGP                       Flat Interest        Reducing Balance              Difference");
Console.WriteLine($"Monthly Installment     {fi_monthlyInstallment}   {rb_monthlyInstallment}       {differnceMonthlyInstallment}  ");
Console.WriteLine($"Total Interest                   {fi_totalInterest}              {rb_totalInterest}               {differnceTotalInterest}");
Console.WriteLine($"Total Repayment                    {fi_totalRepayment}              {rb_totalRepyment}               {differnceTotalRepayment}");

if (fi_totalRepayment > rb_totalRepyment)
{
    Console.WriteLine($"Lower Total Cost:           Reducing Balance   ");
}
else if (fi_totalRepayment < rb_totalRepyment)
{
    Console.WriteLine($"Lower Total Cost:           Flat Interest   ");

}
else
    Console.WriteLine($"Lower Total Cost:           No Of Them Both Equals   ");





/// Decision Making
/// 

DateOnly today = DateOnly.FromDateTime(DateTime.Today);
int employeeDuration = (today.Year - employmentStartDate.Year) * 12
    + today.Month - employmentStartDate.Month;


List<string> rejectResons = new List<string>();
if (age < 21 || age > 60)
    rejectResons.Add("Customer age must be between 21 and 60 years.");
if (monthlyNetIncome < 5000m)
    rejectResons.Add("Monthly net income must be at least 5,000.00 EGP.");
if (employeeDuration < 6)
    rejectResons.Add("Employment duration must be at least 6 completed months.");
if (duration < 6 || duration > 60)
    rejectResons.Add("Financing duration must be between 6 and 60 months.");
if (amount > 500000m)
    rejectResons.Add("Requested financing amount must not exceed 500,000.00 EGP");
if (newDebtToIncomeRatio > 40m)
    rejectResons.Add("Updated debt-to-income ratio must not exceed 40.00%.");
if (remainingMonthlyIncomeAfterFinancing > 2000m)
    rejectResons.Add("Remaining monthly income must be at least 2,000.00 EGP");

bool isApproved = rejectResons.Count == 0;
string applicationDecision = string.Empty;
if (isApproved)
    applicationDecision = "Approved";
else
    applicationDecision = "Rejected";




string riskLevel = string.Empty;
if (newDebtToIncomeRatio <= 20m)
    riskLevel = "Low Risk";
else if (newDebtToIncomeRatio <= 30m)
    riskLevel = "Medium Risk";
else if (newDebtToIncomeRatio < 40m)
    riskLevel = "High Risk";


DateTime fristPaymentDate = applicationDate;
DateTime finalPaymentDate = applicationDate.AddMonths(n);

Console.WriteLine("FINANCING PLANS COMPARISON");
Console.WriteLine($"Risk Classification               : {riskLevel}");
Console.WriteLine($"Application Decision              : {applicationDecision}");
Console.WriteLine($"First Payment Date                : {fristPaymentDate}");
Console.WriteLine($"Final Payment Date                : {finalPaymentDate}");

if (isApproved)
{
    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.WriteLine("No.  Due Date      Opening Balance      Payment     Interest     Principal   Closing Balance");
    decimal openingBalance = P;

    decimal regPayment = Math.Round(rb_monthlyInstallment, 2, MidpointRounding.AwayFromZero);
    for (int i = 0; i < n; i++)
    {
        DateTime dueDate = applicationDate.AddMonths(n);
        decimal interest = Math.Round(openingBalance * r, 2, MidpointRounding.AwayFromZero);
        decimal payment;
        decimal principal;
        decimal closing_balance;

        if (i==n)
        {
            payment = openingBalance + interest;
            principal = openingBalance;
            closing_balance = 0m;
        }
        else
        {
            payment = regPayment;
            principal = payment - interest;
            closing_balance = openingBalance - principal;
        }
        Console.WriteLine($"{n}.  {dueDate}      {openingBalance}      {payment}     {interest}     {principal}   {closing_balance}");


    }


}