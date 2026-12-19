using UnityEngine;

public class Sword : Weapon
{
    Animator weaponAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        weaponAnimator = transform.GetChild(0).GetComponent<Animator>();
        weaponAnimator.SetTrigger(_weaponAttacks[0].state.ToString());
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
