using UnityEngine;
using UnityEngine.InputSystem;

public class KBHorizontalControl : MonoBehaviour
{
    public float moveSpeed = 5f;

    void Update()
    {
        if (Keyboard.current == null) return;

        float moveX = 0f;
        if (Keyboard.current.aKey.isPressed) moveX -= 1f;
        if (Keyboard.current.dKey.isPressed) moveX += 1f;

        transform.position += new Vector3(moveX, 0f, 0f) * moveSpeed * Time.deltaTime;
    }
}