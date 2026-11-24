using System.Globalization;
using System.Net.Http;
using System.Text.Json;

namespace WeatherApp;

// 天気の取得に失敗したことを表すエラー(メッセージは画面にそのまま表示できる日本語)
public class WeatherServiceException : Exception {
    public WeatherServiceException(string message, Exception? inner = null)
        : base(message, inner) {
    }
}

public class WeatherService {
    // HttpClientは使い回すのが基本なので、1つだけ作っておく
    // 返事が10秒来なければ諦める(初期値は100秒で長すぎる)
    private static readonly HttpClient _httpClient = new() {
        Timeout = TimeSpan.FromSeconds(10)
    };

    // 場所に関係ない共通部分のURL
    private const string BaseUrl =
        "https://api.open-meteo.com/v1/forecast" +
        "?current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m" +
        "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
        "&forecast_days=7" +
        "&wind_speed_unit=ms" +
        "&timezone=Asia%2FTokyo";

    // 指定された都市の現在の天気と7日間予報を取得する
    public async Task<WeatherData?> GetWeatherAsync(City city) {
        // 緯度・経度は、パソコンの地域設定に関係なく「ピリオド区切り」で文字にする
        string latitude = city.Latitude.ToString(CultureInfo.InvariantCulture);
        string longitude = city.Longitude.ToString(CultureInfo.InvariantCulture);

        string url = $"{BaseUrl}&latitude={latitude}&longitude={longitude}";

        try {
            using HttpResponseMessage response = await _httpClient.GetAsync(url);

            // 404や500など、サーバーがエラーを返した場合
            if (!response.IsSuccessStatusCode) {
                throw new WeatherServiceException(
                    $"天気サーバーがエラーを返しました(HTTP {(int)response.StatusCode})。");
            }

            string json = await response.Content.ReadAsStringAsync();

            // JSON文字列をWeatherDataに変換する
            return JsonSerializer.Deserialize<WeatherData>(json);
        }
        catch (WeatherServiceException) {
            // 上で自分で投げたエラーは、そのまま外へ渡す
            throw;
        }
        catch (TaskCanceledException ex) {
            // 10秒以内に返事が来なかった場合
            throw new WeatherServiceException(
                "天気サーバーから応答がありません(時間切れ)。しばらくしてからもう一度お試しください。", ex);
        }
        catch (HttpRequestException ex) {
            // ネットに繋がっていない、名前が引けない、など
            throw new WeatherServiceException(
                "インターネットに接続できません。ネットワークの接続を確認してください。", ex);
        }
        catch (JsonException ex) {
            // 返ってきたJSONが想定と違う場合
            throw new WeatherServiceException(
                "天気データの形式が想定と違うため、読み取れませんでした。", ex);
        }
    }
}