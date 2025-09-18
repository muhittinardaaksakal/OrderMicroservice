using Order.Application.Common.Interfaces;
using System.Text.Json.Serialization;

namespace Order.Infrastructure.Services;

public class TourService : ITourService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TourService> _logger;

    public TourService(HttpClient httpClient, ILogger<TourService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<TourProductDto?> GetTourProductAsync(Guid tourProductId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔍 Starting GetTourProductAsync for {TourProductId}", tourProductId);
            
            // Call the real Tour service endpoint
            var url = $"tour-products/{tourProductId}";
            _logger.LogInformation("🌐 Calling Tour service URL: {Url}", url);
            
            var response = await _httpClient.GetAsync(url, cancellationToken);
            
            _logger.LogInformation("📡 Tour service response for {TourProductId}: Status={StatusCode}", tourProductId, response.StatusCode);
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogInformation("Successfully retrieved tour product {TourProductId} from Tour service. Content: {Content}", tourProductId, content);
                
                // Parse the JSON response from Tour service
                var tourProductResponse = System.Text.Json.JsonSerializer.Deserialize<TourProductResponse>(content);
                
                if (tourProductResponse != null)
                {
                    // Try to parse dates safely
                    DateTime startDate;
                    DateTime endDate;
                    
                    // Try different date formats
                    if (!DateTime.TryParse(tourProductResponse.StartDate, out startDate))
                    {
                        // Try parsing as DateOnly first, then convert
                        if (DateOnly.TryParse(tourProductResponse.StartDate, out var startDateOnly))
                        {
                            startDate = startDateOnly.ToDateTime(TimeOnly.MinValue);
                        }
                        else
                        {
                            _logger.LogWarning("Could not parse start date: {StartDate}", tourProductResponse.StartDate);
                            startDate = DateTime.MinValue;
                        }
                    }
                    
                    if (!DateTime.TryParse(tourProductResponse.EndDate, out endDate))
                    {
                        // Try parsing as DateOnly first, then convert
                        if (DateOnly.TryParse(tourProductResponse.EndDate, out var endDateOnly))
                        {
                            endDate = endDateOnly.ToDateTime(TimeOnly.MinValue);
                        }
                        else
                        {
                            _logger.LogWarning("Could not parse end date: {EndDate}", tourProductResponse.EndDate);
                            endDate = DateTime.MinValue;
                        }
                    }
                    
                    return new TourProductDto
                    {
                        Id = tourProductResponse.Id,
                        StartDate = startDate,
                        EndDate = endDate,
                        TourId = tourProductResponse.TourId,
                        AdultLimit = tourProductResponse.AdultLimit,
                        ChildLimit = tourProductResponse.ChildLimit,
                        TourName = tourProductResponse.TourName,
                        Amount = tourProductResponse.Amount,
                        Currency = tourProductResponse.Currency,
                        IsActive = tourProductResponse.IsActive
                    };
                }
            }
            
            _logger.LogWarning("Tour service returned {StatusCode} for tour product {TourProductId}", 
                response.StatusCode, tourProductId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tour product {TourProductId}", tourProductId);
            return null;
        }
    }

    public async Task<bool> IsTourProductAvailableAsync(Guid tourProductId, int paxCount, CancellationToken cancellationToken = default)
    {
        var tourProduct = await GetTourProductAsync(tourProductId, cancellationToken);
        if (tourProduct == null)
            return false;

        var totalLimit = tourProduct.AdultLimit + tourProduct.ChildLimit;
        return paxCount <= totalLimit;
    }

    public async Task<TourProductPriceDto?> GetTourProductPriceAsync(Guid tourProductId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Call the real Tour service price endpoint
            var response = await _httpClient.GetAsync($"tour-products/{tourProductId}/price", cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogInformation("Successfully retrieved price for tour product {TourProductId}", tourProductId);
                
                // Parse the JSON response from Tour service
                var priceResponse = System.Text.Json.JsonSerializer.Deserialize<TourProductPriceResponse>(content);
                
                if (priceResponse != null)
                {
                    return new TourProductPriceDto
                    {
                        Id = priceResponse.Id,
                        TourProductId = tourProductId,
                        Amount = priceResponse.Amount,
                        Currency = priceResponse.Currency
                    };
                }
            }
            
            _logger.LogWarning("Tour service returned {StatusCode} for tour product price {TourProductId}", 
                response.StatusCode, tourProductId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tour product price {TourProductId}", tourProductId);
            return null;
        }
    }
}

// Response models for Tour service
public class TourProductResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("tourId")]
    public Guid TourId { get; set; }
    
    [JsonPropertyName("tourName")]
    public string TourName { get; set; } = string.Empty;
    
    [JsonPropertyName("startDate")]
    public string StartDate { get; set; } = string.Empty;
    
    [JsonPropertyName("endDate")]
    public string EndDate { get; set; } = string.Empty;
    
    [JsonPropertyName("adultLimit")]
    public int AdultLimit { get; set; }
    
    [JsonPropertyName("childLimit")]
    public int ChildLimit { get; set; }
    
    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }
    
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;
    
    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; }
    
    [JsonPropertyName("createdAt")]
    public string CreatedAt { get; set; } = string.Empty;
    
    [JsonPropertyName("updatedAt")]
    public string UpdatedAt { get; set; } = string.Empty;
}

public class TourProductPriceResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }
    
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;
}
