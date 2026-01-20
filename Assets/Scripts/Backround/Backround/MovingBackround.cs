using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingBackround : MonoBehaviour
{
    public float backroundSpeed;
    public Renderer backroundRenderer;

    void Update()
    {
        backroundRenderer.material.mainTextureOffset += new Vector2(backroundSpeed * Time.deltaTime, 0f);
    }
}
