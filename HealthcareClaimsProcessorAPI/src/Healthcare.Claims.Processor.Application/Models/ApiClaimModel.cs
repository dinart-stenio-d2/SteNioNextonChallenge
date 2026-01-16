using System.ComponentModel.DataAnnotations;

public sealed class ApiClaimModel
{
    [Required]
    public int Id { get; init; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Provider { get; init; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; init; }

    
    [RegularExpression("^[A-Za-z][0-9]{2,4}$", ErrorMessage = "DiagnosisCode must match pattern like A01 or B1234.")]
    public string DiagnosisCode { get; init; } = string.Empty;


    [Required]
    [StringLength(20)]
    public string Status { get; init; } = string.Empty;
}