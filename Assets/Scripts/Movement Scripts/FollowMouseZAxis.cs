using UnityEngine;
using UnityEngine.InputSystem;

public class FollowMouseZ : MonoBehaviour
{
    [SerializeField] float minZ = -8f;   // world Z when the mouse is at the left edge
    [SerializeField] float maxZ = 8f;    // world Z when the mouse is at the right edge

    void Update()
    {
        if (Mouse.current == null) return;

        // 0 at the left edge of the screen, 1 at the right edge
        float t = Mathf.Clamp01(Mouse.current.position.ReadValue().x / Screen.width);

        Vector3 pos = transform.position;
        pos.z = Mathf.Lerp(minZ, maxZ, t);
        transform.position = pos;
    }
}