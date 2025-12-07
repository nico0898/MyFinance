using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enum;
using MediatR;

namespace Application.Features.Transactions.Commands
{
        public record CreateExpenseCommand(
        DateTime Date,
        decimal Amount,
        CategoryType Category,
        bool IsFixed,
        string? Description,
        string? DebtName,
        int? InstallmentNumber,
        int? InstallmentsTotal
    ) : IRequest<int>;
    
    public class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, int>
    {
        private readonly ITransactionRepository _writeRepository;

        public CreateExpenseCommandHandler(ITransactionRepository writeRepository)
        {
            _writeRepository = writeRepository;
        }

        public async Task<int> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
        {
            var transaction = Transaction.CreateExpense(
                request.Date,
                request.Amount,
                request.Category,
                request.IsFixed,
                request.Description,
                request.DebtName,
                request.InstallmentNumber,
                request.InstallmentsTotal
            );

            await _writeRepository.AddAsync(transaction, cancellationToken);
            await _writeRepository.SaveChangesAsync(cancellationToken);

            return transaction.Id;
        }
    }

}