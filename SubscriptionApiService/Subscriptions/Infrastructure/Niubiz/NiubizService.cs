using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SubscriptionApiService.Subscriptions.Application.Internal.OutBoundServices;

namespace SubscriptionApiService.Subscriptions.Infrastructure.Niubiz;

public class NiubizService(
    HttpClient httpClient,
    IConfiguration configuration
) : INiubizService
{
    private readonly string _securityUrl =
        configuration["Niubiz:SecurityUrl"]!;

    private readonly string _yapeUrl =
        configuration["Niubiz:YapeUrl"]!;

    private readonly string _authorizationUrl =
        configuration["Niubiz:AuthorizationUrl"]!;

    private readonly string _username =
        configuration["Niubiz:Username"]!;

    private readonly string _password =
        configuration["Niubiz:Password"]!;

    private readonly string _terminalId =
        configuration["Niubiz:TerminalId"]!;

    private readonly string _merchantId =
        configuration["Niubiz:MerchantId"]!;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    // =========================================================
    // 1. GENERAR TOKEN DE SEGURIDAD
    // =========================================================

    private async Task<string> GetSecurityTokenAsync(
        CancellationToken cancellationToken)
    {
        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_username}:{_password}")
        );

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            _securityUrl
        );

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);

        using var response = await httpClient.SendAsync(
            request,
            cancellationToken
        );

        var content = await response.Content.ReadAsStringAsync(
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Niubiz Security Error: {(int)response.StatusCode} - {content}"
            );
        }

        var securityToken = content.Trim().Trim('"');

        if (string.IsNullOrWhiteSpace(securityToken))
            throw new Exception("Niubiz returned an empty security token");

        return securityToken;
    }

    // =========================================================
    // 2. VALIDAR YAPE: CELULAR + OTP
    // =========================================================

    private async Task<JsonElement> ValidateYapeAsync(
        string securityToken,
        string phoneNumber,
        string otp,
        string purchaseNumber,
        decimal amount,
        CancellationToken cancellationToken)
    {
        var requestBody = new
        {
            channel = "pasarela",
            captureType = "manual",
            countable = true,

            order = new
            {
                purchaseNumber,
                amount,
                currency = "PEN"
            },

            yape = new
            {
                phoneNumber,
                otp
            }
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            _yapeUrl
        );

        // Niubiz utiliza el token sin el prefijo Bearer
        request.Headers.TryAddWithoutValidation(
            "Authorization",
            securityToken
        );

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json")
        );

        request.Content = new StringContent(
            JsonSerializer.Serialize(requestBody, JsonOptions),
            Encoding.UTF8,
            "application/json"
        );

        using var response = await httpClient.SendAsync(
            request,
            cancellationToken
        );

        var content = await response.Content.ReadAsStringAsync(
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
        {
            // Niubiz puede devolver códigos de Yape dentro
            // de una respuesta HTTP 400.
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                try
                {
                    using var errorDocument = JsonDocument.Parse(content);

                    var root = errorDocument.RootElement;

                    if (root.TryGetProperty("data", out var errorData) &&
                        errorData.TryGetProperty(
                            "YAPE_ACTION_CODE",
                            out var errorCode))
                    {
                        return CreateActionResponse(
                            errorCode.GetString() ?? "400"
                        );
                    }
                }
                catch (JsonException)
                {
                    // Si no es JSON, devolvemos el error original.
                }
            }

            throw new HttpRequestException(
                $"Niubiz Yape Validation Error: {(int)response.StatusCode} - {content}"
            );
        }

        using var document = JsonDocument.Parse(content);

        return document.RootElement.Clone();
    }

    // =========================================================
    // 3. AUTORIZAR EL PAGO
    // =========================================================

    private async Task<JsonElement> AuthorizePaymentAsync(
        string securityToken,
        string yapeTransactionToken,
        string purchaseNumber,
        decimal amount,
        CancellationToken cancellationToken)
    {
        var requestBody = new
        {
            terminalId = _terminalId,
            channel = "pasarela",
            terminalUnattended = false,
            captureType = "manual",
            countable = true,

            order = new
            {
                tokenId = yapeTransactionToken,
                productId = "PS5",
                purchaseNumber,
                amount,
                currency = "PEN"
            }
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            _authorizationUrl
        );

        request.Headers.TryAddWithoutValidation(
            "Authorization",
            securityToken
        );

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json")
        );

        request.Content = new StringContent(
            JsonSerializer.Serialize(requestBody, JsonOptions),
            Encoding.UTF8,
            "application/json"
        );

        using var response = await httpClient.SendAsync(
            request,
            cancellationToken
        );

        var content = await response.Content.ReadAsStringAsync(
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Niubiz Authorization Error: {(int)response.StatusCode} - {content}"
            );
        }

        using var document = JsonDocument.Parse(content);

        return document.RootElement.Clone();
    }

    // =========================================================
    // MÉTODO PRINCIPAL: FLUJO COMPLETO DE PAGO
    // =========================================================

    public async Task<JsonElement> PayWithYapeAsync(
        string phoneNumber,
        string otp,
        string purchaseNumber,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        // PASO 1: Generar token de seguridad
        var securityToken = await GetSecurityTokenAsync(
            cancellationToken
        );

        // PASO 2: Validar celular y OTP
        var validationResponse = await ValidateYapeAsync(
            securityToken,
            phoneNumber,
            otp,
            purchaseNumber,
            amount,
            cancellationToken
        );

        // Verificar respuesta de validación
        if (!validationResponse.TryGetProperty("data", out var data))
        {
            throw new Exception(
                "Niubiz did not return validation data"
            );
        }

        if (!data.TryGetProperty(
                "YAPE_ACTION_CODE",
                out var yapeActionCode))
        {
            throw new Exception(
                "Niubiz did not return YAPE_ACTION_CODE"
            );
        }

        var validationCode = yapeActionCode.GetString();

        if (validationCode != "000")
        {
            return CreateActionResponse(
                validationCode ?? "400"
            );
        }

        // Obtener token de transacción Yape
        if (!data.TryGetProperty(
                "YAPE_TRX_TOKEN",
                out var yapeTransactionTokenElement))
        {
            throw new Exception(
                "Niubiz did not return YAPE_TRX_TOKEN"
            );
        }

        var yapeTransactionToken =
            yapeTransactionTokenElement.GetString();

        if (string.IsNullOrWhiteSpace(yapeTransactionToken))
        {
            throw new Exception(
                "YAPE_TRX_TOKEN is empty"
            );
        }

        // PASO 3: Autorizar el pago con YAPE_TRX_TOKEN
        var authorizationResponse = await AuthorizePaymentAsync(
            securityToken,
            yapeTransactionToken,
            purchaseNumber,
            amount,
            cancellationToken
        );

        return authorizationResponse;
    }

    // =========================================================
    // NORMALIZAR RESPUESTA DE VALIDACIÓN
    // =========================================================

    private static JsonElement CreateActionResponse(string actionCode)
    {
        var json = JsonSerializer.Serialize(new
        {
            order = new
            {
                actionCode
            }
        });

        using var document = JsonDocument.Parse(json);

        return document.RootElement.Clone();
    }
}