using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Features.Transactions.DTOs
{
    public class MonthlySummaryVm
    {
        public int Year { get; init; }
        public int Month { get; init; }

        public decimal TotalIncome { get; init; }
        public decimal TotalExpenses { get; init; }
        public decimal Balance => TotalIncome - TotalExpenses;
    }
}