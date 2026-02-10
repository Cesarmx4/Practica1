using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camara : MonoBehaviour
{
    // Start is called before the first frame update}
    public AudioSource musica;
    void Start()
    {
        musica.Stop();
        musica.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
