using Lab5.Application.DTOs;
using Lab5.Application.Interfaces;
using Lab5.Application.ServicesInterfaces;
using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects;
using Lab5.Domain.ValueObjects.EnumTypes;
using Microsoft.Extensions.Configuration;

namespace Lab5.Application.Services;

public class BankOperationsService : IBankOperationsService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionService _transactionService;
    private readonly IAccountService _accountService;

    public BankOperationsService(
        ISessionRepository sessionRepository,
        IAccountRepository accountRepository,
        ITransactionService transactionService,
        IAccountService accountService,
        IConfiguration configuration)
    {
        _sessionRepository = sessionRepository;
        _accountRepository = accountRepository;
        _transactionService = transactionService;
        _accountService = accountService;
    }

    public async Task<OperationResult<AccountDto>> CreateAccountViaSessionAsync(
        Guid sessionId,
        string pin,
        decimal initialBalance)
    {
        Session? session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session == null || !session.IsActive || session.Type != SessionType.Admin)
            throw new UnauthorizedAccessException("Admin session required");

        string accountNumber = GenerateAccountNumber();

        OperationResult<AccountDto> result = await _accountService.CreateAccountAsync(
            accountNumber,
            pin,
            null);

        if (!result.IsSuccess)
            throw new InvalidOperationException(result.ErrorMessage);

        if (initialBalance > 0 && result.Data != null)
        {
            await _accountService.DepositAsync(
                result.Data.Id,
                new Money(initialBalance, "RUB"));
        }

        if (initialBalance > 0)
        {
            Account? account = await _accountRepository.GetByAccountNumberAsync(accountNumber);
            if (account != null)
            {
                await _accountService.DepositAsync(
                    account.Id,
                    new Money(initialBalance, "RUB"));
            }
        }

        return result;
    }

    public async Task<OperationResult<decimal>> GetBalanceViaSessionAsync(Guid sessionId)
    {
        Session session = await ValidateUserSessionAsync(sessionId);
        Account? account = await _accountRepository.GetByIdAsync(session.AccountId);

        if (account == null)
            throw new KeyNotFoundException("Account not found");

        await _transactionService.CreateTransactionAsync(
            account.Id,
            TransactionType.BalanceCheck,
            new Money(0, account.Balance.Currency),
            account.Balance);

        return OperationResult<decimal>.Success(account.Balance.Amount);
    }

    public async Task<TransactionResult> WithdrawViaSessionAsync(Guid sessionId, decimal amount)
    {
        Session session = await ValidateUserSessionAsync(sessionId);

        Account? account = await _accountRepository.GetByIdAsync(session.AccountId);
        if (account == null)
            throw new KeyNotFoundException("Account not found");

        OperationResult<AccountDto> result = await _accountService.WithdrawAsync(
            account.Id,
            new Money(amount, account.Balance.Currency));

        if (!result.IsSuccess)
            throw new InvalidOperationException(result.ErrorMessage);

        OperationResult<IEnumerable<TransactionDto>> transactions =
            await _transactionService.GetAccountTransactionHistoryAsync(account.Id);
        TransactionDto? lastTransaction = transactions.Data?.LastOrDefault();

        return new TransactionResult(
            lastTransaction?.Id ?? Guid.Empty,
            result.Data?.Balance ?? 0,
            DateTime.UtcNow);
    }

    public async Task<TransactionResult> DepositViaSessionAsync(Guid sessionId, decimal amount)
    {
        Session session = await ValidateUserSessionAsync(sessionId);

        Account? account = await _accountRepository.GetByIdAsync(session.AccountId);
        if (account == null)
            throw new KeyNotFoundException("Account not found");

        OperationResult<AccountDto> result = await _accountService.DepositAsync(
            account.Id,
            new Money(amount, account.Balance.Currency));

        if (!result.IsSuccess)
            throw new InvalidOperationException(result.ErrorMessage);

        OperationResult<IEnumerable<TransactionDto>> transactions =
            await _transactionService.GetAccountTransactionHistoryAsync(account.Id);
        TransactionDto? lastTransaction = transactions.Data?.LastOrDefault();

        return new TransactionResult(
            lastTransaction?.Id ?? Guid.Empty,
            result.Data?.Balance ?? 0,
            DateTime.UtcNow);
    }

    public async Task<OperationResult<IEnumerable<TransactionDto>>> GetHistoryViaSessionAsync(Guid sessionId)
    {
        Session session = await ValidateUserSessionAsync(sessionId);
        return await _transactionService.GetAccountTransactionHistoryAsync(session.AccountId);
    }

    private async Task<Session> ValidateUserSessionAsync(Guid sessionId)
    {
        Session? session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session == null || !session.IsActive || session.Type != SessionType.User)
            throw new UnauthorizedAccessException("Invalid or expired user session");

        if (!session.IsValid())
            throw new UnauthorizedAccessException("Session expired");

        return session;
    }

    private string GenerateAccountNumber()
    {
        return DateTime.Now.ToString("yyyyMMddHHmmss");
    }
}