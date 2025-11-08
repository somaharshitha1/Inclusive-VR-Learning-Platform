using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public GameObject player;

    // Start is called before the first frame update
    void Start()
    {
       player = GameObject.Find("Player"); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Teleport_Open() {
        player.transform.position = new Vector3(transform.position.x,transform.position.y,transform.position.z+2f);
    }
    public void Teleport_Close() {
        player.transform.position = new Vector3(transform.position.x,transform.position.y,transform.position.z-2f);
    }
    public void T_Q_ND() {
        player.transform.position = new Vector3(transform.position.x+42f,transform.position.y-6f,transform.position.z+33f);
    }
    public void T_V_ND() {
        player.transform.position = new Vector3(transform.position.x-92f,transform.position.y-6f,transform.position.z+33f);
    }
    public void T_Q_D() {
        player.transform.position = new Vector3(transform.position.x+42f,transform.position.y-6f,transform.position.z+33f);
    }
    public void T_V_D() {
        player.transform.position = new Vector3(transform.position.x-92f,transform.position.y-6f,transform.position.z+33f);
    }
    public void T_R_ND() {
        player.transform.position = new Vector3(transform.position.x+112f,transform.position.y-1f,transform.position.z-77f);
    }
    public void T_R_D() {
        player.transform.position = new Vector3(transform.position.x-117f,transform.position.y-1f,transform.position.z-77f);
    }
    public void T_MM_Q_ND() {
        player.transform.position = new Vector3(transform.position.x-190f,transform.position.y-6f,transform.position.z+300f);
    }
    public void T_MM_V_ND() {
        player.transform.position = new Vector3(transform.position.x-120f,transform.position.y-6f,transform.position.z+300f);
    }
    public void T_MM_Q_D() {
        player.transform.position = new Vector3(transform.position.x+80f,transform.position.y-6f,transform.position.z+300f);
    }
    public void T_MM_V_D() {
        player.transform.position = new Vector3(transform.position.x+150f,transform.position.y-6f,transform.position.z+300f);
    }
    public void Teleport() {
        player.transform.position = new Vector3(transform.position.x,transform.position.y,transform.position.z+2f);
    }
}

