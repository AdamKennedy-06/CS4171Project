using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerAnimationDriver : MonoBehaviour {
    public Animator animator;
    public float damping = 0.1f;

    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponent<Animator>();
    }

    public void Update()
    {
        Vector3 horizontal = controller.velocity;
        horizontal.y = 0f;
        animator.SetFloat("Speed", horizontal.magnitude, damping, Time.deltaTime);
    }

}

