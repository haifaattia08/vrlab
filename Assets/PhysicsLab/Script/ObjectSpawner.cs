using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectTransform : MonoBehaviour
{
    public float speed = 3f;
    public float rotationSpeed = 80f;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.leftArrowKey.isPressed)
            transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (Keyboard.current.rightArrowKey.isPressed)
            transform.Translate(Vector3.right * speed * Time.deltaTime);

        if (Keyboard.current.upArrowKey.isPressed)
            transform.Translate(Vector3.forward * speed * Time.deltaTime);

        if (Keyboard.current.downArrowKey.isPressed)
            transform.Translate(Vector3.back * speed * Time.deltaTime);

        if (Keyboard.current.rKey.isPressed)
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        if (Keyboard.current.tKey.wasPressedThisFrame)
            transform.localScale *= 1.2f;
    }
}