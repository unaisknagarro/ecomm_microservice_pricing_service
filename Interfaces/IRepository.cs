using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace PricingService;
public interface IRepository {
 IMongoCollection<Price> prices { get; }
}

