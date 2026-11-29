using UnityEngine;
using UnityEngine.InputSystem;

public class FollowMouse : MonoBehaviour
{
    public const float handDepth = 4f;

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = Mouse.current.position.ReadValue();
        pos.z = handDepth;
        transform.position = Camera.main.ScreenToWorldPoint(pos);
    }
}
