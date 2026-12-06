using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using SmartGate.Api.Models;

namespace SmartGate.Api.Services;

public class HttpMlClient(HttpClient http) : IMlClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public async Task<MlRecognitionResult> RecognizeAsync(Stream image, string fileName, string contentType,
                                                          CancellationToken ct = default)
    {
        using var form = new MultipartFormDataContent();
        var file = new StreamContent(image);
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        form.Add(file, "image", fileName);

        HttpResponseMessage response;
        try
        {
            response = await http.PostAsync("recognize", form, ct);
        }
        catch (HttpRequestException ex)
        {
            throw new MlServiceUnavailableException("ML service is not reachable", ex);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new MlServiceUnavailableException("ML service timed out", ex);
        }

        using (response)
        {
            // Per the contract, 400 means "not a readable image"; any other failure means the service can't be used.
            if (response.StatusCode == HttpStatusCode.BadRequest)
                throw new MlImageRejectedException(await ReadError(response, ct));

            if (!response.IsSuccessStatusCode)
                throw new MlServiceUnavailableException(
                    $"ML service error {(int)response.StatusCode}: {await ReadError(response, ct)}");

            MlRecognitionResult? result;
            try
            {
                result = await response.Content.ReadFromJsonAsync<MlRecognitionResult>(Json, ct);
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException)
            {
                throw new MlServiceUnavailableException("ML service returned a response that doesn't match the contract", ex);
            }
            return result ?? throw new MlServiceUnavailableException("ML service returned an empty response");
        }
    }

    private static async Task<string> ReadError(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var body = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>(ct);
            if (body is not null && body.TryGetValue("error", out var error)) return error;
        }
        catch (JsonException) { }
        return response.ReasonPhrase ?? "unknown error";
    }
}
