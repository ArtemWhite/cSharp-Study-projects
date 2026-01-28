using Lab5.Domain.Entities;

namespace Lab5.Domain.ValueObjects.Results;

public record SessionResult(bool Success, Session? Session, string? ErrorMessage);