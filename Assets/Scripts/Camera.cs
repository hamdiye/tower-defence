using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Camera : MonoBehaviour
{
    public GameObject Environment;
    public GameObject LevelControl;
    public Transform MainCamera;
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
        LevelControl = GameObject.Find("LevelControl");
        Bounds bounds = new Bounds();
        Renderer[] renderers = Environment.GetComponentsInChildren<Renderer>();

        foreach (Renderer rend in renderers)
        {
            bounds.Encapsulate(rend.bounds);
        }

        Vector3 center = bounds.center;
        transform.position = center;

        int environmentWidth = LevelControl.GetComponent<LevelControl>().width;
        int mainCameraZ = environmentWidth * 2 * -4;
        MainCamera.localPosition = new Vector3(MainCamera.localPosition.x, MainCamera.localPosition.y, mainCameraZ);
    }
}
