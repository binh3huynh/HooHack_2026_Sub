using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationControllerSpeedSetter : MonoBehaviour
{
    Animator animator;

    Vector3 prevPosition;

    // Start is called before the first frame update
    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        prevPosition = transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 changeInPosInFixedFrame = transform.position - prevPosition;
        float speed = changeInPosInFixedFrame.magnitude / Time.fixedDeltaTime;
        if (speed > 50f) //Likely a teleport, do not update animation
            speed = 0f;

        animator.SetFloat("Speed", speed, 0.1f, Time.fixedDeltaTime);
        //Debug.Log(animator.GetFloat("Speed"));
        prevPosition = transform.position;
    }
}