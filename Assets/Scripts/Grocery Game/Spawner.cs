using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] fallingObjects;
    public Camera cam;
    public float spawnInterval = 1f;
    public float spawnHeight = 10f;
    public float edgeMargin = 0.5f;  //Border for spawning

    void Start()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null || fallingObjects == null || fallingObjects.Length == 0)
        {
            Debug.LogError("Spawner: needs a camera and at least one falling object.", this);
            enabled = false;
            return;
        }
        InvokeRepeating(nameof(SpawnFallingObject), 0f, spawnInterval);
    }

    void SpawnFallingObject()
    {
        // distance from the camera to the plane
        float depth = Mathf.Abs(cam.transform.position.z - transform.position.z);

        float leftX  = cam.ViewportToWorldPoint(new Vector3(0f, 0.5f, depth)).x + edgeMargin;
        float rightX = cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, depth)).x - edgeMargin;

        float randomX = Random.Range(leftX, rightX);
        Vector3 spawnPosition = new Vector3(randomX, spawnHeight, transform.position.z);
        Instantiate(fallingObjects[Random.Range(0, fallingObjects.Length)], spawnPosition, Quaternion.identity);
    }
}