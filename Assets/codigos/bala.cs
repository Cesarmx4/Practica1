using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class bala : MonoBehaviour
{
    public GameObject balaPlayer;
    public Transform arma;
    public float velocidad = 50.0f;
    public AudioSource sonido;

    void Start()
    {
        sonido.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            sonido.Play();
            Disparar();

        }
    }

    private void Disparar()
    {
        GameObject clonBala = Instantiate(balaPlayer, arma.position, arma.rotation);
        Rigidbody2D bal = clonBala.GetComponent<Rigidbody2D>();
        bal.velocity = arma.up * velocidad;
        
    }
}
