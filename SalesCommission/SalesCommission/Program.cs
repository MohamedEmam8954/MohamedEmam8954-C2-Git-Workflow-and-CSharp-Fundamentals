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

                decimal originalCommission = netSales * commissionRate;



                // ========== REPORT ==========

                Console.WriteLine($"Employee Name: {employeeName}");
                Console.WriteLine($"Net Sales: {netSales:N2} EGP");
            }
            else
            {
                Console.WriteLine(errorMessage);
            }

        }
    }
}
