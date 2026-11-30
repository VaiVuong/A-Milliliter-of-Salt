using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static UnityEditor.PlayerSettings;

public class FollowMouseOnClick : MonoBehaviour
{
    public const float objectToHandDepth = 0.1f;
    private Collider targetCollider;
    private Vector3 mousePos;
    private Ray ray;
    private bool dragging = false;
    private LayerMask mask = LayerMask.GetMask("Hand");
    
    void Start()
    {
        targetCollider = GetComponent<Collider>();
    }
    
    void Update()
    {
        mousePos = Mouse.current.position.ReadValue();
        ray = Camera.main.ScreenPointToRay(mousePos);
        //Detect click on asset
        if (Mouse.current.leftButton.wasPressedThisFrame 
            && Physics.Raycast(ray, out RaycastHit hit, 100f, ~mask) 
            && hit.collider == targetCollider)
        {
            Debug.Log("Mouse is over the object and click: yes");
            dragging = true;
        }
        // End drag
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            dragging = false;
        }
        //Follow mouse
        if (dragging)
        {
            mousePos.z = FollowMouse.handDepth + objectToHandDepth;
            transform.position = Camera.main.ScreenToWorldPoint(mousePos);
        }
        
    }
}
