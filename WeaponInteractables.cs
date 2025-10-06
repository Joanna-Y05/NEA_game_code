using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponInteractables : MonoBehaviour
{
    public static bool flute = false;
    public static bool brassflute = false;

    public bool fluteitem;
    public bool brassfluteitem;

    public GameObject weaponbutton;
   

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if( fluteitem == true)
            {
                flute = true;
                weaponbutton.SetActive(true);
                Destroy(gameObject);
            }
            if(brassfluteitem == true)
            {
                brassflute = true;
                weaponbutton.SetActive(true);
                Destroy(gameObject);
            }

            
        }
    }

    
}
