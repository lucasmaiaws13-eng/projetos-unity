using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
public class subida2 : MonoBehaviour
{
    public GameObject cubo;
    public float Xcubo;
    public float Ycubo;
    public float Zcubo;
    public float Multiplicador;
    public float QuantidadeDeReset;
    public float MultiplicadorAumentoDereset;
    public bool SinCubo;


    void Start()
    {

    }

    void Update()
    {

        
        
        if (Ycubo > 1000)
        {
            Resetamento();
        }
        Ycubo = (Ycubo += (Multiplicador * Ycubo));
        if (SinCubo == true)
        { cubo.transform.position = new Vector3(Xcubo, math.sin(Ycubo), Zcubo); }
        else
        { cubo.transform.position = new Vector3(Xcubo, Ycubo, Zcubo); }
    }
    void Resetamento()
    {
        QuantidadeDeReset++;
        Ycubo = 0.1f;
        Multiplicador = +(Multiplicador + MultiplicadorAumentoDereset);
    }
}
