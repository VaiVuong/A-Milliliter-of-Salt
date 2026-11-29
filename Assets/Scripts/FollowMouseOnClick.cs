using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static UnityEditor.PlayerSettings;

public class FollowMouseOnClick : MonoBehaviour
{
    public const float objectToHandDepth = 1;
    private Collider targetCollider;
    private Vector2 mousePos;

    void Start()
    {
        targetCollider = GetComponent<Collider>();
    }

    void Update()
    {
        mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        
        if (Physics.Raycast(ray, out RaycastHit hit, 100f) && hit.collider == targetCollider)
        {
            Debug.Log("Mouse is over the object");
        }
        else
        {
            Debug.Log("Mouse is not over the object");
        }
    }
}
