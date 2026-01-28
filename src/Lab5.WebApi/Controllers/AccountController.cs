using Lab5.Application.ServicesInterfaces;
using Lab5.WebApi.Attributes;
using Lab5.WebApi.Models.Requests;
using Lab5.WebApi.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountController : ControllerBase
{
    private readonly IBankOperationsService _bankOperationsService;

    public AccountController(IBankOperationsService bankOperationsService)
    {
        _bankOperationsService = bankOperationsService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateAccount(
        [GuidFromHeader("X-Session-Id")] Guid sessionId,
        [FromBody] CreateAccountRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.PinCode))
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "PIN code is required",
                });
            }

            if (request.InitialBalance < 0)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Initial balance cannot be negative",
                });
            }

            OperationResult<Application.DTOs.AccountDto> result =
                await _bankOperationsService.CreateAccountViaSessionAsync(
                    sessionId,
                    request.PinCode,
                    request.InitialBalance);

            if (!result.IsSuccess)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = result.ErrorMessage ?? "Failed to create account",
                });
            }

            return Ok(new AccountResponse
            {
                AccountId = result.Data?.Id,
                AccountNumber = result.Data?.AccountNumber ?? string.Empty,
                Balance = result.Data?.Balance ?? 0,
                Currency = result.Data?.Currency ?? "RUB",
                CreatedAt = result.Data?.CreatedAt ?? DateTime.UtcNow,
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ErrorResponse { Error = "Unauthorized", Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse { Error = "BadRequest", Message = ex.Message });
        }
        catch (InvalidOperationException ex)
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

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance(
        [GuidFromHeader("X-Session-Id")] Guid sessionId)
    {
        try
        {
            OperationResult<decimal> result = await _bankOperationsService.GetBalanceViaSessionAsync(sessionId);

            if (!result.IsSuccess)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = result.ErrorMessage ?? "Failed to get balance",
                });
            }

            return Ok(new
            {
                Balance = result.Data,
                Currency = "RUB",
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