using System.Text.Json.Serialization;

namespace WeatherApp;

// APIの返答全体
public class WeatherData {
    [JsonPropertyName("current")]
    public CurrentWeather? Current { get; set; }

    [JsonPropertyName("daily")]
    public DailyWeather? Daily { get; set; }
}

// 現在の天気
public class CurrentWeather {
    [JsonPropertyName("time")]
    public string Time { get; set; } = "";

    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public int Humidity { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; }
}

// 7日間の予報(項目ごとに7個の値が並ぶ形)
public class DailyWeather {
    [JsonPropertyName("time")]
    public List<string> Time { get; set; } = new();

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; set; } = new();

    [JsonPropertyName("temperature_2m_max")]
    public List<double> TemperatureMax { get; set; } = new();

    [JsonPropertyName("temperature_2m_min")]
    public List<double> TemperatureMin { get; set; } = new();

    // 降水確率はデータがない日に null になることがあるので int? にする
    [JsonPropertyName("precipitation_probability_max")]
    public List<int?> PrecipitationProbability { get; set; } = new();
}