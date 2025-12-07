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
    public record CreateIncomeCommand(
        DateTime Date,
        decimal Amount,
        CategoryType Category,
        bool IsFixed,
        string? Description
    ) : IRequest<int>;

    public class CreateIncomeCommandHandler : IRequestHandler<CreateIncomeCommand, int>
    {
        private readonly ITransactionRepository _writeRepository;

        public CreateIncomeCommandHandler(ITransactionRepository writeRepository)
        {
            _writeRepository = writeRepository;
        }

        public async Task<int> Handle(CreateIncomeCommand request, CancellationToken cancellationToken)
        {
            var transaction = Transaction.CreateIncome(
                request.Date,
                request.Amount,
                request.Category,
                request.IsFixed,
                request.Description
            );

            await _writeRepository.AddAsync(transaction, cancellationToken);
            await _writeRepository.SaveChangesAsync(cancellationToken);

            return transaction.Id;
        }
    }
}