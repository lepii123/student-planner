using System.ComponentModel.DataAnnotations;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Api.Dtos.Tasks;

/// <summary>Tijelo PATCH /tasks/{id}/status — uska akcija (D14); server sam vodi CompletedAtUtc.</summary>
public sealed record ChangeTaskStatusRequest(
    [Required, EnumDataType(typeof(TaskItemStatus))] TaskItemStatus? Status);
