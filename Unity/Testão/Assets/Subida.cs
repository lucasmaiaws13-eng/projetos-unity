using System;
using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Subida : MonoBehaviour
{
    public GameObject cubo;
    public float Xcubo;
    public float Ycubo;
    public float Zcubo;
    public float Multiplicador;
    public float QuantidadeDeReset;
    public float MultiplicadorAumentoDereset;
    public float MultiplicadorDeMADE;
    public float PoderDeScrool;
    public float PoderDeRotação;
    public float QuandoResetamento;
    public bool SinCubo;
    

    void Start()
    {

    }

    void Update()
    {
        transform.Rotate(new Vector3(math.sin(Ycubo * PoderDeRotação) , math.sin(Ycubo * PoderDeRotação), math.sin(Ycubo * PoderDeRotação)));
        Multiplicador += (Mouse.current.scroll.value.y*PoderDeScrool);
       // if (Input.anyKeyDown)
       // {
        //    Resetamento();
       // }
        if (Ycubo > QuandoResetamento)
        {
            Resetamento();
        }
        if (Ycubo < -QuandoResetamento) 
        {
            Resetamento();
        }
        if (Ycubo == 0)
        {
            Ycubo = 0.1f;
        }
        Ycubo = (Ycubo += (Multiplicador * Ycubo));
        if (SinCubo == true)
        {cubo.transform.position = new Vector3(Xcubo, math.sin(Ycubo), Zcubo);}
        else
        {cubo.transform.position = new Vector3(Xcubo, Ycubo, Zcubo);}
    }
    void Resetamento()
    {
        MultiplicadorAumentoDereset = +(MultiplicadorAumentoDereset + MultiplicadorDeMADE);
        QuantidadeDeReset++;
        Ycubo = 0.1f;
        Multiplicador =+ (Multiplicador + MultiplicadorAumentoDereset);
    }
}
