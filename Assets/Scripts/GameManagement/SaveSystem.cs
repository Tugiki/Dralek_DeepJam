using System.IO;
using UnityEngine;

// Oyuncunun kalýcý verilerini dosyaya kaydeder ve yükler.
public static class SaveSystem
{
    // Kayýt dosyalarýnýn isimleri.
    private const string MainFileName = "playerdata.json";
    private const string BackupFileName = "playerdata_backup.json";
    private const string TempFileName = "playerdata_temp.json";

    // Kayýt dosyalarýnýn bulunduðu klasör.
    private static string SaveFolder => Application.persistentDataPath;

    // Kayýt dosyalarýnýn tam konumlarý.
    private static string MainFilePath =>
        Path.Combine(SaveFolder, MainFileName);

    private static string BackupFilePath =>
        Path.Combine(SaveFolder, BackupFileName);

    private static string TempFilePath =>
        Path.Combine(SaveFolder, TempFileName);

    // Oyuncu verilerini güvenli þekilde kaydeder.
    public static bool Save(PlayerSaveData data)
    {
        if (data == null)
        {
            Debug.LogError("Kaydedilecek oyuncu verisi boþ!");
            return false;
        }

        try
        {
            // Kayýt klasörünün mevcut olmasýný saðlar.
            Directory.CreateDirectory(SaveFolder);

            // Oyuncu verilerini JSON biçimine dönüþtürür.
            string json = JsonUtility.ToJson(data, true);

            // Önce geçici kayýt dosyasýný oluþturur.
            File.WriteAllText(TempFilePath, json);

            if (File.Exists(MainFilePath))
            {
                // Ana kayýt dosyasýnýn okunabilirliðini kontrol eder.
                bool mainFileValid =
                    TryLoadFile(MainFilePath) != null;

                // Ana kayýt geçerliyse eski kaydý yedekler.
                // Geçersizse mevcut yedek dosyayý korur.
                File.Replace(
                    TempFilePath,
                    MainFilePath,
                    mainFileValid ? BackupFilePath : null
                );
            }
            else
            {
                // Ýlk kayýt dosyasýný oluþturur.
                File.Move(TempFilePath, MainFilePath);
            }

            Debug.Log("Oyuncu verileri kaydedildi!");

            return true;
        }
        catch (System.Exception exception)
        {
            Debug.LogError("Kayýt hatasý: " + exception.Message);

            return false;
        }
        finally
        {
            // Ýþlem sonrasýnda kalan geçici dosyayý temizler.
            try
            {
                if (File.Exists(TempFilePath))
                {
                    File.Delete(TempFilePath);
                }
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning(
                    "Geçici kayýt dosyasý temizlenemedi: " +
                    exception.Message
                );
            }
        }
    }

    // Oyuncunun kalýcý kayýt verilerini yükler.
    public static PlayerSaveData Load()
    {
        // Öncelikle ana kayýt dosyasýný yüklemeyi dener.
        PlayerSaveData data = TryLoadFile(MainFilePath);

        if (data != null)
        {
            Debug.Log("Ana kayýt dosyasý yüklendi.");
            return data;
        }

        // Ana kayýt yüklenemezse yedek dosyayý kullanýr.
        data = TryLoadFile(BackupFilePath);

        if (data != null)
        {
            Debug.LogWarning("Yedek kayýt dosyasý yüklendi.");
            return data;
        }

        // Kullanýlabilir kayýt bulunamazsa yeni veri oluþturur.
        Debug.Log("Kayýt bulunamadý. Yeni oyuncu verisi oluþturuldu.");

        return new PlayerSaveData();
    }

    // Belirtilen kayýt dosyasýný okumayý dener.
    private static PlayerSaveData TryLoadFile(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            return JsonUtility.FromJson<PlayerSaveData>(json);
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning(
                "Kayýt dosyasý okunamadý: " + exception.Message
            );

            return null;
        }
    }
}