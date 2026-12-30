using System.ComponentModel.DataAnnotations;

namespace DistributionSystem.API.Contracts.Requests;

public class ConfirmOrderRequest
{
    [StringLength(450)]
    public string? OverrideReason { get; set; }
}