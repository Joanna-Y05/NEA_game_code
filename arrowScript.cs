using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrowScript : MonoBehaviour
{ 

    [SerializeField]
    private float torque = 1;

    [SerializeField]
    private Rigidbody rigidbody;

    private string enemytag;

    private bool didHit;
  

    public void SetEnemyTag(string enemytag)
    {
        this.enemytag = enemytag;

    }

    public void Fly(float firepower) // function to make the arrow fly from bow
    {// it takes in the float paramter 'firepower'
       
        rigidbody.isKinematic = false; // this stops the arrow from being affected from other object's physics
        rigidbody.AddForce(transform.up * firepower, ForceMode.Impulse); // to add force in the forward direction relative to the arrow
        rigidbody.AddTorque(transform.right * torque); // adds torque to the arrow to make it spin (to simulate real life physics)
        transform.SetParent(null); // stops the arrow being a child of the spawn location so it will not move with the player when launched
        Debug.Log("arrow has been shot"); // for testing purposes
    }

    void OnTriggerEnter(Collider collider)
    {
        if (didHit) return;
        didHit = true;


        if(collider.CompareTag("Player") == false)
        {
            rigidbody.velocity = Vector3.zero;
            rigidbody.angularVelocity = Vector3.zero;
            rigidbody.isKinematic = true;
            transform.SetParent(collider.transform);
        }

    }


  

}
