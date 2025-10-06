using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCtalktrigger : MonoBehaviour
{
    public GameObject dialogebox;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            dialogebox.SetActive(true);
        }
    }

}
