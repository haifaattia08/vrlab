
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
    public float speed = 2f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;
    public Transform ball;
    public float ballSpeed = 3f;

    private CharacterController controller;
    private Animator animator;
    private float verticalVelocity;
    private bool controlBall = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Choisir l'objet à contrôler
        if (Keyboard.current.bKey.wasPressedThisFrame)
            controlBall = true;

        if (Keyboard.current.pKey.wasPressedThisFrame)
            controlBall = false;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.upArrowKey.isPressed) vertical = 1f;
        if (Keyboard.current.downArrowKey.isPressed) vertical = -1f;
        if (Keyboard.current.leftArrowKey.isPressed) horizontal = -1f;
        if (Keyboard.current.rightArrowKey.isPressed) horizontal = 1f;

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (controlBall)
        {
            if (ball != null)
                ball.Translate(direction * ballSpeed * Time.deltaTime, Space.World);

            return;
        }

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement = direction * speed;
        movement.y = verticalVelocity;
        controller.Move(movement * Time.deltaTime);

        if (animator != null)
            animator.speed = direction.sqrMagnitude > 0 ? 1f : 0f;
    }
}
