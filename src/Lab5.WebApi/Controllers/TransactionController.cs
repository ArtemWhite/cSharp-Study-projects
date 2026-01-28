using Lab5.Application.ServicesInterfaces;
using Lab5.WebApi.Attributes;
using Lab5.WebApi.Models.Requests;
using Lab5.WebApi.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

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
        [GuidFromHeader("X-Session-Id")] Guid sessionId,
        [FromBody] WithdrawRequest request)
    {
        try
        {
            if (request.Amount <= 0)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Amount must be greater than 0",
                });
            }

            TransactionResult result = await _bankOperationsService.WithdrawViaSessionAsync(sessionId, request.Amount);

            return Ok(new
            {
                Message = "Withdrawal successful",
                request.Amount,
                result.NewBalance,
                result.OperationId,
                result.Timestamp,
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ErrorResponse { Error = "Unauthorized", Message = ex.Message });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("insufficient", StringComparison.OrdinalIgnoreCase))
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
        catch (Exception ex)
        {
            return StatusCode(
                500,
                new ErrorResponse
                {
                    Error = "InternalServerError",
                    Message = $"An unexpected error occurred: {ex.Message}",
                });
        }
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit(
        [GuidFromHeader("X-Session-Id")] Guid sessionId,
        [FromBody] DepositRequest request)
    {
        try
        {
            if (request.Amount <= 0)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Amount must be greater than 0",
                });
            }

            TransactionResult result = await _bankOperationsService.DepositViaSessionAsync(sessionId, request.Amount);

            return Ok(new
            {
                Message = "Deposit successful",
                request.Amount,
                result.NewBalance,
                result.OperationId,
                result.Timestamp,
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
        catch (Exception ex)
        {
            return StatusCode(
                500,
                new ErrorResponse
                {
                    Error = "InternalServerError",
                    Message = $"An unexpected error occurred: {ex.Message}",
                });
        }
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetOperationHistory(
        [GuidFromHeader("X-Session-Id")] Guid sessionId)
    {
        try
        {
            OperationResult<IEnumerable<Application.DTOs.TransactionDto>> result =
                await _bankOperationsService.GetHistoryViaSessionAsync(sessionId);

            if (!result.IsSuccess)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = result.ErrorMessage ?? "Failed to get transaction history",
                });
            }

            IEnumerable<OperationResponse>? response = result.Data?.Select(op => new OperationResponse
            {
                OperationId = op.Id,
                AccountNumber = op.AccountId.ToString(),
                OperationType = op.Type.ToString(),
                Amount = op.Amount,
                Timestamp = op.Timestamp,
                BalanceAfter = op.BalanceAfter,
            });

            Debug.Assert(response != null, nameof(response) + " != null");
            IEnumerable<OperationResponse>? operationResponses = response.ToList();
            return Ok(new
            {
                Transactions = operationResponses,
                Count = operationResponses?.Count() ?? 0,
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ErrorResponse { Error = "Unauthorized", Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(
                500,
                new ErrorResponse
                {
                    Error = "InternalServerError",
                    Message = $"An unexpected error occurred: {ex.Message}",
                });
        }
    }
}