using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubePieceControl : MonoBehaviour {

    Camera MainCamera;

    [SerializeField]
    float left, right, up, down;

    MeshRenderer m_Renderer;

    void Start()
    {
        MainCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
        m_Renderer = GetComponent<MeshRenderer>();
        left = MainCamera.transform.position.x - 11;
        right = MainCamera.transform.position.x + 11;
        up = MainCamera.transform.position.y + 6;
        down = MainCamera.transform.position.y - 7;

    }

    // Update is called once per frame
    void Update () {

        CheckOutOfBounds();

    }

    void CheckOutOfBounds()
    {
        if (this.transform.position.x > left && this.transform.position.x < right && this.transform.position.y < up && this.transform.position.y > down)
            m_Renderer.enabled = true;
        else m_Renderer.enabled = false;

    }
}
