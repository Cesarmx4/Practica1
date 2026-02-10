using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class puntaje : MonoBehaviour
{
    // Start is called before the first frame update
    public static int contadorEnemigos = 0;
    public static int contadorVidas = 3;
    public TextMeshProUGUI texto;
    public TextMeshProUGUI vida;

    public static void EliminarEnemigos()
    {
        contadorEnemigos++;
    }

    public static void EliminarVidas()
    {
        contadorVidas--;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        texto.text = "Puntos: " + puntaje.contadorEnemigos;
        vida.text = "" + puntaje.contadorVidas;
    }
}
