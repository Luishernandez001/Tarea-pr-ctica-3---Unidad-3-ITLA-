using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;
using RandomUserConsoleAsync.Models;

namespace RandomUserConsoleAsync.Services;

public class RandomUserClient : IRandomUserClient
{
    private readonly HttpClient _http;

    public RandomUserClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<UserInfo> GetRandomUserAsync(CancellationToken ct)
    {
        // 1 usuario por solicitud (más fácil para el control de reintentos)
        using var response = await _http.GetAsync("https://randomuser.me/api/", ct);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(ct);

        var data = JsonSerializer.Deserialize<RandomUserResponse>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (data?.Results is null || data.Results.Count == 0)
            throw new InvalidOperationException("Respuesta inválida: no se obtuvo ningún usuario.");

        var u = data.Results[0];

        return new UserInfo
        {
            FullName = $"{u.Name.Title} {u.Name.First} {u.Name.Last}".Trim(),
            Gender = u.Gender,
            Email = u.Email,
            Country = u.Location.Country
        };
    }
}
