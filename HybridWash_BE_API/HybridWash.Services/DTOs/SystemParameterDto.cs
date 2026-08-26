namespace HybridWash.Services.DTOs;

public class SystemParameterDto
{
    public decimal BikeDepositAmount { get; set; }
    public decimal CarDepositPercentage { get; set; }
    public string ContactPhone { get; set; } = null!;
    public int CancellationRefundDays { get; set; }
}

public class SystemParameterUpdateDto
{
    public decimal BikeDepositAmount { get; set; }
    public decimal CarDepositPercentage { get; set; }
    public string ContactPhone { get; set; } = null!;
    public int CancellationRefundDays { get; set; }
}

public class LoyaltyPointRateDto
{
    public decimal VndPerPoint { get; set; }
}

public class LoyaltyPointRateUpdateDto
{
    [System.ComponentModel.DataAnnotations.Range(
        typeof(decimal),
        "1",
        "9999999999999999",
        ErrorMessage = "VndPerPoint must be greater than zero.")]
    public decimal VndPerPoint { get; set; }
}
