using HospitalApi.DTOs.Reports;

namespace HospitalApi.Services.Interfaces;

public interface IReportService
{
    Task<DailySummaryDto> GetDailySummaryAsync(DateOnly date);
}