using Lab5.Application.ServicesInterfaces;
using Lab5.WebApi.Models.Requests;
using Lab5.WebApi.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionController : ControllerBase
{
    private readonly IBankOperationsService _bankOperationsService;

    public TransactionController(IBankOperationsService bankOperationsService)
    {
        _bankOperationsService = bankOperationsService;
    }

    [HttpPost("withdraw")]
    public async Task<IActionResult> Withdraw(
        [FromHeader(Name = "X-Session-Id")] Guid sessionId,
        [FromBody] WithdrawRequest request)
    {
        try
        {
            TransactionResult result = await _bankOperationsService.WithdrawViaSessionAsync(sessionId, request.Amount);

            return Ok(new
            {
                Message = "Withdrawal successful",
                request.Amount,
                result.NewBalance,
                result.OperationId
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ErrorResponse { Error = "Unauthorized", Message = ex.Message });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("insufficient"))
        {
            return BadRequest(new ErrorResponse { Error = "BadRequest", Message = "Insufficient funds" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse { Error = "NotFound", Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse { Error = "BadRequest", Message = ex.Message });
        }
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit(
        [FromHeader(Name = "X-Session-Id")] Guid sessionId,
        [FromBody] DepositRequest request)
    {
        try
        {
            TransactionResult result = await _bankOperationsService.DepositViaSessionAsync(sessionId, request.Amount);

            return Ok(new
            {
                Message = "Deposit successful",
                request.Amount,
                result.NewBalance,
                result.OperationId
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ErrorResponse { Error = "Unauthorized", Message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse { Error = "NotFound", Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse { Error = "BadRequest", Message = ex.Message });
        }
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetOperationHistory([FromHeader(Name = "X-Session-Id")] Guid sessionId)
    {
        try
        {
            OperationResult<IEnumerable<Application.DTOs.TransactionDto>> result =
                await _bankOperationsService.GetHistoryViaSessionAsync(sessionId);

            if (!result.IsSuccess)
                return BadRequest(new { Error = result.ErrorMessage });

            IEnumerable<OperationResponse>? response = result.Data?.Select(op => new OperationResponse
            {
                OperationId = op.Id,
                AccountNumber = op.AccountId.ToString(),
                OperationType = op.Type.ToString(),
                Amount = op.Amount,
                Timestamp = op.Timestamp,
                BalanceAfter = op.BalanceAfter
            });

            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ErrorResponse { Error = "Unauthorized", Message = ex.Message });
        }
    }
}