using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bowscript : MonoBehaviour
{
    public Animator anim; // allows references to the animatior for the player
    public Animator bowanim; // allows references to the animator for the bow
    public GameObject bow; // physical bow object
    public bool bowactive = false; // booleans for this script to work
    public bool bowdrawn = false;



    // Start is called before the first frame update
    void Start()
    {
        anim.SetInteger("equipped", 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (bowactive == false && Input.GetKeyDown("e")) // condition to equip the bow
        {
            anim.SetBool("bowequip", true);
            bow.SetActive(true); //sets the bow active
            bowactive = true;
            anim.SetInteger("equipped", 1);

        }

        else if (bowactive == true && Input.GetKeyDown("e")) // condition to un-equip the bow
        {
            anim.SetBool("bowequip", false);
            bow.SetActive(false); //sets the bow inactive
            bowactive = false;
            anim.SetInteger("equipped", 0);

        }

        if (bowactive == true && Input.GetKeyDown("o")) // condition to draw the bow
        {
            bowanim.SetBool("drawn", true);
            anim.SetBool("bowdrawn", true);
            bowdrawn = true;
            
        }

        if (bowdrawn == false) // condition to reset the arrow shot parameter once the bow has been drawn and shot
        {
            anim.SetBool("arrowshot", false);
        }

    }


    //for arrow shooting
    [SerializeField]// this allows the variable to be seen in the inspector
    private float reloadtime = 1f; // this is the speed for which the coroutine will wait for
    [SerializeField]
    private arrowScript arrowprefab; //this is for the arrow prefab which will create a new
    //arrow when the reload function is called

    [SerializeField]
    private Transform spawnpoint; // this is where the arrow will spawn from

    private arrowScript currentArrow; //this is a reference to the script i made for the arrow which will
    // be carried by whichever arrow is currently in the scene
    private string enemytag;

    private bool isReloading = false;

    public static bool fired = false;


    public void SetEnemyTag(string enemytag)
    {
        this.enemytag = enemytag;
    }

    public void Reload()
    {
        if (isReloading || currentArrow != null) return;
        Debug.Log("reload function has been called");
        isReloading = true;
        StartCoroutine(ReloadArrow());
    }

    public IEnumerator ReloadArrow()
    {
        yield return new WaitForSeconds(reloadtime); // makes Unity wait for the time specified
        currentArrow = Instantiate(arrowprefab, spawnpoint); // makes a clone of the arrow prefab in the spawn location specified
        currentArrow.transform.localPosition = Vector3.zero; // sets the new arrow to have zero transform in all directions
        currentArrow.SetEnemyTag(enemytag);
        anim.SetBool("bowdrawn", false); //resets the bow drawn animator parameter
        bowdrawn = false;
        bowanim.SetBool("drawn", false); // resets the bow's animator controller
        isReloading = false;
        anim.SetBool("arrowshot", false);
        Debug.Log("arrow reloaded"); //line in the console to tell me when this has been called for playtesting
        LineRenderer.enabled = false; //sets the trajectory line to be disabled
        fired = false;
        
    }

    public void Fire(float firepower)
    {
        anim.SetBool("arrowshot", true); //starts the arrow shot animation
        Debug.Log("firing arrow"); // line in console to show this function is running
        if(isReloading || currentArrow == null) return; // if the bow is reloading or the current arrow is not equal to anything, it will stop this function
        //var force = spawnpoint.TransformDirection(Vector3.forward * firepower);
        fired = true;
        DrawProjection(); //this calls the function to draw the trajectory of the arrow
        currentArrow.Fly(firepower); // this calls the fly function on the arrow to make it move
        currentArrow = null; // sets the current arrow to be 
        Reload();

    }

    /*public bool isReady()
    {
        return (!isReloading && currentArrow == null);
    }*/


    //for line render of trajectory
    [SerializeField]
    private LineRenderer LineRenderer; //makes a lineRenderer field in the inspector

    [Header("Display Controls")] // shows the controls of the linerenderer so i can see what is happening
    [SerializeField]
    [Range(10, 100)]
    private int LinePoints = 25; // states the increments of points on the line
    [SerializeField]
    [Range(0.01f, 0.25f)]
    private float TimeBetweenPoints = 0.1f; //states the time between each point (the space between)

    public GameObject player; //reference to the player gameobject


   float firespeed = 400f; // not to be mistaken for the firespeed value of the arrow, specifically for the speed
    // of the trejectory line



    private void DrawProjection() //function to draw the trajectory of the arrow
    {
        LineRenderer.enabled = true; //this enables the line render to show it
        LineRenderer.positionCount = Mathf.CeilToInt(LinePoints / TimeBetweenPoints) + 1;
        Vector3 startPosition = spawnpoint.position; //sets the starting position of the line
        Vector3 startVelocity = -firespeed * player.transform.right / 2; //sets where the velocity should start from
        int i = 0; //to increment the for loop
        LineRenderer.SetPosition(i, startPosition);
        for (float time = 0; time < LinePoints; time += TimeBetweenPoints) //for loop to draw the line for each point
        {
            i++;
            Vector3 point = startPosition + time * startVelocity;
            point.y = startPosition.y + startVelocity.y * time + (Physics.gravity.y / 2f * time * time);

            LineRenderer.SetPosition(i, point); //draws a new point on the line and then repeats

        }


    }


}
