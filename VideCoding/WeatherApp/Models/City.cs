namespace WeatherApp;

// 都市1つ分の情報(名前・緯度・経度)
public record City(string Name, double Latitude, double Longitude) {
    // 画面の選択肢に表示するとき、都市名がそのまま出るようにする
    public override string ToString() => Name;

    // 選べる都市の一覧(先頭が起動時に選ばれる都市)
    public static readonly IReadOnlyList<City> All = new List<City>
    {
        new("東京", 35.6762, 139.6503),
        new("札幌", 43.0618, 141.3545),
        new("仙台", 38.2682, 140.8719),
        new("名古屋", 35.1815, 136.9066),
        new("大阪", 34.6937, 135.5023),
        new("福岡", 33.5904, 130.4017),
        new("那覇", 26.2124, 127.6809),
    };
}