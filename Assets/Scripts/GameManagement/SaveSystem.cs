
using System.IO;
using UnityEngine;

// Oyuncu kayýtlarýný JSON dosyalarýnda saklar ve yükler.
public static class SaveSystem
{
    // Ana kayýt dosyasýnýn adý.
    private const string MainFileName = "playerdata.json";

    // Yedek kayýt dosyasýnýn adý.
    private const string BackupFileName = "playerdata_backup.json";

    // Kayýt dosyalarýnýn bulunduðu klasör.
    private static string SaveFolder =>
        Application.persistentDataPath;

    // Ana kayýt dosyasýnýn tam yolu.
    private static string MainFilePath =>
        Path.Combine(SaveFolder, MainFileName);

    // Yedek kayýt dosyasýnýn tam yolu.
    private static string BackupFilePath =>
        Path.Combine(SaveFolder, BackupFileName);

    // Oyuncu verilerini JSON olarak kaydeder ve sonucu bildirir.
    public static bool Save(PlayerSaveData data)
    {
        if (data == null)
        {
            Debug.LogError("Kaydedilecek oyuncu verisi boþ!");
            return false;
        }

        try
        {
            // Oyuncu verilerini okunabilir JSON metnine dönüþtürür.
            string json = JsonUtility.ToJson(data, true);

            // Mevcut ana kayýt varsa önce yedeðini oluþturur.
            if (File.Exists(MainFilePath))
            {
                File.Copy(MainFilePath, BackupFilePath, true);
            }

            // Yeni kayýt verisini ana dosyaya yazar.
            File.WriteAllText(MainFilePath, json);

            Debug.Log("Oyuncu verileri kaydedildi.");
            return true;
        }
        catch (System.Exception exception)
        {
            // Kayýt sýrasýnda oluþan hatayý Console'a bildirir.
            Debug.LogError("Kayýt hatasý: " + exception.Message);
            return false;
        }
    }

    // Oyuncu verilerini ana dosyadan veya yedekten yükler.
    public static PlayerSaveData Load()
    {
        // Önce ana kayýt dosyasýný denemeye çalýþýr.
        PlayerSaveData data = TryLoadFile(MainFilePath);

        if (data != null)
        {
            Debug.Log("Ana kayýt dosyasý yüklendi.");
            return data;
        }

        // Ana dosya okunamazsa yedek dosyayý dener.
        data = TryLoadFile(BackupFilePath);

        if (data != null)
        {
            Debug.LogWarning("Yedek kayýt dosyasý yüklendi.");
            return data;
        }

        // Ýki dosya da kullanýlamýyorsa yeni kayýt oluþturur.
        Debug.Log("Kayýt bulunamadý. Yeni oyuncu verisi oluþturuldu.");
        return new PlayerSaveData();
    }

    // Belirtilen dosyayý okuyup oyuncu verisine dönüþtürür.
    private static PlayerSaveData TryLoadFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        try
        {
            // Dosyanýn içindeki JSON metnini okur.
            string json = File.ReadAllText(filePath);

            // JSON metnini oyuncu veri sýnýfýna dönüþtürür.
            PlayerSaveData data =
                JsonUtility.FromJson<PlayerSaveData>(json);

            return data;
        }
        catch (System.Exception exception)
        {
            // Dosya okunamazsa hatayý bildirir ve diðer dosyayý denemeye izin verir.
            Debug.LogWarning(
                "Kayýt dosyasý okunamadý: " + exception.Message
            );

            return null;
        }
    }
}
