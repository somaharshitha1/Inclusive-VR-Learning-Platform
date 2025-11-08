using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaybuttonControl : VideoUI
{
     public override void PlayerClick()
    {
        classVideo.PlayPause();
    }
}
