using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour
{
    public Image weaponImage;
    public Pawn pawnToTrack;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateWeaponImage();
    }

    private void UpdateWeaponImage()
    {
       if (pawnToTrack != null && pawnToTrack.weapon != null && pawnToTrack.weapon.icon != null)
        {
            weaponImage.enabled = true;
            weaponImage.sprite = pawnToTrack.weapon.icon;
        } else
        {
            weaponImage.enabled = false;
        }
    }
}
