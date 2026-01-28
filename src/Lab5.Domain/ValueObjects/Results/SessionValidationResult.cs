using Lab5.Domain.Entities;

namespace Lab5.Domain.ValueObjects.Results;

public record SessionValidationResult(bool IsValid, Session? Session, string? ErrorMessage);