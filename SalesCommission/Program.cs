// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}
if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = (netSales / monthlyTarget) * 100m;
    
    decimal commissionRate = 0m;
    if (targetAchievement >= 150m)
    {
        commissionRate = 0.08m;
    }
    else if (targetAchievement >= 100m)
    {
        commissionRate = 0.05m;
    }
    else if (targetAchievement >= 50m)
    {
        commissionRate = 0.02m;
    }

    decimal originalCommission = netSales * commissionRate;
    decimal returnRate = 0m;
    if (grossSales > 0m)
    {
        returnRate = (returnedProducts / grossSales) * 100m;
    }
    decimal commissionDeduction = 0m;
    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 0.50m;
    }
    decimal finalCommission = originalCommission - commissionDeduction;
    decimal performanceBonus = 0m;
    if (targetAchievement >= 150m && returnRate <= 5m)
    {
        performanceBonus = 2000m;
    }
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;
    // ========== REPORT ==========
    Console.WriteLine("========================================");
    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("========================================");
    Console.WriteLine($"{"Employee Name",-20} : {employeeName}");
    Console.WriteLine($"{"Basic Salary",-20} : {basicSalary:N2} EGP");
    Console.WriteLine($"{"Gross Sales",-20} : {grossSales:N2} EGP");
    Console.WriteLine($"{"Returned Products",-20} : {returnedProducts:N2} EGP");
    Console.WriteLine($"{"Net Sales",-20} : {netSales:N2} EGP");
    Console.WriteLine($"{"Monthly Target",-20} : {monthlyTarget:N2} EGP");
    Console.WriteLine($"{"Target Achievement",-20} : {targetAchievement:N2}%");
    Console.WriteLine($"{"Return Rate",-20} : {returnRate:N2}%");
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"{"Commission Rate",-20} : {commissionRate * 100:0}%");
    Console.WriteLine($"{"Original Commission",-20} : {originalCommission:N2} EGP");
    Console.WriteLine($"{"Commission Deduction",-20} : {commissionDeduction:N2} EGP");
    Console.WriteLine($"{"Final Commission",-20} : {finalCommission:N2} EGP");
    Console.WriteLine($"{"Performance Bonus",-20} : {performanceBonus:N2} EGP");
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"{"Final Compensation",-20} : {finalCompensation:N2} EGP");
    string performanceStatus = "Needs Improvement";
    if (targetAchievement >= 150m)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100m)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50m)
    {
        performanceStatus = "Below Target";
    }
    Console.WriteLine($"{"Performance Status",-20} : {performanceStatus}");
    Console.WriteLine("========================================");
}
else
{
    Console.WriteLine(errorMessage);
}