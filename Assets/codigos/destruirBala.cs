using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class destruirBala : MonoBehaviour
{
    public float distancia = 100.0f;
    Vector2 posicion;

    void Start()
    {
        posicion = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float inicio = Vector2.Distance(posicion, transform.position); //Calcula la distancia entre la posición inicial y la posición actual de la bala
        if (inicio >= distancia)
        {
            Destroy(gameObject); 
        }
    }

    private void OnTriggerEnter2D(Collider2D colission)
    {
        if (colission.gameObject.tag == "enemigo")
        {
            Destroy(gameObject);
        }
    }
}
