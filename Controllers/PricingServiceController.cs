using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace PricingService;
[ApiController]
public sealed class PricingServiceController(IService service) : ControllerBase {
 [HttpGet("/health")]
 public IResult Health() => service.Health();
 [HttpGet("/api/prices/{productId}")]
 public Task<IResult> GetApiPricesProductid2(string productId) => service.GetApiPricesProductid2(productId);
 [HttpGet("/api/prices")]
 public Task<IResult> GetApiPrices3() => service.GetApiPrices3();
 [HttpPut("/api/prices/{productId}")]
 public Task<IResult> PutApiPricesProductid4(string productId, PriceInput input) => service.PutApiPricesProductid4(productId, input);
}
