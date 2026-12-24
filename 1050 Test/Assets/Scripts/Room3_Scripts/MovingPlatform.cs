using System.Net;
using System.Runtime.CompilerServices;

using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    // varibales (data containers) for 3 main actions happening. 
    public Transform platform;
    public Transform startPoint;
    public Transform endPoint;

    public bool isMovingForward = true;
    public float moveDuration = 10f;
    public float pauseTime = 2f; //public so you can control this from the inspector.

    private float moveProgress = 0f;
    private float pauseCounter = 0f;
    private bool isPaused = false;

    private void Update()
    {
        if (isPaused)  // stop movement when paused
        {
            pauseCounter -= Time.deltaTime;

            if (pauseCounter <= 0)
            {
                isPaused = false;
            }
            else
            {
                return; // exit early if still paused
            }
        }

        moveProgress += Time.deltaTime / moveDuration;
        moveProgress = Mathf.Clamp01(moveProgress); // ensure it stays between 0 and 1

        if (isMovingForward)
        {
            platform.position = Vector3.Lerp(startPoint.position, endPoint.position, moveProgress);
        }
        else
        {
            platform.position = Vector3.Lerp(endPoint.position, startPoint.position, moveProgress);
        }

        if (moveProgress == 1f)
        {
            moveProgress = 0f;
            isMovingForward = !isMovingForward; // toggle direction
            isPaused = true; // start pause
            pauseCounter = pauseTime; // reset pause counter
        }
    }

    private void OnDrawGizmos()
    {
        //just for debug visualisation
        if (platform != null && startPoint != null && endPoint != null)
        {
            Gizmos.DrawLine(platform.position, startPoint.position);  //platform.transform.position - should not write that, platform is already a transform.
            Gizmos.DrawLine(platform.position, endPoint.position);
        }
    }
}

