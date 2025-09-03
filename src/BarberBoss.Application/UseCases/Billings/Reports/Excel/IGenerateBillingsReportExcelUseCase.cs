namespace BarberBoss.Application.UseCases.Billings.Reports.PDF;

public interface IGenerateBillingsReportExcelUseCase
{
    Task<byte[]> Execute(DateOnly month);
}