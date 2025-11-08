using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleportation : MonoBehaviour
{
    public Transform Player , Destination;
    public GameObject Playerv;

    public void onTrigerEnter(Collider other){
        if (other.CompareTag("Player"))
        {
            Playerv.SetActive(false);
            Player.position = Destination.position;
            Playerv.SetActive(true);
        }
    }
}
