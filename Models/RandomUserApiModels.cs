using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json.Serialization;

namespace RandomUserConsoleAsync.Models;

public class RandomUserResponse
{
    [JsonPropertyName("results")]
    public List<RandomUser> Results { get; set; } = new();
}

public class RandomUser
{
    [JsonPropertyName("gender")]
    public string Gender { get; set; } = "";

    [JsonPropertyName("email")]
    public string Email { get; set; } = "";

    [JsonPropertyName("name")]
    public Name Name { get; set; } = new();

    [JsonPropertyName("location")]
    public Location Location { get; set; } = new();
}

public class Name
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = "";

    [JsonPropertyName("first")]
    public string First { get; set; } = "";

    [JsonPropertyName("last")]
    public string Last { get; set; } = "";
}

public class Location
{
    [JsonPropertyName("country")]
    public string Country { get; set; } = "";
}

