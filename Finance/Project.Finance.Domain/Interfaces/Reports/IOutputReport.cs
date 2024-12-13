namespace Project.Finance.Domain.Interfaces.Reports;

public interface IOutputReport
{
    Task<byte[]> GenerateReport(DateOnly initialDate, DateOnly finalDate);
}
