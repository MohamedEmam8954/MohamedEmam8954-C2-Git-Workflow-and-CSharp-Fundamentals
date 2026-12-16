
namespace SalesCommission
{
    internal class Program
    {
        static void Main(string[] args)
        {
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


            // ========== CALCULATIONS ==========

            if (isValid)
            {
                decimal netSales = grossSales - returnedProducts;

                decimal achievementPercentage = (netSales / monthlyTarget) * 100;

                decimal commissionRate;

                if (achievementPercentage < 50)
                {
                    commissionRate = 0m;
                }
                else if (achievementPercentage < 100)
                {
                    commissionRate = 0.02m;
                }
                else if (achievementPercentage < 150)
                {
                    commissionRate = 0.05m;
                }
                else
                {
                    commissionRate = 0.08m;
                }

                string performanceStatus;

                if (achievementPercentage >= 150)
                {
                    performanceStatus = "Outstanding";
                }
                else if (achievementPercentage >= 100)
                {
                    performanceStatus = "Target Achieved";
                }
                else if (achievementPercentage >= 50)
                {
                    performanceStatus = "Below Target";
                }
                else
                {
                    performanceStatus = "Needs Improvement";
                }

                decimal originalCommission = netSales * commissionRate;

                decimal returnRate;

                if (grossSales == 0)
                {
                    returnRate = 0m;
                }
                else
                {
                    returnRate = (returnedProducts / grossSales) * 100;
                }

                decimal commissionDeduction;

                if (returnRate > 10)
                {
                    commissionDeduction = originalCommission * 0.50m;
                }
                else
                {
                    commissionDeduction = 0m;
                }

                decimal finalCommission = originalCommission - commissionDeduction;

                decimal bonus = 0m;

                if (achievementPercentage >= 150 && returnRate <= 5)
                {
                    bonus = 2000m;
                }

                // Final Compensation

                decimal finalCompensation = basicSalary + finalCommission + bonus;


                // ========== REPORT ==========

                Console.WriteLine("========== MONTHLY SALES COMPENSATION REPORT ==========");

                Console.WriteLine($"Employee Name: {employeeName}");
                Console.WriteLine($"Basic Salary: {basicSalary:N2} EGP");

                Console.WriteLine("--------------------------------------------------");

                Console.WriteLine($"Gross Sales: {grossSales:N2} EGP");
                Console.WriteLine($"Returned Products: {returnedProducts:N2} EGP");
                Console.WriteLine($"Net Sales: {netSales:N2} EGP");
                Console.WriteLine($"Monthly Target: {monthlyTarget:N2} EGP");
                Console.WriteLine($"Achievement: {achievementPercentage:N2}%");
                Console.WriteLine($"Return Rate: {returnRate:N2}%");

                Console.WriteLine("--------------------------------------------------");

                Console.WriteLine($"Commission Rate: {commissionRate:P0}");
                Console.WriteLine($"Original Commission: {originalCommission:N2} EGP");
                Console.WriteLine($"Commission Deduction: {commissionDeduction:N2} EGP");
                Console.WriteLine($"Final Commission: {finalCommission:N2} EGP");
                Console.WriteLine($"Performance Bonus: {bonus:N2} EGP");

                Console.WriteLine("--------------------------------------------------");

                Console.WriteLine($"Final Compensation: {finalCompensation:N2} EGP");
                Console.WriteLine($"Performance Status: {performanceStatus}");

                Console.WriteLine("==================================================");
            }
            else
            {
                Console.WriteLine(errorMessage);
            }
        }
    }
}
