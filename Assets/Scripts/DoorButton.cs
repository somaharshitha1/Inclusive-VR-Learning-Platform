using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorButton : MonoBehaviour
{
    public Door door;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Custom method when the open button is being looked at
    public void LookAtOpen()
    {
        door.SlideDoor();
    }
    
    //Custom method for when the Exit-button is being looked at
    public void LookAtClose()
    {
        door.CloseDoor();
    }
}
