using Lab5.Application.DTOs;
using Lab5.Application.Interfaces;
using Lab5.Application.ServicesInterfaces;
using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects;
using Lab5.Domain.ValueObjects.EnumTypes;

namespace Lab5.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository)
    {
        _transactionRepository =
            transactionRepository ?? throw new ArgumentNullException(nameof(transactionRepository));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
    }

    public async Task<OperationResult<TransactionDto>> GetTransactionByIdAsync(
        Guid transactionId,
        Guid? sessionAccountId = null,
        CancellationToken cancellationToken = default)
    {
        Transaction? transaction = await _transactionRepository.GetByIdAsync(transactionId, cancellationToken);
        if (transaction == null)
        {
            return OperationResult<TransactionDto>.Failure("Transaction not found");
        }

        if (sessionAccountId.HasValue && transaction.AccountId != sessionAccountId.Value)
        {
            return OperationResult<TransactionDto>.Failure("Access denied to this transaction");
        }

        var transactionDto = TransactionDto.FromEntity(transaction);
        return OperationResult<TransactionDto>.Success(transactionDto);
    }

    public async Task<OperationResult<IEnumerable<TransactionDto>>> GetAccountTransactionHistoryAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        bool accountExists = await _accountRepository.ExistsAsync(accountId, cancellationToken);
        if (!accountExists)
        {
            return OperationResult<IEnumerable<TransactionDto>>.Failure("Account not found");
        }

        IEnumerable<Transaction> transactions =
            await _transactionRepository.GetByAccountIdAsync(accountId, cancellationToken);

        IEnumerable<TransactionDto> transactionDtos = transactions.Select(TransactionDto.FromEntity);
        return OperationResult<IEnumerable<TransactionDto>>.Success(transactionDtos);
    }

    public async Task<OperationResult<IEnumerable<TransactionDto>>> GetAccountTransactionHistoryAsync(
        Guid accountId,
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default)
    {
        bool accountExists = await _accountRepository.ExistsAsync(accountId, cancellationToken);
        if (!accountExists)
        {
            return OperationResult<IEnumerable<TransactionDto>>.Failure("Account not found");
        }

        if (fromDate > toDate)
        {
            return OperationResult<IEnumerable<TransactionDto>>.Failure(
                "Invalid date range: 'from' cannot be after 'to'");
        }

        IEnumerable<Transaction> transactions =
            await _transactionRepository.GetByAccountIdAsync(accountId, fromDate, toDate, cancellationToken);

        IEnumerable<TransactionDto> transactionDtos = transactions.Select(TransactionDto.FromEntity);
        return OperationResult<IEnumerable<TransactionDto>>.Success(transactionDtos);
    }

    public async Task<OperationResult<IEnumerable<TransactionDto>>> GetTransactionsByTypeAsync(
        Guid accountId,
        TransactionType type,
        CancellationToken cancellationToken = default)
    {
        bool accountExists = await _accountRepository.ExistsAsync(accountId, cancellationToken);
        if (!accountExists)
        {
            return OperationResult<IEnumerable<TransactionDto>>.Failure("Account not found");
        }

        IEnumerable<Transaction> transactions =
            await _transactionRepository.GetByAccountIdAndTypeAsync(accountId, type, cancellationToken);

        IEnumerable<TransactionDto> transactionDtos = transactions.Select(TransactionDto.FromEntity);
        return OperationResult<IEnumerable<TransactionDto>>.Success(transactionDtos);
    }

    public async Task<OperationResult<int>> GetTransactionCountAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        bool accountExists = await _accountRepository.ExistsAsync(accountId, cancellationToken);
        if (!accountExists)
        {
            return OperationResult<int>.Failure("Account not found");
        }

        int count = await _transactionRepository.GetCountByAccountIdAsync(accountId, cancellationToken);
        return OperationResult<int>.Success(count);
    }

    public async Task<OperationResult<IEnumerable<TransactionDto>>> SearchTransactionsAsync(
        Guid accountId,
        string searchTerm,
        CancellationToken cancellationToken = default)
    {
        bool accountExists = await _accountRepository.ExistsAsync(accountId, cancellationToken);
        if (!accountExists)
        {
            return OperationResult<IEnumerable<TransactionDto>>.Failure("Account not found");
        }

        IEnumerable<Transaction> allTransactions =
            await _transactionRepository.GetByAccountIdAsync(accountId, cancellationToken);

        string searchTermLower = searchTerm.ToLowerInvariant();
        var filteredTransactions = allTransactions
            .Where(t =>
                t.Description.Contains(searchTermLower, StringComparison.OrdinalIgnoreCase) ||
                t.Amount.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                t.Type.ToString().Contains(searchTermLower, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(t => t.Timestamp)
            .ToList();

        IEnumerable<TransactionDto> transactionDtos = filteredTransactions.Select(TransactionDto.FromEntity);
        return OperationResult<IEnumerable<TransactionDto>>.Success(transactionDtos);
    }

    public async Task<Transaction> CreateTransactionAsync(
        Guid accountId,
        TransactionType type,
        Money amount,
        Money balanceAfter,
        string? customDescription = null,
        CancellationToken cancellationToken = default)
    {
        Transaction transaction = type switch
        {
            TransactionType.Deposit => Transaction.CreateDeposit(accountId, amount, balanceAfter),
            TransactionType.Withdrawal => Transaction.CreateWithdrawal(accountId, amount, balanceAfter),
            TransactionType.BalanceCheck => Transaction.CreateBalanceCheck(accountId, balanceAfter),
            TransactionType.AccountCreation => Transaction.CreateAccountCreation(accountId, balanceAfter),
            TransactionType.PinChange => Transaction.CreatePinChange(accountId, balanceAfter),
            TransactionType.PinVerification => Transaction.CreatePinVerification(accountId, balanceAfter),
            TransactionType.SessionCreated => Transaction.CreateSessionCreated(accountId, balanceAfter),
            TransactionType.AdminSessionCreated => Transaction.CreateAdminSessionCreated(accountId, balanceAfter),
            TransactionType.SessionTerminated => Transaction.CreateSessionTerminated(accountId, balanceAfter),
            TransactionType.TransferIn => throw new NotImplementedException("Transfers are not implemented"),
            TransactionType.TransferOut => throw new NotImplementedException("Transfers are not implemented"),
            _ => throw new ArgumentException($"Unsupported transaction type: {type}", nameof(type)),
        };

        if (!string.IsNullOrWhiteSpace(customDescription))
        {
            transaction = Transaction.FromPersistence(
                transaction.Id,
                transaction.AccountId,
                transaction.Type,
                transaction.Amount,
                transaction.BalanceAfter,
                customDescription,
                transaction.Timestamp);
        }

        await _transactionRepository.AddAsync(transaction, cancellationToken);
        return transaction;
    }
}