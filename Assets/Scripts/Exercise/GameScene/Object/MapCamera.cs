using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapCamera : MonoBehaviour
{
    public Transform FocusTarget;
    public float CameraHeight;
    private Vector3 FollowVec;


    private void Update()
    {
        if(FocusTarget != null)
        {
            FollowVec = FocusTarget.position;
            FollowVec.y += CameraHeight;
            transform.position = FollowVec;
        }
    }
}
