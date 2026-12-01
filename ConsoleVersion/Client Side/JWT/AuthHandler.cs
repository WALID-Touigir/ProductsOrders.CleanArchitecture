using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using ClientSideManagment.JWT;
using ClientSideManagment.User.Models;

public class AuthHandler : DelegatingHandler
{
    private readonly IHttpClientFactory _factory;

    public AuthHandler(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Add access token if exists
        if (!string.IsNullOrEmpty(Token.AccessToken) && !request.RequestUri.AbsolutePath.Contains("Auth/Login"))
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token.AccessToken);

        // Send request
        var response = await base.SendAsync(request, cancellationToken);

        // If unauthorized & Not false Password, try to refresh token
        if (response.StatusCode == HttpStatusCode.Unauthorized && request.RequestUri != null && !request.RequestUri.AbsolutePath.Contains("Login"))
        {
            // Create a new HttpClient to call RefreshToken endpoint

            var client = _factory.CreateClient("ApiClient");

            var refreshResultResponse = await client.PostAsJsonAsync("Auth/RefreshToken", new TokenRequest
            {
                userName = Token.UserName,
                refreshToken = Token.RefreshToken
            });

            if (refreshResultResponse.IsSuccessStatusCode)
            {
                var tokens = await refreshResultResponse.Content.ReadFromJsonAsync<TokenRespond>();

                // Update global token
                Token.AccessToken = tokens.accessToken;
                Token.RefreshToken = tokens.refreshToken;

                // Retry original request with new access token
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token.AccessToken);
                response.Dispose();
                response = await base.SendAsync(request, cancellationToken);
            }
        }

        return response;
    }
}