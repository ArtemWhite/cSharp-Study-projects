using Itmo.ObjectOrientedProgramming.Lab5.Tests.Helpers;
using Lab5.Application.Interfaces;
using Lab5.Application.Services;
using Lab5.Application.ServicesInterfaces;
using Lab5.Domain.Entities;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.Services;

public class BankOperationsServiceTests
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionService _transactionService;
    private readonly IAccountService _accountService;
    private readonly IConfiguration _configuration;
    private readonly BankOperationsService _bankOperationsService;

    public BankOperationsServiceTests()
    {
        _sessionRepository = Substitute.For<ISessionRepository>();
        _accountRepository = Substitute.For<IAccountRepository>();
        _transactionService = Substitute.For<ITransactionService>();
        _accountService = Substitute.For<IAccountService>();
        _configuration = Substitute.For<IConfiguration>();

        _bankOperationsService = new BankOperationsService(
            _sessionRepository,
            _accountRepository,
            _transactionService,
            _accountService,
            _configuration);
    }

    [Fact]
    public async Task WithdrawViaSession_WithInvalidSession_ShouldThrow()
    {
        var sessionId = Guid.NewGuid();

        _sessionRepository.GetByIdAsync(sessionId).Returns((Session?)null);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _bankOperationsService.WithdrawViaSessionAsync(sessionId, 100m));
    }

    [Fact]
    public async Task WithdrawViaSession_WithExpiredSession_ShouldThrow()
    {
        var sessionId = Guid.NewGuid();
        Session session = TestDataBuilder.CreateUserSession(Guid.NewGuid(), isActive: false);

        _sessionRepository.GetByIdAsync(sessionId).Returns(session);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _bankOperationsService.WithdrawViaSessionAsync(sessionId, 100m));
    }

    [Fact]
    public async Task WithdrawViaSession_WithAdminSession_ShouldThrow()
    {
        var sessionId = Guid.NewGuid();
        Session session = TestDataBuilder.CreateAdminSession();

        _sessionRepository.GetByIdAsync(sessionId).Returns(session);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _bankOperationsService.WithdrawViaSessionAsync(sessionId, 100m));
    }

    [Fact]
    public async Task DepositViaSession_WithInvalidSession_ShouldThrow()
    {
        var sessionId = Guid.NewGuid();

        _sessionRepository.GetByIdAsync(sessionId).Returns((Session?)null);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _bankOperationsService.DepositViaSessionAsync(sessionId, 100m));
    }

    [Fact]
    public async Task GetBalanceViaSession_WithValidSession_ShouldReturnCorrectBalance()
    {
        var sessionId = Guid.NewGuid();
        Account account = TestDataBuilder.CreateAccount(balance: 1234.56m);
        Session session = TestDataBuilder.CreateUserSession(account.Id);

        _sessionRepository.GetByIdAsync(sessionId).Returns(session);
        _accountRepository.GetByIdAsync(account.Id).Returns(account);

        OperationResult<decimal> result = await _bankOperationsService.GetBalanceViaSessionAsync(sessionId);

        Assert.True(result.IsSuccess);
        Assert.Equal(1234.56m, result.Data);
    }

    [Fact]
    public async Task GetBalanceViaSession_WithNonExistentAccount_ShouldThrow()
    {
        var sessionId = Guid.NewGuid();
        var accountId = Guid.NewGuid();
        Session session = TestDataBuilder.CreateUserSession(accountId);

        _sessionRepository.GetByIdAsync(sessionId).Returns(session);
        _accountRepository.GetByIdAsync(accountId).Returns((Account?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _bankOperationsService.GetBalanceViaSessionAsync(sessionId));
    }
}