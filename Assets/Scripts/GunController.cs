
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform cameraTransform;
    public Transform muzzlePoint;
    public GameObject bulletPrefab;

    [Header("Gun Animations")]
    public GunRecoil gunRecoil;
    public PistolSlide pistolSlide;
    public PistolHammer pistolHammer;
    public PistolTrigger pistolTrigger;
    public MuzzleFlash muzzleFlash;
    public PistolMagazineReload magazineReload;

    [Header("Gun Position")]
    public float sideOffset = 0.55f;
    public float heightOffset = 0.25f;
    public float forwardOffset = 0f;

    [Header("Shooting")]
    public float shootRange = 100f;
    public float fireRate = 0.2f;

    [Header("Ammunition")]
    public int magazineSize = 15;
    public int reserveAmmo = 90;
    public float reloadTime = 1.5f;
    public KeyCode reloadKey = KeyCode.R;

    private int currentAmmo;
    private float nextFireTime;
    private Camera aimCamera;
    private bool isReloading;

    private Coroutine reloadCoroutine;

    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;
    public int MagazineSize => magazineSize;
    public bool IsReloading => isReloading;

    void Start()
    {
        currentAmmo = magazineSize;

        if (cameraTransform != null)
            aimCamera = cameraTransform.GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (player == null || cameraTransform == null)
            return;

        // Keep the gun beside the sphere.
        Vector3 cameraRight = cameraTransform.right;
        cameraRight.y = 0f;
        cameraRight.Normalize();

        transform.position =
            player.position
            + cameraRight * sideOffset
            + Vector3.up * heightOffset
            + cameraTransform.forward * forwardOffset;

        // Keep the gun upright while aiming.
        transform.rotation = Quaternion.LookRotation(
            cameraTransform.forward,
            Vector3.up
        );

        // Reload input.
        if (Input.GetKeyDown(reloadKey))
        {
            Reload();
        }

        // Prevent shooting while reloading.
        if (isReloading)
            return;

        // Shooting input.
        if (Input.GetMouseButton(0) &&
            Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (currentAmmo <= 0)
            return;

        if (bulletPrefab == null ||
            muzzlePoint == null ||
            aimCamera == null)
        {
            Debug.LogWarning(
                "GunController: Assign the bullet prefab, " +
                "muzzle point, and camera."
            );
            return;
        }

        // Aim through the center of the crosshair.
        Ray ray = aimCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        Vector3 aimPoint =
            ray.origin + ray.direction * shootRange;

        // Find the nearest target, ignoring the player.
        RaycastHit[] hits = Physics.RaycastAll(ray, shootRange);

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == player ||
                hit.transform.IsChildOf(player))
            {
                continue;
            }

            aimPoint = hit.point;
            break;
        }

        // Aim from the muzzle toward the crosshair target.
        Vector3 direction =
            (aimPoint - muzzlePoint.position).normalized;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion bulletRotation =
            Quaternion.LookRotation(direction);

        // Spawn the projectile.
        Instantiate(
            bulletPrefab,
            muzzlePoint.position,
            bulletRotation
        );

        // Consume one round.
        currentAmmo--;

        // Play gun recoil.
        if (gunRecoil != null)
            gunRecoil.ApplyRecoil();

        // Lock the slide back when the last bullet is fired.
        if (pistolSlide != null)
        {
            if (currentAmmo == 0)
            {
                pistolSlide.LockBack();
            }
            else
            {
                pistolSlide.PlaySlide();
            }
        }

        // Animate the hammer.
        if (pistolHammer != null)
            pistolHammer.PlayHammer();

        // Animate the trigger.
        if (pistolTrigger != null)
            pistolTrigger.PlayTrigger();

        // Play muzzle flash.
        if (muzzleFlash != null)
            muzzleFlash.PlayFlash();
    }

    public void Reload()
    {
        // Don't reload if already reloading.
        if (isReloading)
            return;

        // Don't reload a full magazine.
        if (currentAmmo >= magazineSize)
            return;

        // Don't reload without reserve ammunition.
        if (reserveAmmo <= 0)
            return;

        reloadCoroutine = StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        isReloading = true;

        // Play the physical magazine replacement.
        if (magazineReload != null)
        {
            yield return StartCoroutine(
                magazineReload.PlayReload(reloadTime)
            );
        }
        else
        {
            yield return new WaitForSeconds(reloadTime);
        }

        // The old magazine is discarded.
        // Load a completely fresh magazine.
        int ammoToLoad = Mathf.Min(magazineSize, reserveAmmo);

        currentAmmo = ammoToLoad;
        reserveAmmo -= ammoToLoad;

        // Release the slide after the new magazine is inserted.
        if (pistolSlide != null)
        {
            pistolSlide.ReleaseSlide();
        }

        isReloading = false;
        reloadCoroutine = null;
    }
}
