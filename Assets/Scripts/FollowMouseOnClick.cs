using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static UnityEditor.PlayerSettings;

public class FollowMouseOnClick : MonoBehaviour
{
    public const float objectToHandDepth = 1;
    private void Update()
    {
        /*
        Vector3 mousePos = Mouse.current.position.ReadValue();
        if (Mouse.current.leftButton.isPressed && EventSystem.current.IsPointerOverGameObject())
        {
            mousePos.z = FollowMouse.handDepth + objectToHandDepth;
            transform.position = Camera.main.ScreenToWorldPoint(mousePos);
        }
        */
        if (EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("Pointer over GameObject");
        }
    }
}
