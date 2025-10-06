using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraTransition : MonoBehaviour
{
    public GameObject mainCameraBrain;
    public GameObject BlendCamera;


    void OnTriggerEnter(Collider other) // Unity function for detecting collisions with the collider component of the object attached
    {
        if (other.CompareTag("Player")) // conditional statement to check if the collider detected has a tag called "player" - this
        {                               //is to make it so that the player is the only object that triggers the camera transition
            mainCameraBrain.SetActive(false);
            BlendCamera.SetActive(true);
        }

    }

    void OnTriggerExit(Collider other) // Unity function which detects when an entered collider leaves the collider component of the object attached
    {
        if (other.CompareTag("Player"))
        {
            mainCameraBrain.SetActive(true); //sets the main camera back to the active camera
            BlendCamera.SetActive(false);
        }

    }
}
