using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawningScript : MonoBehaviour
{
    public GameObject[] enemies; //allows population of enemy prefabs in the inspector
    public Transform[] spawnPoints; //allows population of all the spawn points under a spawning location in the inspector

    private bool canSpawn = true; //boolean to see if enemies can spawn or not

    // Update is called once per frame
    void Update()
    {
        if(PlayerData.EnemiesInGame <= 0)
        {
            if(canSpawn == false)
            {
                canSpawn = true; // if there are 0 enemies in game they can spawn
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) //if player enters the spawning collider
        {
            if(canSpawn == true)
            {
                canSpawn = false;
                for(int i = 0; i < enemies.Length; i++) //spawns enemies to each of the points
                {
                    Instantiate(enemies[i], spawnPoints[i].position, spawnPoints[i].rotation);
                    PlayerData.EnemiesInGame++; //increments amount of enemies in game 
                }
            }
        }
    }
}
