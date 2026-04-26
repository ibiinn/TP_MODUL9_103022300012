using System.Text.Json;

public class CovidConfig
{
    public string satuan_suhu { get; set; } = "celcius";
    public int batas_hari_deman { get; set; } = 14;
    public string pesan_ditolak { get; set; } = "Anda tidak diperbolehkan masuk ke dalam gedung ini";
    public string pesan_diterima { get; set; } = "Anda dipersilahkan untuk masuk ke dalam gedung ini";

    public static CovidConfig LoadConfig()
    {
        string filePath = "covid_config.json";

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            CovidConfig? config = JsonSerializer.Deserialize<CovidConfig>(json);

            if (config != null)
            {
                return config;
            }
        }

        CovidConfig defaultConfig = new CovidConfig();
        string defaultJson = JsonSerializer.Serialize(defaultConfig, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, defaultJson);

        return defaultConfig;
    }

    public void UbahSatuan()
    {
        if (satuan_suhu == "celcius")
        {
            satuan_suhu = "fahrenheit";
        }
        else
        {
            satuan_suhu = "celcius";
        }

        string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText("covid_config.json", json);
    }
}