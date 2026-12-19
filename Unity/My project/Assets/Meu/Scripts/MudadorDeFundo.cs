using NUnit.Framework;
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class Controlador : MonoBehaviour
{
    public AnimationClip Apose;
    public AnimationClip Dpose;
    public GameObject BrickGuard;
    public Animation AnimaçãoGuard;
    bool SeguraW;
    bool SeguraA;
    bool SeguraS;
    bool SeguraD;
    int CorInt;
    public Material Colorido;
    void Update()
    {

        if (CorInt == 1)
        {
            Colorido.color = Color.gold;
        }
        if (CorInt == 2)
        {
            Colorido.color = Color.deepPink;
        }
        if (CorInt == 3)
        {
            Colorido.color = Color.blueViolet;
        }
        if (CorInt == 4)
        {
            Colorido.color = Color.darkBlue;
        }
        if (CorInt == 5)
        {
            CorInt = 1;
        }
        if (SeguraW == false)
        {
            if (Keyboard.current[Key.W].isPressed == true)
            {
                Invoke("Apertado", 0);
                SeguraW = true;
            }
        }
        if (!Keyboard.current[Key.W].isPressed == true)
        {
            SeguraW = false;
        }
        if (SeguraA == false)
        {
            if (Keyboard.current[Key.A].isPressed == true)
            {
                Invoke("Apertado", 0);
                SeguraA = true;
                BrickGuard.GetComponent<Animation>().Play("Apose");
            }
        }
        if (!Keyboard.current[Key.A].isPressed == true)
        {
            SeguraA = false;
        }
        if (SeguraS == false)
        {
            if (Keyboard.current[Key.S].isPressed == true)
            {
                Invoke("Apertado", 0);
                SeguraS = true;

            }
        }
        if (!Keyboard.current[Key.S].isPressed == true)
        {
            SeguraS = false;
        }
        if (SeguraD == false)
        {
            if (Keyboard.current[Key.D].isPressed == true)
            {
                Invoke("Apertado", 0);
                SeguraD = true;
                BrickGuard.GetComponent<Animation>().Play("Dpose");
            }
        }
        if (!Keyboard.current[Key.D].isPressed == true)
        {
            SeguraD = false;
        }
    }
    void Apertado()
    {
        CorInt++;
    }
}
