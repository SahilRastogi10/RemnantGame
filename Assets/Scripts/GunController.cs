using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;   // KEEP
// REMOVE using System.Diagnostics;

public class GunController : MonoBehaviour
{
    [Header("Gun Settings")]
    public bool isAutomatic = true;
    public int damage = 10;
    public float fireRate = 10f;
    public float gunRange = 100f;
    public LayerMask shootableMask;

    [Header("Ammo Settings")]
    public int maxAmmo = 30;
    public float reloadTime = 1.5f;
    private int currentAmmo;
    private bool isReloading = false;

    [Header("Effects")]
    public ParticleSystem muzzleFlash;
    public AudioSource gunSound;

    [Header("References")]
    public Animator playerAnimator;

    private int shootTriggerHash = Animator.StringToHash("Shoot");
    private float nextFireTime = 0f;

    void Start()
    {
        currentAmmo = maxAmmo;
    }

    void OnEnable()
    {
        isReloading = false;
    }

    void Update()
    {
        if (isReloading) return;

        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame && currentAmmo < maxAmmo)
        {
            StartCoroutine(Reload());
            return;
        }

        bool shootInput = isAutomatic
            ? Mouse.current.leftButton.isPressed
            : Mouse.current.leftButton.wasPressedThisFrame;

        if (shootInput && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + (1f / fireRate);
            Shoot();
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        UnityEngine.Debug.Log("Reloading...");

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;
        UnityEngine.Debug.Log("Reload Complete! Ammo: " + currentAmmo);
    }

    void Shoot()
    {
        currentAmmo--;

        if (muzzleFlash != null) muzzleFlash.Play();
        if (gunSound != null) gunSound.Play();

        if (playerAnimator != null)
            playerAnimator.SetTrigger(shootTriggerHash);

        RaycastHit hit;
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out hit, gunRange, shootableMask))
        {
            if (hit.transform.CompareTag("Enemy"))
            {
                hit.transform.GetComponent<Boss1ZombieAI>()?.TakeDamage(damage);
                hit.transform.GetComponent<ZombieAI>()?.TakeDamage(damage);
                hit.transform.GetComponent<FlyingChaser>()?.TakeDamage(damage);
                hit.transform.GetComponent<HeavyZombie>()?.TakeDamage(damage);
            }
        }
    }
}
