using System.Threading.Tasks;
using HybridWash.Repositories.Interfaces;
using HybridWash.Services.DTOs;
using HybridWash.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace HybridWash.Services.Implementations;

public class SystemParameterService : ISystemParameterService
{
    private readonly ISystemParameterRepository _repository;
    private readonly IConfiguration _configuration;

    public SystemParameterService(
        ISystemParameterRepository repository,
        IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    public async Task<SystemParameterDto> GetSystemParameterAsync()
    {
        var parameter = await _repository.GetSystemParameterAsync();
        
        if (parameter == null)
        {
            return new SystemParameterDto(); // fallback
        }

        return new SystemParameterDto
        {
            BikeDepositAmount = parameter.BikeDepositAmount,
            CarDepositPercentage = parameter.CarDepositPercentage,
            ContactPhone = parameter.ContactPhone,
            CancellationRefundDays = parameter.CancellationRefundDays
        };
    }

    public async Task<SystemParameterDto> UpdateSystemParameterAsync(SystemParameterUpdateDto updateDto)
    {
        var parameter = await _repository.GetSystemParameterAsync();
        
        if (parameter == null)
        {
            parameter = new Entities.Models.SystemParameter { Id = 1 };
            await _repository.AddSystemParameterAsync(parameter);
        }

        parameter.BikeDepositAmount = updateDto.BikeDepositAmount;
        parameter.CarDepositPercentage = updateDto.CarDepositPercentage;
        parameter.ContactPhone = updateDto.ContactPhone;
        parameter.CancellationRefundDays = updateDto.CancellationRefundDays;

        await _repository.SaveChangesAsync();

        return new SystemParameterDto
        {
            BikeDepositAmount = parameter.BikeDepositAmount,
            CarDepositPercentage = parameter.CarDepositPercentage,
            ContactPhone = parameter.ContactPhone,
            CancellationRefundDays = parameter.CancellationRefundDays
        };
    }

    public async Task<decimal> GetVndPerPointAsync()
    {
        var parameter = await _repository.GetSystemParameterAsync();
        if (parameter?.VndPerPoint > 0)
        {
            return parameter.VndPerPoint;
        }

        if (decimal.TryParse(_configuration["Loyalty:VndPerPoint"], out var fallback)
            && fallback > 0)
        {
            return fallback;
        }

        throw new InvalidOperationException(
            "VndPerPoint must be configured with a value greater than zero.");
    }

    public async Task<decimal> UpdateVndPerPointAsync(decimal vndPerPoint)
    {
        if (vndPerPoint <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(vndPerPoint),
                "VndPerPoint must be greater than zero.");
        }

        var parameter = await _repository.GetSystemParameterAsync();
        if (parameter == null)
        {
            parameter = new Entities.Models.SystemParameter
            {
                Id = 1,
                BikeDepositAmount = 10000m,
                CarDepositPercentage = 10m,
                ContactPhone = "19001560",
                CancellationRefundDays = 1,
                VndPerPoint = vndPerPoint
            };
            await _repository.AddSystemParameterAsync(parameter);
        }
        else
        {
            parameter.VndPerPoint = vndPerPoint;
        }

        await _repository.SaveChangesAsync();
        return parameter.VndPerPoint;
    }
}
