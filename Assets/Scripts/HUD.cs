using TMPro;
using UnityEngine;

// Updates the on-screen text every frame. Put this on the HUD canvas.
public class HUD : MonoBehaviour
{
    [Header("Data sources")]
    [SerializeField] Health playerHealth;
    [SerializeField] Gun gun;
    [SerializeField] WaveSpawner spawner;

    [Header("Text elements")]
    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text ammoText;
    [SerializeField] TMP_Text waveText;
    [SerializeField] TMP_Text killsText;

    void Update()
    {
        if (playerHealth != null && healthText != null)
        {
            healthText.text = $"Health: {Mathf.CeilToInt(playerHealth.Current)}";
        }

        if (gun != null && ammoText != null)
        {
            ammoText.text = gun.IsReloading
                ? "Reloading..."
                : $"Ammo: {gun.AmmoInMag} / {gun.ReserveAmmo}";
        }

        if (spawner != null)
        {
            if (waveText != null)
            {
                waveText.text = spawner.CurrentWave == 0
                    ? "Get ready..."
                    : $"Wave {spawner.CurrentWave}";
            }

            if (killsText != null)
            {
                killsText.text = $"Kills: {spawner.TotalKills}";
            }
        }
    }
}
