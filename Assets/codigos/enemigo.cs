using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class enemigo : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject explosion;
    GameObject clon;
    public float velocidad = 15.0f;
    int direccion = 1;
    public float distancia = 30.0f;
    Vector2 posicion;

    void Start()
    {
        //posicion = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * direccion * velocidad * Time.deltaTime);
        float inicio = Vector2.Distance(posicion, transform.position);
        inicio = Mathf.Abs(inicio);
        print(inicio+" "+distancia);
        if (inicio > distancia)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D colission)
    {
        if (colission.gameObject.tag == "bala")
        {
            puntaje.EliminarEnemigos();
            Destroy(gameObject);
            clon = Instantiate(explosion, transform.position, Quaternion.identity);
            Destroy(clon, 2f);
        }
    }
}
