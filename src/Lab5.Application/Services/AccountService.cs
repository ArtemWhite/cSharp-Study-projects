using Lab5.Application.DTOs;
using Lab5.Application.Interfaces;
using Lab5.Application.ServicesInterfaces;
using Lab5.Domain.Abstractions.Strategies;
using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects;
using Lab5.Domain.ValueObjects.EnumTypes;
using Lab5.Domain.ValueObjects.Interfaces;

namespace Lab5.Application.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionService _transactionService;
    private readonly IPinHasher _pinHasher;
    private readonly IPinValidationStrategy _pinValidationStrategy;

    public AccountService(
        IAccountRepository accountRepository,
        ITransactionService transactionService,
        IPinHasher pinHasher,
        IPinValidationStrategy pinValidationStrategy)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _transactionService = transactionService ?? throw new ArgumentNullException(nameof(transactionService));
        _pinHasher = pinHasher ?? throw new ArgumentNullException(nameof(pinHasher));
        _pinValidationStrategy =
            pinValidationStrategy ?? throw new ArgumentNullException(nameof(pinValidationStrategy));
    }

    public async Task<OperationResult<AccountDto>> CreateAccountAsync(
        string accountNumber,
        string pin,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        ValidationResult validationResult = _pinValidationStrategy.Validate(pin);
        if (!validationResult.IsValid)
        {
            return OperationResult<AccountDto>.Failure(validationResult.ErrorMessage ?? "Invalid PIN");
        }

        Account? existingAccount = await _accountRepository.GetByAccountNumberAsync(accountNumber, cancellationToken)
            .ConfigureAwait(false);
        if (existingAccount != null)
        {
            return OperationResult<AccountDto>.Failure($"Account with number {accountNumber} already exists");
        }

        var accountNumberObj = AccountNumber.Create(accountNumber);
        string pinHash = _pinHasher.Hash(pin);
        var accountId = Guid.NewGuid();
        var initialBalance = new Money(0, "RUB");

        var account = Account.Create(accountId, accountNumberObj, pinHash, initialBalance, userId);
        await _accountRepository.AddAsync(account, cancellationToken).ConfigureAwait(false);

        await _transactionService.CreateTransactionAsync(
            accountId,
            TransactionType.AccountCreation,
            new Money(0, "RUB"),
            initialBalance,
            $"Account created with number: {accountNumber}",
            cancellationToken).ConfigureAwait(false);

        var accountDto = AccountDto.FromEntity(account);
        return OperationResult<AccountDto>.Success(accountDto);
    }

    public async Task<OperationResult<AccountDto>> DepositAsync(
        Guid accountId,
        Money amount,
        CancellationToken cancellationToken = default)
    {
        Account? account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
        if (account == null)
        {
            return OperationResult<AccountDto>.Failure("Account not found");
        }

        if (amount.Amount <= 0)
        {
            return OperationResult<AccountDto>.Failure("Amount must be positive");
        }

        if (account.Balance.Currency != amount.Currency)
        {
            return OperationResult<AccountDto>.Failure(
                $"Currency mismatch. Account: {account.Balance.Currency}, Deposit: {amount.Currency}");
        }

        Money newBalance = account.Balance.Add(amount);
        Account updatedAccount = account.WithBalance(newBalance);

        await _accountRepository.UpdateAsync(updatedAccount, cancellationToken);

        await _transactionService.CreateTransactionAsync(
            accountId,
            TransactionType.Deposit,
            amount,
            newBalance,
            cancellationToken: cancellationToken);

        var accountDto = AccountDto.FromEntity(updatedAccount);
        return OperationResult<AccountDto>.Success(accountDto);
    }

    public async Task<OperationResult<AccountDto>> WithdrawAsync(
        Guid accountId,
        Money amount,
        CancellationToken cancellationToken = default)
    {
        Account? account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
        if (account == null)
        {
            return OperationResult<AccountDto>.Failure("Account not found");
        }

        if (amount.Amount <= 0)
        {
            return OperationResult<AccountDto>.Failure("Amount must be positive");
        }

        if (account.Balance.Currency != amount.Currency)
        {
            return OperationResult<AccountDto>.Failure(
                $"Currency mismatch. Account: {account.Balance.Currency}, Withdrawal: {amount.Currency}");
        }

        if (account.Balance.IsLessThan(amount))
        {
            return OperationResult<AccountDto>.Failure("Insufficient funds");
        }

        Money newBalance = account.Balance.Subtract(amount);
        Account updatedAccount = account.WithBalance(newBalance);

        await _accountRepository.UpdateAsync(updatedAccount, cancellationToken);

        await _transactionService.CreateTransactionAsync(
            accountId,
            TransactionType.Withdrawal,
            amount,
            newBalance,
            cancellationToken: cancellationToken);

        var accountDto = AccountDto.FromEntity(updatedAccount);
        return OperationResult<AccountDto>.Success(accountDto);
    }

    public async Task<OperationResult<BalanceDto>> GetBalanceAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        Account? account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
        if (account == null)
        {
            return OperationResult<BalanceDto>.Failure("Account not found");
        }

        await _transactionService.CreateTransactionAsync(
            accountId,
            TransactionType.BalanceCheck,
            new Money(0, account.Balance.Currency),
            account.Balance,
            cancellationToken: cancellationToken);

        var balanceDto = BalanceDto.FromMoney(account.Balance);
        return OperationResult<BalanceDto>.Success(balanceDto);
    }

    public async Task<OperationResult<AccountDto>> ChangePinAsync(
        Guid accountId,
        string oldPin,
        string newPin,
        CancellationToken cancellationToken = default)
    {
        Account? account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
        if (account == null)
        {
            return OperationResult<AccountDto>.Failure("Account not found");
        }

        if (!_pinHasher.Verify(oldPin, account.PinHash))
        {
            return OperationResult<AccountDto>.Failure("Old PIN is incorrect");
        }

        ValidationResult validationResult = _pinValidationStrategy.Validate(newPin);
        if (!validationResult.IsValid)
        {
            return OperationResult<AccountDto>.Failure(validationResult.ErrorMessage ?? "Invalid new PIN");
        }

        if (oldPin == newPin)
        {
            return OperationResult<AccountDto>.Failure("New PIN must be different from old PIN");
        }

        string newPinHash = _pinHasher.Hash(newPin);
        Account updatedAccount = account.WithPinHash(newPinHash);

        await _accountRepository.UpdateAsync(updatedAccount, cancellationToken);

        await _transactionService.CreateTransactionAsync(
            accountId,
            TransactionType.PinChange,
            new Money(0, account.Balance.Currency),
            account.Balance,
            "PIN changed successfully",
            cancellationToken);

        var accountDto = AccountDto.FromEntity(updatedAccount);
        return OperationResult<AccountDto>.Success(accountDto);
    }

    public async Task<OperationResult<bool>> VerifyPinAsync(
        Guid accountId,
        string pin,
        CancellationToken cancellationToken = default)
    {
        Account? account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
        if (account == null)
        {
            return OperationResult<bool>.Failure("Account not found");
        }

        bool isValid = _pinHasher.Verify(pin, account.PinHash);

        await _transactionService.CreateTransactionAsync(
            accountId,
            TransactionType.PinVerification,
            new Money(0, account.Balance.Currency),
            account.Balance,
            isValid ? "PIN verification successful" : "PIN verification failed",
            cancellationToken);

        return OperationResult<bool>.Success(isValid);
    }
}