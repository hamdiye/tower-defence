using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera : MonoBehaviour
{
    public GameObject Environment;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetCameraPosition()
    {
        Environment = GameObject.Find("Environment");
        Bounds bounds = new Bounds();
        Renderer[] renderers = Environment.GetComponentsInChildren<Renderer>();

        foreach (Renderer rend in renderers)
        {
            bounds.Encapsulate(rend.bounds);
        }

        Vector3 center = bounds.center;

        float size = Mathf.Max(bounds.size.x, bounds.size.z);
        float height = size * 1.5f;

        float cameraDistance = size * 1f; // Grid'den ne kadar uzak
        gameObject.transform.position = new Vector3(center.x, height, center.z - cameraDistance);

        // Kamerayı grid merkezine baktır
        gameObject.transform.LookAt(new Vector3(center.x, 0, center.z));
    }
}
