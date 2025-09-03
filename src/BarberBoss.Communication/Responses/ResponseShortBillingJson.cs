namespace BarberBoss.Communication.Responses;

public class ResponseShortBillingJson
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
}