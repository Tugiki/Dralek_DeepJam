using UnityEngine;
using System.Collections.Generic;

// Silahlarýn kilit, satýn alma ve seçim iþlemlerini yönetir.
[DefaultExecutionOrder(-100)]
public class WeaponManager : MonoBehaviour
{
    [Header("Silah Tanýmlarý")]
    [SerializeField] private WeaponData[] weapons;

    // Kayýtlý silahlara dýþarýdan eriþim saðlar.
    public WeaponData[] Weapons => weapons;

    // Seçili silahý tutar.
    public WeaponData SelectedWeapon { get; private set; }

    // Merkezi kayýt verisine eriþir.
    private PlayerSaveData SaveData =>
        GameDataManager.Instance != null
        ? GameDataManager.Instance.SaveData
        : null;

    private void Start()
    {
        InitializeWeapons();
    }

    // Baþlangýç silahlarýný açar ve kayýtlý seçimi yükler.
    private void InitializeWeapons()
    {
        if (SaveData == null || weapons == null)
        {
            Debug.LogError("Silah sistemi baþlatýlamadý!");
            return;
        }

        bool changed = false;

        if (SaveData.unlockedWeaponIds == null)
        {
            SaveData.unlockedWeaponIds = new List<string>();
            changed = true;
        }

        // Varsayýlan olarak açýk olan silahlarý kayda ekler.
        foreach (WeaponData weapon in weapons)
        {
            if (!IsWeaponRegistered(weapon))
                continue;

            if (weapon.unlockedByDefault &&
                !IsWeaponUnlocked(weapon.weaponId))
            {
                SaveData.unlockedWeaponIds.Add(weapon.weaponId);
                changed = true;
            }
        }

        // Kayýtlý silahý bulur.
        SelectedWeapon = FindWeapon(SaveData.selectedWeaponId);

        // Geçerli bir seçim yoksa ilk açýk silahý seçer.
        if (SelectedWeapon == null ||
            !IsWeaponUnlocked(SelectedWeapon.weaponId))
        {
            SelectedWeapon = null;

            foreach (WeaponData weapon in weapons)
            {
                if (IsWeaponRegistered(weapon) &&
                    IsWeaponUnlocked(weapon.weaponId))
                {
                    SelectedWeapon = weapon;
                    break;
                }
            }

            SaveData.selectedWeaponId =
                SelectedWeapon != null
                ? SelectedWeapon.weaponId
                : "";

            changed = true;
        }

        // Yalnýzca kayýt deðiþtiðinde dosyaya yazar.
        if (changed && !GameDataManager.Instance.SaveGame())
        {
            Debug.LogError("Baþlangýç silahlarý kaydedilemedi!");
        }
    }

    // Kimliðine göre silah verisini bulur.
    public WeaponData FindWeapon(string weaponId)
    {
        if (weapons == null ||
            string.IsNullOrWhiteSpace(weaponId))
        {
            return null;
        }

        foreach (WeaponData weapon in weapons)
        {
            if (weapon != null &&
                weapon.weaponId == weaponId)
            {
                return weapon;
            }
        }

        return null;
    }

    // Silahýn geçerli ve kayýtlý bir taným olduðunu kontrol eder.
    public bool IsWeaponRegistered(WeaponData weapon)
    {
        return weapon != null &&
               FindWeapon(weapon.weaponId) == weapon;
    }

    // Silahýn oyuncu tarafýndan açýlýp açýlmadýðýný kontrol eder.
    public bool IsWeaponUnlocked(string weaponId)
    {
        return SaveData != null &&
               SaveData.unlockedWeaponIds != null &&
               SaveData.unlockedWeaponIds.Contains(weaponId);
    }

    // Silahýn satýn alýnabilir olup olmadýðýný kontrol eder.
    public bool CanUnlockWeapon(WeaponData weapon)
    {
        if (SaveData == null ||
            !IsWeaponRegistered(weapon) ||
            IsWeaponUnlocked(weapon.weaponId))
        {
            return false;
        }

        int cost = Mathf.Max(0, weapon.unlockCost);

        return SaveData.coins >= cost;
    }

    // Silahý satýn alýr ve kalýcý olarak kaydeder.
    public bool TryUnlockWeapon(WeaponData weapon)
    {
        if (!CanUnlockWeapon(weapon))
            return false;

        if (SaveData.unlockedWeaponIds == null)
        {
            SaveData.unlockedWeaponIds = new List<string>();
        }

        int cost = Mathf.Max(0, weapon.unlockCost);
        int previousCoins = SaveData.coins;

        SaveData.coins -= cost;
        SaveData.unlockedWeaponIds.Add(weapon.weaponId);

        // Coin ve silah bilgilerini birlikte kaydeder.
        if (!GameDataManager.Instance.SaveGame())
        {
            // Kayýt baþarýsýzsa iþlemi geri alýr.
            SaveData.coins = previousCoins;
            SaveData.unlockedWeaponIds.Remove(weapon.weaponId);

            return false;
        }

        return true;
    }

    // Açýlmýþ bir silahý seçer.
    public bool SelectWeapon(WeaponData weapon)
    {
        if (SaveData == null ||
            !IsWeaponRegistered(weapon) ||
            !IsWeaponUnlocked(weapon.weaponId))
        {
            return false;
        }

        // Zaten seçili olan silahý tekrar kaydetmez.
        if (SelectedWeapon == weapon &&
            SaveData.selectedWeaponId == weapon.weaponId)
        {
            return true;
        }

        string previousId = SaveData.selectedWeaponId;

        SaveData.selectedWeaponId = weapon.weaponId;

        if (!GameDataManager.Instance.SaveGame())
        {
            // Kayýt baþarýsýzsa önceki seçimi korur.
            SaveData.selectedWeaponId = previousId;
            return false;
        }

        SelectedWeapon = weapon;

        return true;
    }
}