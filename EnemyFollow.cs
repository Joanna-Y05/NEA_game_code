using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI; //Unity AI scripting library

public class EnemyFollow : MonoBehaviour
{ 

    public bool TurnBased = false; //toggles to be true and false when switching between battle styles

    public GameObject CurrentEnemy;
    private NavMeshAgent nav;
    private Animator anim;
    private AnimatorStateInfo EnemyInfo;
    private float z; //z-axis (front)
    private float x; //x-axis (right)
    private float velocity; // value to use to see if the enemy is moving and therefore play a running animation
    public GameObject player;
    private float distance; // float value for distance between player and enemy
    private bool isAttacking = false; // this will be used for the animator to either make it attack or not
    public float attackRange = 2.0f; // this is the minimum distance from the player where it can attack
    public float RunDistance = 12.0f; // this is the maximum distance from the player where it will no longer follow

    // Start is called before the first frame update
    void Start()
    {
        nav = GetComponent<NavMeshAgent>(); //gets the navmesh agent component from the object it is attached to
        anim = GetComponent<Animator>(); // gets the animator component from the object it is attached to
    }

    // Update is called once per frame
    void Update()
    {
        if(player == null) // if i do not set the player it will find the player using the tag attached
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        x = nav.velocity.x; //sets x axis value (right)
        z = nav.velocity.z; // sets z axis value (forwards)
        velocity = x + z; // gets a resultant velocity from the 2 values

        //for animations check lesson 173

        distance = Vector3.Distance(transform.position, player.transform.position); // calculates the distance based on enemy and player positions

        if(distance < attackRange || distance > RunDistance) // to far to reach player or too close to player based on its attack radius
        {
            if(gameObject.CompareTag("placeholder") == true)
            {
                //nothing happens
            }
            else
            {
                nav.isStopped = true; // this stops the enemy from moving
                isAttacking = false;
                gameObject.tag = "enemy";
            }
            
        }
        else
        {
            if(gameObject .CompareTag("placeholder") == true)
            {
                //nothing happens
            }
            else
            {
                nav.isStopped = false; // this makes the enemy move along the nav mesh
                nav.destination = player.transform.position; // this moves the enemy towards the player position
                isAttacking = true;
                gameObject.tag = "CurrentEnemy";
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            InitiateBattle();
            
        }
        
    }

    public void InitiateBattle()
    {
        TurnBased = true;
        Debug.Log("turn based battle has started");
        
    }
}
