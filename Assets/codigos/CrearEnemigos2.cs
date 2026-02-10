using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrearEnemigos2 : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject enemigoClon;
    public float tiempo = 2.0f;
    public Transform[] puntoCreacion;
    public float distancia = 100.0f;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(GenerarEnemigosAleatorios());
    }

    IEnumerator GenerarEnemigosAleatorios()
    {
        while (true)
        {
            Crear();
            yield return new WaitForSeconds(tiempo);
        }
    }

    void Crear()
    {
        if (enemigoClon == null || puntoCreacion.Length == 0)
            return;
        Transform clon = puntoCreacion[Random.Range(0, puntoCreacion.Length)];
        Instantiate(enemigoClon, clon.position, clon.rotation);


    }

    // Update is called once per frame
    void Update()
    {

    }
}
