using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Enum;

namespace Domain.Entities
{
    public class Transaction
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }              // Fecha del movimiento
        public decimal Amount { get; set; }             // Monto (positivo)
        public TransactionType TransactionType { get; set; } // Income / Expense
        public CategoryType CategoryType { get; set; } // Ej: "Sueldo", "Alquiler"

        public bool IsFixed { get; set; }               // Gasto fijo mensual / ingreso fijo
        public string? Description { get; set; }        // Texto libre

        // Opcional para deudas/cuotas
        public string? DebtName { get; set; }           // Ej: "Tarjeta Visa", "Préstamo"
        public int? InstallmentNumber { get; set; }     // N° de cuota actual
        public int? InstallmentsTotal { get; set; }     // Total de cuotas

        private Transaction() { } // EF

        private Transaction(
            DateTime date,
            decimal amount,
            TransactionType type,
            CategoryType category,
            bool isFixed,
            string? description,
            string? debtName,
            int? installmentNumber,
            int? installmentsTotal)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

            Date = date;
            Amount = amount;
            TransactionType = type;
            CategoryType = category;
            IsFixed = isFixed;
            Description = description;
            DebtName = debtName;
            InstallmentNumber = installmentNumber;
            InstallmentsTotal = installmentsTotal;
        }

        public static Transaction CreateIncome(
            DateTime date,
            decimal amount,
            CategoryType category,
            bool isFixed,
            string? description)
            => new(date, amount, TransactionType.Income, category,
                isFixed, description, null, null, null);

        public static Transaction CreateExpense(
            DateTime date,
            decimal amount,
            CategoryType category,
            bool isFixed,
            string? description,
            string? debtName,
            int? installmentNumber,
            int? installmentsTotal)
            => new(date, amount, TransactionType.Expense, category, isFixed,
                description, debtName, installmentNumber, installmentsTotal);
    }
}