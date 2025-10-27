namespace FlashCards.Api.DAL.Seeds;

public interface IDbSeeder
{
    void Seed();
    Task SeedAsync(CancellationToken cancellationToken = default);
}
