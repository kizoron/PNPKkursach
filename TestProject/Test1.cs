using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace TestProject
{
    public static class SalaryCalculator
    {
        public static int CalculateExperience(DateTime hireDate, DateTime today)
        {
            int experience = today.Year - hireDate.Year;

            if (hireDate.Date > today.AddYears(-experience))
                experience--;

            return experience;
        }

        public static decimal CalculateBonus(decimal salary, int experience)
        {
            if (experience < 3)
                return 0;

            if (experience <= 5)
                return salary * 0.2m;

            if (experience <= 10)
                return salary * 0.4m;

            return salary * 0.5m;
        }
    }

    [TestClass]
    public class SalaryCalculatorTests
    {
        [TestMethod]
        public void CalculateBonus_ForThreeYears_ReturnsTwentyPercent()
        {
            decimal result = SalaryCalculator.CalculateBonus(1000m, 3);
            Assert.AreEqual(200m, result);
        }

        [TestMethod]
        public void CalculateBonus_ForElevenYears_ReturnsFiftyPercent()
        {
            decimal result = SalaryCalculator.CalculateBonus(1000m, 11);
            Assert.AreEqual(500m, result);
        }

        [TestMethod]
        public void CalculateExperience_ReturnsThreeYears()
        {
            DateTime hireDate = new DateTime(2022, 12, 23);
            DateTime today = new DateTime(2025, 12, 23);

            int result = SalaryCalculator.CalculateExperience(hireDate, today);
            Assert.AreEqual(3, result);
        }
    }
}