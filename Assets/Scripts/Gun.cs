using UnityEngine;
using UnityEngine.InputSystem;

// Hitscan gun. Put this on the SAME GameObject as the PlayerInput component
// (the FirstPersonPlayer root) so the OnFire / OnReload messages reach it.
public class Gun : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform shootOrigin;          // drag the player's Camera here
    [SerializeField] SoundEffectPlayer soundPlayer;  // from your AudioManager (optional)
    [SerializeField] ParticleSystem muzzleFlash;     // optional

    [Header("Stats")]
    [SerializeField] float damage = 25f;
    [SerializeField] float range = 100f;
    [SerializeField] float shotsPerSecond = 6f;
    [SerializeField] bool automatic = true;
    [SerializeField] int magazineSize = 12;
    [SerializeField] int reserveAmmo = 60;
    [SerializeField] float reloadTime = 1.5f;
    [SerializeField] LayerMask hitMask = ~0;

    [Header("Sounds (optional)")]
    [SerializeField] AudioClip shotSound;
    [SerializeField] AudioClip reloadSound;
    [SerializeField] AudioClip emptySound;

    // Read these from your HUD.
    public int AmmoInMag { get; private set; }
    public int ReserveAmmo => reserveAmmo;
    public bool IsReloading { get; private set; }

    SimpleTimer fireTimer;
    SimpleTimer reloadTimer;
    bool triggerHeld;

    void Awake()
    {
        if (shootOrigin == null)
        {
            Debug.LogError("Gun: assign the Camera to Shoot Origin.", this);
            enabled = false;
            return;
        }

        AmmoInMag = magazineSize;
        fireTimer = new SimpleTimer(1f / shotsPerSecond);
        fireTimer.Tick(fireTimer.Duration); // start ready to fire
        reloadTimer = new SimpleTimer(reloadTime);
    }

    void Update()
    {
        // Read the left mouse button directly (no Input Action needed for firing).
        triggerHeld = Mouse.current != null && Mouse.current.leftButton.isPressed;

        fireTimer.Tick(Time.deltaTime);

        if (IsReloading)
        {
            reloadTimer.Tick(Time.deltaTime);
            if (reloadTimer.IsFinished)
            {
                FinishReload();
            }
            return;
        }

        if (triggerHeld && fireTimer.IsFinished)
        {
            Shoot();
            if (!automatic)
            {
                triggerHeld = false;
            }
        }
    }

    void Shoot()
    {
        if (Time.timeScale == 0f) return; // ignore clicks on the pause menu

        fireTimer.Reset();

        if (AmmoInMag <= 0)
        {
            if (soundPlayer != null && emptySound != null) soundPlayer.PlaySoundEffect(emptySound);
            StartReload(); // auto-reload when empty
            return;
        }

        AmmoInMag--;
        Debug.Log($"Shot fired. Ammo left in mag: {AmmoInMag}"); // temporary debug line

        if (muzzleFlash != null) muzzleFlash.Play();
        if (soundPlayer != null && shotSound != null) soundPlayer.PlaySoundEffect(shotSound);

        if (Physics.Raycast(shootOrigin.position, shootOrigin.forward, out RaycastHit hit,
                range, hitMask, QueryTriggerInteraction.Ignore))
        {
            Health target = hit.collider.GetComponentInParent<Health>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }
    }

    void StartReload()
    {
        if (IsReloading || AmmoInMag >= magazineSize || reserveAmmo <= 0) return;

        IsReloading = true;
        reloadTimer.Reset();
        if (soundPlayer != null && reloadSound != null) soundPlayer.PlaySoundEffect(reloadSound);
    }

    void FinishReload()
    {
        int needed = magazineSize - AmmoInMag;
        int taken = Mathf.Min(needed, reserveAmmo);
        AmmoInMag += taken;
        reserveAmmo -= taken;
        IsReloading = false;
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo += amount;
    }

    // --- Input System messages (PlayerInput set to "Send Messages") ---
    // Firing is read from the mouse in Update(); only Reload uses an Input Action.

    void OnReload(InputValue value)
    {
        if (value.isPressed)
        {
            StartReload();
        }
    }

    void OnDisable()
    {
        triggerHeld = false;
    }
}
