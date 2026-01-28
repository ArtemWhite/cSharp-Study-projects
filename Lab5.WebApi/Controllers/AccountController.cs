using Lab5.Application.ServicesInterfaces;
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
        [FromHeader(Name = "X-Session-Id")] Guid sessionId,
        [FromBody] CreateAccountRequest request)
    {
        try
        {
            OperationResult<Application.DTOs.AccountDto> result =
                await _bankOperationsService.CreateAccountViaSessionAsync(
                    sessionId,
                    request.PinCode,
                    request.InitialBalance);

            if (!result.IsSuccess)
                return BadRequest(new { Error = result.ErrorMessage });

            return Ok(new AccountResponse
            {
                AccountNumber = result.Data?.AccountNumber,
                Balance = result.Data?.Balance ?? 0,
                CreatedAt = result.Data?.CreatedAt ?? DateTime.UtcNow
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
    }

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance([FromHeader(Name = "X-Session-Id")] Guid sessionId)
    {
        try
        {
            OperationResult<decimal> result = await _bankOperationsService.GetBalanceViaSessionAsync(sessionId);

            if (!result.IsSuccess)
                return BadRequest(new { Error = result.ErrorMessage });

            return Ok(new { Balance = result.Data });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ErrorResponse { Error = "Unauthorized", Message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse { Error = "NotFound", Message = ex.Message });
        }
    }
}