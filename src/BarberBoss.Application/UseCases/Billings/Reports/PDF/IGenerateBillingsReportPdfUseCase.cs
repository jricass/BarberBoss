namespace BarberBoss.Application.UseCases.Expenses.Reports.PDF;

public interface IGenerateBillingsReportPdfUseCase
{
    Task<byte[]> Execute(DateOnly month);
}