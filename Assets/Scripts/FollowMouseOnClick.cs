using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static UnityEditor.PlayerSettings;

public class FollowMouseOnClick : MonoBehaviour
{
    public const float objectToHandDepth = 1;
    private Collider targetCollider;
    private Vector3 mousePos;
    private Ray ray;

    void Start()
    {
        targetCollider = GetComponent<Collider>();
    }
    
    void Update()
    {
        mousePos = Mouse.current.position.ReadValue();
        ray = Camera.main.ScreenPointToRay(mousePos);

        if (Mouse.current.leftButton.wasPressedThisFrame && Physics.Raycast(ray, out RaycastHit hit, 100f)
            && hit.collider == targetCollider)
        {
            Debug.Log("Mouse is over the object and click: yes");
        }
    }
}
