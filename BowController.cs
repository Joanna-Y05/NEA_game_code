using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowController : MonoBehaviour
{

    public string enemytag;
    public bowscript bow; //reference to the bowscript
    public float firepower = 10; //default firepower for this bow
    public float firespeed = 1; //default firespeed for this bow which i can change from the inspector


    // Start is called before the first frame update
    void Start()
    {
        bow.SetEnemyTag(enemytag);
        bow.Reload(); //when the game starts an arrow is loaded into the bow

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp("o") && bow.bowdrawn == true) //this is to fire the arrow if the bow is drawn and the 'o' key is released
        {
            firepower += Time.deltaTime * firespeed; //fire power is calculated based on firepower + the time in-game x firespeed
            
            bow.Fire(firepower); //calls the fire function to shoot the arrow
        }
        if(bow.bowdrawn == false) //resets the firepower 
        {
            firepower = 10;
           
        }

    }
}
