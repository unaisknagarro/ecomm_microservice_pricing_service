using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace PricingService;
public sealed class PricingServiceLogic(IRepository repository) : IService {
 private IMongoCollection<Price> prices => repository.prices;
 public IResult Health() => Results.Ok(new { service = "pricing", status = "healthy" });
 public async Task<IResult> GetApiPricesProductid2(string productId) {
    var price = await prices.Find(x => x.ProductId == productId && x.IsActive).FirstOrDefaultAsync();
    return price is null ? Results.NotFound() : Results.Ok(price);
}
 public async Task<IResult> GetApiPrices3() => Results.Ok(await prices.Find(_ => true).ToListAsync());
 public async Task<IResult> PutApiPricesProductid4(string productId, PriceInput input) {
    if (input.Amount <= 0 || string.IsNullOrWhiteSpace(input.Currency))
        return Results.BadRequest("Amount must be positive and currency is required.");
    var update = Builders<Price>.Update
        .Set(x => x.Amount, input.Amount).Set(x => x.Currency, input.Currency.ToUpperInvariant())
        .Set(x => x.IsActive, true).Set(x => x.UpdatedAtUtc, DateTime.UtcNow);
    await prices.UpdateOneAsync(x => x.ProductId == productId, update, new UpdateOptions { IsUpsert = true });
    return Results.Ok(await prices.Find(x => x.ProductId == productId).FirstAsync());
}
}
