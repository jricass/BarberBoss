using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories.Billings;
using Microsoft.EntityFrameworkCore;

namespace BarberBoss.Infrastructure.DataAccess.Repositories;

public class BillingRepository : IBillingsReadOnlyRepository, IBillingsWriteOnlyRepository, IBillingsUpdateOnlyRepository
{
    private readonly BarberBossDbContext _dbContext;

    public BillingRepository(BarberBossDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Billing billing)
    {
        await _dbContext.Billings.AddAsync(billing);
    }

    public async Task Delete(long id)
    {
        var result = await _dbContext.Billings.FindAsync(id);

        _dbContext.Billings.Remove(result!);
    }

    public async Task<List<Billing>> GetAll(User user)
    {
        return await _dbContext.Billings.AsNoTracking().Where(billing => billing.UserId == user.Id).ToListAsync();
    }

    async Task<Billing?> IBillingsReadOnlyRepository.GetById(User user, long id)
    {
        return await _dbContext.Billings
            .AsNoTracking()
            .FirstOrDefaultAsync(billing => billing.Id == id && billing.UserId == user.Id);
    }

    async Task<Billing?> IBillingsUpdateOnlyRepository.GetById(User user, long id)
    {
        return await _dbContext.Billings
            .FirstOrDefaultAsync(billing => billing.Id == id && billing.UserId == user.Id);
    }

    public void Update(Billing billing)
    {
        _dbContext.Billings.Update(billing);
    }

    public async Task<List<Billing>> FilterByMonth(User user, DateOnly date)
    {
        var startDate = new DateTime(year: date.Year, month: date.Month, day: 1).Date;

        var daysInMonth = DateTime.DaysInMonth(year: date.Year, month: date.Month);
        var endDate = new DateTime(year: date.Year, month: date.Month, day: daysInMonth, hour: 23, minute: 59, second: 59);

        return await _dbContext
            .Billings
            .AsNoTracking()
            .Where(billings => billings.UserId == user.Id && billings.Date >= startDate && billings.Date <= endDate)
            .OrderBy(billings => billings.Date)
            .ThenBy(billings => billings.Title)
            .ToListAsync();
    }
}