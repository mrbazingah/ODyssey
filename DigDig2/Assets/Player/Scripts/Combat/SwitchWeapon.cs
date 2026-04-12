using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwitchWeapon : MonoBehaviour
{
    [SerializeField] GameObject melee;
    [SerializeField] GameObject gun;
    [SerializeField] bool usingGun;
    [SerializeField] float switchDelay;

    bool isSwitching;

    void Start()
    {
        gun.SetActive(usingGun);
        melee.SetActive(!usingGun);
    }

    public void OnChangeWeapon(InputAction.CallbackContext context)
    {
        if (context.performed && !PauseMenu.instance.isPaused && !isSwitching)
        {
            StartCoroutine(SwitchWeaponDelay());
        }
    }

    IEnumerator SwitchWeaponDelay()
    {
        isSwitching = true;
        SwitchCurrentWeapon();

        yield return new WaitForSeconds(switchDelay);

        isSwitching = false;
    }

    void SwitchCurrentWeapon()
    {
        if (gun == null || melee == null) { return; }

        gun.GetComponent<PlayerShooting>().CancelReload();
        melee.GetComponent<PlayerMelee>().CancelAttack();

        usingGun = !usingGun;

        gun.SetActive(usingGun);
        melee.SetActive(!usingGun);
    }

    public bool GetUsingGun()
    {
        return usingGun;
    }
}