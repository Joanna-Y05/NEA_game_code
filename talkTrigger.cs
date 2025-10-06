using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class talkTrigger : MonoBehaviour
{
    public GameObject TextBox;
    public GameObject dialog;
    public GameObject shopUI;


    public void OnTriggerEnter(Collider other)
    {
        TextBox.SetActive(true);
        
            dialog.SetActive(true);
        
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TextBox.SetActive(false);
            dialog.SetActive(false);
        }
    }

    public void OpenShop()
    {
        shopUI.SetActive(true);
    }
}
