using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace PricingService;
public sealed class MongoRepository(MongoContext context) : IRepository {
 public IMongoCollection<Price> prices => context.Database.GetCollection<Price>("Prices");
}
