using Itmo.ObjectOrientedProgramming.Lab5.Tests.Helpers;
using Lab5.Application.DTOs;
using Lab5.Application.Interfaces;
using Lab5.Application.Services;
using Lab5.Application.ServicesInterfaces;
using Lab5.Domain.Abstractions.Strategies;
using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects;
using Lab5.Domain.ValueObjects.Interfaces;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.Services;

public class AccountServiceTests
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionService _transactionService;
    private readonly IPinHasher _pinHasher;
    private readonly IPinValidationStrategy _pinValidationStrategy;
    private readonly AccountService _accountService;

    public AccountServiceTests()
    {
        _accountRepository = Substitute.For<IAccountRepository>();
        _transactionService = Substitute.For<ITransactionService>();
        _pinHasher = Substitute.For<IPinHasher>();
        _pinValidationStrategy = Substitute.For<IPinValidationStrategy>();

        _pinHasher.Hash(Arg.Any<string>()).Returns("hashed_pin");
        _pinHasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(true);

        var validationResult = new ValidationResult(true);
        _pinValidationStrategy.Validate(Arg.Any<string>()).Returns(validationResult);

        _accountService = new AccountService(
            _accountRepository,
            _transactionService,
            _pinHasher,
            _pinValidationStrategy);
    }

    [Fact]
    public async Task Deposit_WithPositiveAmount_ShouldUpdateBalanceCorrectly()
    {
        Account account = TestDataBuilder.CreateAccount(balance: 1000m);
        var depositAmount = new Money(500m, "RUB");
        decimal expectedBalance = 1500m;

        _accountRepository.GetByIdAsync(account.Id)
            .Returns(Task.FromResult<Account?>(account));

        _accountRepository.UpdateAsync(Arg.Any<Account>())
            .Returns(Task.CompletedTask);

        OperationResult<AccountDto> result =
            await _accountService.DepositAsync(account.Id, depositAmount);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedBalance, result.Data?.Balance);

        await _accountRepository.Received(1)
            .UpdateAsync(
                Arg.Is<Account>(a =>
                    a.Id == account.Id &&
                    Math.Abs(a.Balance.Amount - expectedBalance) < 0.01m));
    }

    [Fact]
    public async Task Deposit_WithZeroAmount_ShouldReturnFailure()
    {
        Account account = TestDataBuilder.CreateAccount();
        var zeroAmount = new Money(0m, "RUB");

        _accountRepository.GetByIdAsync(account.Id)
            .Returns(Task.FromResult<Account?>(account));

        OperationResult<AccountDto> result = await _accountService.DepositAsync(account.Id, zeroAmount);

        Assert.False(result.IsSuccess);
        Assert.Contains("Amount must be positive", result.ErrorMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Deposit_WithCurrencyMismatch_ShouldReturnFailure()
    {
        Account account = TestDataBuilder.CreateAccount(balance: 1000m);
        var usdAmount = new Money(500m, "USD");

        _accountRepository.GetByIdAsync(account.Id)
            .Returns(Task.FromResult<Account?>(account));

        OperationResult<AccountDto> result = await _accountService.DepositAsync(account.Id, usdAmount);

        Assert.False(result.IsSuccess);
        Assert.Contains("Currency mismatch", result.ErrorMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Withdraw_WithSufficientBalance_ShouldUpdateBalanceCorrectly()
    {
        Account account = TestDataBuilder.CreateAccount(balance: 1000m);
        var withdrawAmount = new Money(300m, "RUB");
        decimal expectedBalance = 700m;

        _accountRepository.GetByIdAsync(account.Id)
            .Returns(Task.FromResult<Account?>(account));

        _accountRepository.UpdateAsync(Arg.Any<Account>())
            .Returns(Task.CompletedTask);

        OperationResult<AccountDto> result =
            await _accountService.WithdrawAsync(account.Id, withdrawAmount);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedBalance, result.Data?.Balance);

        await _accountRepository.Received(1)
            .UpdateAsync(
                Arg.Is<Account>(a =>
                    a.Id == account.Id &&
                    Math.Abs(a.Balance.Amount - expectedBalance) < 0.01m));
    }

    [Fact]
    public async Task Withdraw_WithInsufficientBalance_ShouldReturnFailure()
    {
        Account account = TestDataBuilder.CreateAccount(balance: 100m);
        var withdrawAmount = new Money(500m, "RUB");

        _accountRepository.GetByIdAsync(account.Id)
            .Returns(Task.FromResult<Account?>(account));

        OperationResult<AccountDto> result =
            await _accountService.WithdrawAsync(account.Id, withdrawAmount);

        Assert.False(result.IsSuccess);
        Assert.Contains("Insufficient funds", result.ErrorMessage, StringComparison.Ordinal);

        await _accountRepository.DidNotReceive().UpdateAsync(Arg.Any<Account>());
    }

    [Fact]
    public async Task Withdraw_WithExactBalance_ShouldSucceed()
    {
        decimal initialBalance = 500m;
        Account account = TestDataBuilder.CreateAccount(balance: initialBalance);
        var withdrawAmount = new Money(initialBalance, "RUB");
        decimal expectedBalance = 0m;

        _accountRepository.GetByIdAsync(account.Id)
            .Returns(Task.FromResult<Account?>(account));

        _accountRepository.UpdateAsync(Arg.Any<Account>())
            .Returns(Task.CompletedTask);

        OperationResult<AccountDto> result =
            await _accountService.WithdrawAsync(account.Id, withdrawAmount);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedBalance, result.Data?.Balance);
    }

    [Fact]
    public async Task Withdraw_WithZeroAmount_ShouldReturnFailure()
    {
        Account account = TestDataBuilder.CreateAccount();
        var zeroAmount = new Money(0m, "RUB");

        _accountRepository.GetByIdAsync(account.Id)
            .Returns(Task.FromResult<Account?>(account));

        OperationResult<AccountDto> result =
            await _accountService.WithdrawAsync(account.Id, zeroAmount);

        Assert.False(result.IsSuccess);
        Assert.Contains("Amount must be positive", result.ErrorMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Withdraw_WithCurrencyMismatch_ShouldReturnFailure()
    {
        Account account = TestDataBuilder.CreateAccount(balance: 1000m);
        var usdAmount = new Money(300m, "USD");

        _accountRepository.GetByIdAsync(account.Id)
            .Returns(Task.FromResult<Account?>(account));

        OperationResult<AccountDto> result = await _accountService.WithdrawAsync(account.Id, usdAmount);

        Assert.False(result.IsSuccess);
        Assert.Contains("Currency mismatch", result.ErrorMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetBalance_ShouldReturnCorrectBalance()
    {
        decimal expectedBalance = 1234.56m;
        Account account = TestDataBuilder.CreateAccount(balance: expectedBalance);

        _accountRepository.GetByIdAsync(account.Id)
            .Returns(Task.FromResult<Account?>(account));

        OperationResult<BalanceDto> result = await _accountService.GetBalanceAsync(account.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedBalance, result.Data?.Amount);
        Assert.Equal("RUB", result.Data?.Currency);
    }

    [Fact]
    public async Task GetBalance_ForNonExistentAccount_ShouldReturnFailure()
    {
        var nonExistentAccountId = Guid.NewGuid();

        _accountRepository.GetByIdAsync(nonExistentAccountId)
            .Returns(Task.FromResult<Account?>(null));

        OperationResult<BalanceDto> result =
            await _accountService.GetBalanceAsync(nonExistentAccountId);

        Assert.False(result.IsSuccess);
        Assert.Contains("Account not found", result.ErrorMessage, StringComparison.Ordinal);
    }
}