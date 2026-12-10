using System;

namespace Core.Models
{
    public class AvailableAmount
    {
        // ---------- PROPERTIES ----------
        public int AvailableAmountId { get; }
        public int CustomerId { get; }

        // Indkomster
        public decimal Salary { get; set; }
        public decimal RentalIncome { get; set; }
        public decimal ChildBenefit { get; set; }

        // Faste udgifter
        public decimal HousingExpense { get; set; }
        public decimal LoanAndRepayment { get; set; }
        public decimal InsuranceAndSubscriptions { get; set; }

        public DateTime AvailableAmountUpdatedDate { get; set; }

        // ---------- CONSTRUCTOR ----------
        public AvailableAmount(int availableAmountId, int customerId,
                               decimal salary, decimal rentalIncome, decimal childBenefit,
                               decimal housingExpense, decimal loanAndRepayment, decimal insuranceAndSubscriptions,
                               DateTime availableAmountUpdatedDate)
        {
            AvailableAmountId = availableAmountId;
            CustomerId = customerId;
            Salary = salary;
            RentalIncome = rentalIncome;
            ChildBenefit = childBenefit;
            HousingExpense = housingExpense;
            LoanAndRepayment = loanAndRepayment;
            InsuranceAndSubscriptions = insuranceAndSubscriptions;
            AvailableAmountUpdatedDate = availableAmountUpdatedDate;
        }

        // ---------- METODER ----------
        public decimal CalculateTotalIncome()
        {
            return Salary + RentalIncome + ChildBenefit;
        }

        public decimal CalculateTotalExpenses()
        {
            return HousingExpense + LoanAndRepayment + InsuranceAndSubscriptions;
        }

        public decimal CalculateAvailableAmount()
        {
            return CalculateTotalIncome() - CalculateTotalExpenses();
        }
    }
}