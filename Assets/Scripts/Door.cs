using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    private Vector3 targetPosition;

    public Vector3 SidePosition;

    public Vector3 closedPosition;
    // Start is called before the first frame update
    void Start()
    {
        // set the private variable(targetposition) to the doors actual starting position which is transform position
        targetPosition = transform.position; 
        
        // set the closed position to the doors actual starting position
        closedPosition = targetPosition;
        
    }

    // Update is called once per frame
    void Update()
    {
        //Animation using LEPR to movee the doors current position to the target position
       transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime); 
    }

    // custom method to change the doors target position to side position

    public void SlideDoor(){
     //  if(transform.position == targetPosition){
            targetPosition = SidePosition;
   }

   // Custom method to change the doors traget position to the closed position
   public void CloseDoor(){
    // if(transform.position == targetPosition){
            targetPosition = closedPosition;
   }
}
