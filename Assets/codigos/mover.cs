using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class mover : MonoBehaviour
{
    public GameObject explosion;
    GameObject clonnave;
    public float velocidad = 10;
    public float velocidadRotacion = 10.0f;
    Rigidbody2D nave;
    float x, y;
    void Start()
    {
        nave = GetComponent<Rigidbody2D>(); //aqui podemos acceder a las propiedades del rigidbody
    }

    // Update is called once per frame
    void Update()
    {
        /*if (Input.GetKey(KeyCode.S))
        {
            print("Izquierda");
            transform.Translate(Vector2.left*velocidad*Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.F))
        {
            print("Derecha");
            transform.Translate(Vector2.left * velocidad * -1 * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.E))
        {
            print("arriba");
            transform.Translate(Vector2.down * velocidad * -1 * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            print("abajo");
            transform.Translate(Vector2.down * velocidad * Time.deltaTime);
        }*/

        x = Input.GetAxis("Horizontal"); //mueve el personaje hacia la derecha o izquierda
        nave.angularVelocity = -x * velocidadRotacion;

        y = Input.GetAxis("Vertical"); //mueve el personaje hacia arriba o abajo    
        nave.velocity = transform.up * velocidad * y;

        //Vector3 movimiento = new Vector3(x, y,0);
        //transform.position += movimiento * velocidad * Time.deltaTime;

    }

    private void OnTriggerEnter2D(Collider2D colission)
    {
        if (colission.gameObject.tag == "enemigo")
        {
            puntaje.EliminarVidas();
            clonnave = Instantiate(explosion, transform.position, Quaternion.identity);
            Destroy(clonnave, 2f);
        }
    }
}
