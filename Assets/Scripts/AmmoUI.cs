
using UnityEngine;
using TMPro;

public class AmmoUI : MonoBehaviour
{
    [Header("References")]
    public GunController gunController;
    public TMP_Text ammoText;
    public TMP_Text reloadText;

    void Update()
    {
        if (gunController == null)
            return;

        // Update ammunition display.
        if (ammoText != null)
        {
            ammoText.text =
                gunController.CurrentAmmo + " / " +
                gunController.ReserveAmmo;
        }

        // Show reload indicator only while reloading.
        if (reloadText != null)
        {
            reloadText.gameObject.SetActive(
                gunController.IsReloading
            );
        }
    }
}
