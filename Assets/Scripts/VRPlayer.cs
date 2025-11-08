using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VRPlayer : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;
        
        if (Input.GetButtonDown("Fire1")){
           Debug.Log("Player has clicked the VR Headset");

            if(Physics.Raycast(transform.position, transform.forward, out hit)) {
            if (hit.transform.tag == "Open"){
                hit.transform.GetComponent<DoorButton>().LookAtOpen();
                hit.transform.GetComponent<Teleporter>().Teleport_Open(); 

            }else if (hit.transform.tag == "Close"){
                hit.transform.GetComponent<DoorButton>().LookAtClose();
                hit.transform.GetComponent<Teleporter>().Teleport_Close();
            }
            else if (hit.transform.tag == "T_Q_ND"){
                hit.transform.GetComponent<Teleporter>().T_Q_ND();
            }
             else if (hit.transform.tag == "T_V_ND"){
                hit.transform.GetComponent<Teleporter>().T_V_ND();
            }
            else if (hit.transform.tag == "T_Q_D"){
                hit.transform.GetComponent<Teleporter>().T_Q_D();
            }
             else if (hit.transform.tag == "T_V_D"){
                hit.transform.GetComponent<Teleporter>().T_V_D();
            }
            else if (hit.transform.tag == "T_R_ND"){
                hit.transform.GetComponent<Teleporter>().T_R_ND();
            }
             else if (hit.transform.tag == "T_R_D"){
                hit.transform.GetComponent<Teleporter>().T_R_D();
            }
             else if (hit.transform.tag == "T_MM_Q_ND"){
                hit.transform.GetComponent<Teleporter>().T_MM_Q_ND();
            } 
            else if (hit.transform.tag == "T_MM_V_ND"){
                hit.transform.GetComponent<Teleporter>().T_MM_V_ND();
            } 
            else if (hit.transform.tag == "T_MM_Q_D"){
                hit.transform.GetComponent<Teleporter>().T_MM_Q_D();
            } 
            else if (hit.transform.tag == "T_MM_V_D"){
                hit.transform.GetComponent<Teleporter>().T_MM_V_D();
            } 
            /*else if (hit.transform.tag == "Button"){
                hit.transform.GetComponent<AnswerScript>().Answers();
            }*/
            else if (hit.transform.tag == "Teleport"){
                hit.transform.GetComponent<Teleporter>().Teleport();
            }
           
            VideoUI videopUI;
            videopUI = hit.collider.GetComponent<VideoUI>();

            if(videopUI != null)
            {
                videopUI.PlayerClick();
            }
            Debug.Log("you have hit " + hit.transform.name);
            //Destroy(hit.transform.gameObject);    //if you want to distroy it
            }
        }  
    }
}
