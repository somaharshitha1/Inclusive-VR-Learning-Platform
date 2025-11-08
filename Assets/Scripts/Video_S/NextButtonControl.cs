using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextButtonControl : VideoUI
{
    public override void PlayerClick()
    {
        classVideo.SetNextClip();
    }
}
