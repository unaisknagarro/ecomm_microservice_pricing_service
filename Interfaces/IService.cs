using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace PricingService;
public interface IService {
 IResult Health();
 Task<IResult> GetApiPricesProductid2(string productId);
 Task<IResult> GetApiPrices3();
 Task<IResult> PutApiPricesProductid4(string productId, PriceInput input);
}
