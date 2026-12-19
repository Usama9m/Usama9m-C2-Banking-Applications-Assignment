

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
if (DateTime.TryParse(Console.ReadLine(), out DateTime employmentStartDate))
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
