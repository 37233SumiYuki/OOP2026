using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WeatherApp;

public partial class MainWindow : Window {
    private readonly WeatherService _weatherService = new();

    // 通常の補足文字(灰色)と、エラー文字(赤)の色
    private static readonly Brush NormalBrush = new SolidColorBrush(Color.FromRgb(0x8A, 0x8A, 0x8A));
    private static readonly Brush ErrorBrush = new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28));

    public MainWindow() {
        InitializeComponent();

        // ドロップダウンに都市の一覧を入れる
        CityComboBox.ItemsSource = City.All;

        // 先頭(東京)を選ぶ。選ぶと CityComboBox_SelectionChanged が呼ばれ、天気が読み込まれる
        CityComboBox.SelectedIndex = 0;
    }

    // ドロップダウンの選択が変わったときに呼ばれる
    private async void CityComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) {
        if (CityComboBox.SelectedItem is City city) {
            await LoadWeatherAsync(city);
        }
    }

    // 再読み込みボタンが押されたときに呼ばれる
    private async void ReloadButton_Click(object sender, RoutedEventArgs e) {
        if (CityComboBox.SelectedItem is City city) {
            await LoadWeatherAsync(city);
        }
    }

    // 指定された都市の天気を取得して画面に表示する
    private async Task LoadWeatherAsync(City city) {
        // 取得を始める前に、表示を「読み込み中」に戻す(文字の色も通常に戻す)
        TitleText.Text = $"{city.Name}の天気";
        WeatherText.Text = "読み込み中...";
        WeatherIcon.Source = null;
        TemperatureText.Text = "--℃";
        HumidityText.Text = "💧 湿度 --";
        WindText.Text = "🌬 風速 --";
        TimeText.Text = "";
        TimeText.Foreground = NormalBrush;
        TimeText.FontSize = 12;
        ForecastList.ItemsSource = null;

        try {
            WeatherData? data = await _weatherService.GetWeatherAsync(city);

            // 待っている間に別の都市が選ばれていたら、古い結果は捨てる
            if (!IsSelected(city)) {
                return;
            }

            if (data?.Current == null) {
                ShowError("天気データを取得できませんでした。");
                return;
            }

            // --- 現在の天気 ---
            CurrentWeather current = data.Current;

            WeatherText.Text = GetWeatherName(current.WeatherCode);
            WeatherIcon.Source = new BitmapImage(new Uri(GetWeatherImagePath(current.WeatherCode)));
            TemperatureText.Text = $"{current.Temperature:F1}℃";
            HumidityText.Text = $"💧 湿度 {current.Humidity}%";
            WindText.Text = $"🌬 風速 {current.WindSpeed:F1} m/s";
            TimeText.Text = $"観測時刻:{current.Time.Replace('T', ' ')}";

            // --- 7日間予報 ---
            if (data.Daily != null) {
                ForecastList.ItemsSource = BuildForecastRows(data.Daily);
            }
        }
        catch (WeatherServiceException ex) {
            // WeatherServiceが日本語にした原因を、そのまま表示する
            if (IsSelected(city)) {
                ShowError(ex.Message);
            }
        }
        catch (Exception ex) {
            // 想定外のエラーでも、アプリが落ちないようにする
            if (IsSelected(city)) {
                ShowError($"予期しないエラーが発生しました:{ex.Message}");
            }
        }
    }

    // 今ドロップダウンで選ばれているのが、この都市かどうか
    private bool IsSelected(City city) {
        return CityComboBox.SelectedItem is City selected && selected == city;
    }

    // エラーの原因を、赤い文字で画面に表示する
    private void ShowError(string message) {
        WeatherText.Text = "⚠ 取得に失敗しました";
        WeatherIcon.Source = null;
        TimeText.Text = message;
        TimeText.Foreground = ErrorBrush;
        TimeText.FontSize = 14;
    }

    // 「項目ごとに7個並んだデータ」を「1日ごとのデータ」に組み替える
    private static List<ForecastRow> BuildForecastRows(DailyWeather daily) {
        var rows = new List<ForecastRow>();

        for (int i = 0; i < daily.Time.Count; i++) {
            DateTime date = DateTime.Parse(daily.Time[i]);
            int code = daily.WeatherCode[i];
            int? rain = i < daily.PrecipitationProbability.Count
                ? daily.PrecipitationProbability[i]
                : null;

            rows.Add(new ForecastRow {
                IconPath = GetWeatherImagePath(code),
                DateText = date.ToString("M/d(ddd)", new System.Globalization.CultureInfo("ja-JP")),
                WeatherName = $"{GetWeatherIcon(code)} {GetWeatherName(code)}",
                MaxText = $"{daily.TemperatureMax[i]:F1}℃",
                MinText = $"{daily.TemperatureMin[i]:F1}℃",
                RainText = rain.HasValue ? $"{rain.Value}%" : "--"
            });
        }

        return rows;
    }

    // 天気コード(数字)を絵文字に変換する(7日間の表で使用。ステップ23で不要になる)
    private static string GetWeatherIcon(int code) => code switch {
        0 => "☀",
        1 => "🌤",
        2 => "⛅",
        3 => "☁",
        45 or 48 => "🌫",
        51 or 53 or 55 or 56 or 57 => "🌦",
        61 or 63 or 65 or 66 or 67 => "🌧",
        71 or 73 or 75 or 77 => "❄",
        80 or 81 or 82 => "🌦",
        85 or 86 => "🌨",
        95 or 96 or 99 => "⛈",
        _ => "❓"
    };

    // 天気コード(数字)を画像ファイルの場所に変換する
    private static string GetWeatherImagePath(int code) {
        string file = code switch {
            0 => "sunny",
            1 => "mostly-sunny",
            2 => "partly-cloudy",
            3 => "cloudy",
            45 or 48 => "fog",
            51 or 53 or 55 or 56 or 57 => "drizzle",
            61 or 63 or 65 or 66 or 67 => "rain",
            71 or 73 or 75 or 77 or 85 or 86 => "snow",
            80 or 81 or 82 => "shower",
            95 or 96 or 99 => "thunder",
            _ => "unknown"
        };

        return $"pack://application:,,,/Assets/Icons/{file}.png";
    }

    // 天気コード(数字)を日本語に変換する
    private static string GetWeatherName(int code) => code switch {
        0 => "快晴",
        1 => "晴れ",
        2 => "一部曇り",
        3 => "曇り",
        45 or 48 => "霧",
        51 or 53 or 55 => "霧雨",
        56 or 57 => "凍る霧雨",
        61 or 63 or 65 => "雨",
        66 or 67 => "凍る雨",
        71 or 73 or 75 => "雪",
        77 => "雪あられ",
        80 or 81 or 82 => "にわか雨",
        85 or 86 => "にわか雪",
        95 => "雷雨",
        96 or 99 => "雹を伴う雷雨",
        _ => $"不明(コード{code})"
    };
}

// 表の1行分(1日分)のデータ
public class ForecastRow {
    public string IconPath { get; set; } = "";
    public string DateText { get; set; } = "";
    public string WeatherName { get; set; } = "";
    public string MaxText { get; set; } = "";
    public string MinText { get; set; } = "";
    public string RainText { get; set; } = "";
}