using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectScore : _Collect
{
    public int gainingScore = 1;

    public override void OnCollectAction()
    {
        //Debug.Log($"Score: {score}");
        score += gainingScore;
    }
}
