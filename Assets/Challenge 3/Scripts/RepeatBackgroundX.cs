using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepeatBackgroundX : MonoBehaviour
{
    private Vector3 startPos;
    private float repeatWidth;
    public float speed = 5f;

    void Start()
    {
        startPos = transform.position;

        // Usar X, no Y
        repeatWidth = GetComponent<BoxCollider>().size.x / 2;
    }

    void Update()
    {
        // Movimiento suave
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // Repetir fondo correctamente
        if (transform.position.x < startPos.x - repeatWidth)
        {
            transform.position = startPos;
        }
    }
}