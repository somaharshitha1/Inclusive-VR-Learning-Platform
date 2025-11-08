/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Mediator : MonoBehaviour
{ 
    public Text data;
   // public QuizManager quizManager;
    void Start()
    {
        AndroidJavaClass ajc new AndroidJavaClass("com.unity3d.player.UnityPlayer"); //get the class refrence 
        AndroidJavaObject ajo ajc.GetStatic<AndroidJavaObject>("currentActivity"); //get the activity/object 
        data.text ajo.Call<string>("GetDataForUnity");
        data.text = result;
    
    }

    public void PassDataToAndroid()

    {
        AndroidJavaClass ajc = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); //get the class refrence 
        AndroidJavaObject ajo = ajc.GetStatic<AndroidJavaObject>("currentActivity"); //get the activity/object 
        ajo.Call("GetDataForUnity", new object[] { data.text });
    }
}
*/