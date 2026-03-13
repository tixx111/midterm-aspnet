using TaskTrackerApi.Models;

namespace TaskTrackerApi.DTOs;

public sealed record TaskResponseDto(
    Guid Id,
    string Title,
    DateTime CreatedAt,
    bool IsCompleted,
    string TaskType,
    SeverityLevel? SeverityLevel,
    int? EstimatedHours);