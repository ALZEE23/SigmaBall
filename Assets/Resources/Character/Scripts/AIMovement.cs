using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIMovement : MonoBehaviour
{
    public NavMeshAgent Agent;
    public Animator Animator;
    public Transform Target;

    private void Update()
    {
        Move();
        CheckJump();
    }

    private void CheckJump()
    {
        Animator.SetBool("IsJumping", Agent.isOnOffMeshLink);
    }

    private void Move()
    {
        Agent.destination = Target.position;
        Animator.SetFloat("Velocity", Agent.velocity.sqrMagnitude);
    }
}
