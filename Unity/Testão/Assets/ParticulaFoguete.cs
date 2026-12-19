using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;

public class ParticulaFoguete : MonoBehaviour
{
    public GameObject Voador;
    public voador ScriptVoador;
    public int Direção;
    public ParticleSystem Particulas;
    //1=Xdireita
    //2=Xesquerda
    //3=Ycima
    //4=Ybaixo
    //5=Zdireita
    //6=Zesquerda
    void Start()
    {
        ScriptVoador = (voador)this.GetComponent(typeof(voador));
        ScriptVoador = Voador.GetComponent<voador>();
        Particulas = GetComponent<ParticleSystem>();
    }
    void Update()
    {
      
        if (Direção == 1)
        {
            if (ScriptVoador.Xvontade < 0)
            {
                Particulas.emissionRate = ScriptVoador.Xvontade * -1;
            }
            else
            {
                Particulas.emissionRate = ScriptVoador.Xvontade;
            }
            if (ScriptVoador.XQualDireção == Direção)
            {
               
                if (Particulas.isPlaying == false)
                {
                    Particulas.Play();
                }
            }
            else
            {
                Particulas.Stop();
            }
        }
        if (Direção == 2)
        {
            if (ScriptVoador.Xvontade < 0)
            {
                Particulas.emissionRate = ScriptVoador.Xvontade * -1;
            }
            else
            {
                Particulas.emissionRate = ScriptVoador.Xvontade;
            }
            if (ScriptVoador.XQualDireção == Direção)
            {
                if (Particulas.isPlaying == false)
                {
                    Particulas.Play();
                }
            }
            else
            {
                Particulas.Stop();
            }
        }
        if (Direção == 3)
        {
            if (ScriptVoador.Yvontade < 0)
            {
                Particulas.emissionRate = ScriptVoador.Yvontade * -1;
            }
            else
            {
                Particulas.emissionRate = ScriptVoador.Yvontade;
            }
            if (ScriptVoador.YQualDireção == Direção)
            {
                if (Particulas.isPlaying == false)
                {
                    Particulas.Play();
                }
            }
            else
            {
                Particulas.Stop();
            }
        }
        if (Direção == 4)
        {
            if (ScriptVoador.Yvontade < 0)
            {
                Particulas.emissionRate = ScriptVoador.Yvontade * -1;
            }
            else
            {
                Particulas.emissionRate = ScriptVoador.Yvontade;
            }
            if (ScriptVoador.YQualDireção == Direção)
            {
                if (Particulas.isPlaying == false)
                {
                    Particulas.Play();
                }
            }
            else
            {
                Particulas.Stop();
            }
        }
        if (Direção == 5)
        {
            if (ScriptVoador.Zvontade < 0)
            {
                Particulas.emissionRate = ScriptVoador.Zvontade * -1;
            }
            else
            {
                Particulas.emissionRate = ScriptVoador.Zvontade;
            }
            if (ScriptVoador.ZQualDireção == Direção)
            {
                if (Particulas.isPlaying == false)
                {
                    Particulas.Play();
                }               
            }
            else
            {
                Particulas.Stop();
            }
        }
        if (Direção == 6)
        {
            if (ScriptVoador.Zvontade < 0)
            {
                Particulas.emissionRate = ScriptVoador.Zvontade * -1;
            }
            else
            {
                Particulas.emissionRate = ScriptVoador.Zvontade;
            }
            if (ScriptVoador.ZQualDireção == Direção)
            {
                if (Particulas.isPlaying == false)
                {
                    Particulas.Play();
                }
            }
            else
            {
                Particulas.Stop();
            }
        }
    }
}
