using Lab5.Application.Interfaces;
using Lab5.Application.ServicesInterfaces;
using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects.EnumTypes;
using Lab5.WebApi.Models.Requests;
using Lab5.WebApi.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Lab5.WebApi.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;
    private readonly IAccountRepository _accountRepository;

    public SessionController(
        ISessionService sessionService,
        IAccountRepository accountRepository)
    {
        _sessionService = sessionService;
        _accountRepository = accountRepository;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateSession([FromBody] CreateSessionRequest request)
    {
        try
        {
            if (request.IsAdmin)
            {
                if (string.IsNullOrEmpty(request.AdminPassword))
                {
                    return BadRequest(new ErrorResponse
                    {
                        Error = "BadRequest",
                        Message = "Admin password is required for admin session",
                    });
                }

                OperationResult<Application.DTOs.SessionDto> result =
                    await _sessionService.CreateAdminSessionAsync(request.AdminPassword);

                if (!result.IsSuccess)
                {
                    return Unauthorized(new ErrorResponse
                    {
                        Error = "Unauthorized",
                        Message = result.ErrorMessage ?? "Invalid admin password",
                    });
                }

                Debug.Assert(result.Data != null, "result.Data != null");
                return Ok(new SessionResponse
                {
                    SessionId = result.Data.Id,
                    CreatedAt = result.Data.CreatedAt,
                    ExpiresAt = result.Data.ExpiresAt,
                    IsAdmin = true,
                    AccountNumber = null,
                    IsActive = true,
                    Message = "Admin session created successfully",
                });
            }
            else
            {
                if (string.IsNullOrEmpty(request.AccountNumber))
                {
                    return BadRequest(new ErrorResponse
                    {
                        Error = "BadRequest",
                        Message = "Account number is required",
                    });
                }

                if (string.IsNullOrEmpty(request.PinCode))
                {
                    return BadRequest(new ErrorResponse
                    {
                        Error = "BadRequest",
                        Message = "PIN code is required",
                    });
                }

                if (request.PinCode.Length < 4 || request.PinCode.Length > 8)
                {
                    return BadRequest(new ErrorResponse
                    {
                        Error = "BadRequest",
                        Message = "PIN code must be between 4 and 8 characters",
                    });
                }

                OperationResult<Application.DTOs.SessionDto> result =
                    await _sessionService.CreateUserSessionAsync(request.AccountNumber, request.PinCode);

                if (!result.IsSuccess)
                {
                    if (result.ErrorMessage?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        return NotFound(new ErrorResponse
                        {
                            Error = "NotFound",
                            Message = result.ErrorMessage,
                        });
                    }
                    else if (result.ErrorMessage?.Contains("Invalid PIN", StringComparison.OrdinalIgnoreCase) == true ||
                             result.ErrorMessage?.Contains("PIN is incorrect", StringComparison.OrdinalIgnoreCase) ==
                             true)
                    {
                        return Unauthorized(new ErrorResponse
                        {
                            Error = "Unauthorized",
                            Message = result.ErrorMessage,
                        });
                    }

                    return BadRequest(new ErrorResponse
                    {
                        Error = "BadRequest",
                        Message = result.ErrorMessage ?? "Failed to create session",
                    });
                }

                string accountNumberForResponse = request.AccountNumber;

                Debug.Assert(result.Data != null, "result.Data != null");
                return Ok(new SessionResponse
                {
                    SessionId = result.Data.Id,
                    CreatedAt = result.Data.CreatedAt,
                    ExpiresAt = result.Data.ExpiresAt,
                    IsAdmin = false,
                    IsActive = true,
                    AccountNumber = accountNumberForResponse,
                    Message = "User session created successfully",
                });
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ErrorResponse
            {
                Error = "Unauthorized",
                Message = ex.Message,
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse
            {
                Error = "BadRequest",
                Message = ex.Message,
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = ex.Message,
            });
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

    [HttpDelete("{sessionId}")]
    public async Task<IActionResult> TerminateSession(Guid sessionId)
    {
        try
        {
            OperationResult result = await _sessionService.TerminateSessionAsync(sessionId);

            if (!result.IsSuccess)
            {
                return NotFound(new ErrorResponse
                {
                    Error = "NotFound",
                    Message = result.ErrorMessage ?? "Session not found",
                });
            }

            return Ok(new
            {
                Message = "Session terminated successfully",
                SessionId = sessionId,
                Timestamp = DateTime.UtcNow,
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse
            {
                Error = "NotFound",
                Message = ex.Message,
            });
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

    [HttpGet("{sessionId}/validate")]
    public async Task<IActionResult> ValidateSession(Guid sessionId)
    {
        try
        {
            OperationResult<Application.DTOs.SessionDto> result = await _sessionService.ValidateSessionAsync(sessionId);

            if (!result.IsSuccess)
            {
                return Unauthorized(new ErrorResponse
                {
                    Error = "Unauthorized",
                    Message = result.ErrorMessage ?? "Invalid session",
                });
            }

            string? accountNumber = null;
            if (result.Data is { Type: SessionType.User })
            {
                Account? account = await _accountRepository.GetByIdAsync(result.Data.AccountId);
                if (account != null)
                {
                    accountNumber = account.Number.ToString();
                }
            }

            Debug.Assert(result.Data != null, "result.Data != null");
            return Ok(new SessionResponse
            {
                SessionId = result.Data.Id,
                CreatedAt = result.Data.CreatedAt,
                ExpiresAt = result.Data.ExpiresAt,
                IsAdmin = result.Data.Type == SessionType.Admin,
                AccountNumber = accountNumber,
                IsActive = result.Data.IsActive,
                Message = "Session is valid",
            });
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