using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class Alma : MonoBehaviour
{
    public Rigidbody RigidbodyAlma;
    public GameObject ObjetoAlma;
    public Material MaterialDaAlma;
    public int ModoDeAlma;
    //1 = vermelha
    //2 = azul
    public float Velocidade;
    public float mouseX;
    public float mouseY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (ModoDeAlma == 1)  //alma vermelha  
        {
            RigidbodyAlma.useGravity = false;
            MaterialDaAlma.color = Color.red;
        }
        if (ModoDeAlma == 2)  //alma azul
        {
            RigidbodyAlma.useGravity = true;
            MaterialDaAlma.color = Color.blue;
            RigidbodyAlma.AddRelativeForce(0, -50 * Velocidade, 0);
        }
        if (Keyboard.current[Key.Digit1].isPressed == true) //alma vermelha
        {
            ModoDeAlma = 1;
        }
        if (Keyboard.current[Key.Digit2].isPressed == true) //alma azul
        {
            ModoDeAlma = 2;
        }
        if (Keyboard.current[Key.A].isPressed == true)
        {
            RigidbodyAlma.AddRelativeForce(-50 * Velocidade, 0, 0);
        }
        if (Keyboard.current[Key.D].isPressed == true)
        {
            RigidbodyAlma.AddRelativeForce(50 * Velocidade, 0, 0);
        }
        if (Keyboard.current[Key.S].isPressed == true)
        {
            RigidbodyAlma.AddRelativeForce(0, 0, -50 * Velocidade);
        }
        if (Keyboard.current[Key.W].isPressed == true)
        {
            RigidbodyAlma.AddRelativeForce(0, 0, 50 * Velocidade);
        }
        if (Keyboard.current[Key.C].isPressed == true)
        {
            if (ModoDeAlma == 1)  //alma vermelha  
            {
                RigidbodyAlma.AddForce(0, 50 * Velocidade, 0);
            }
            if (ModoDeAlma == 2)  //alma azul
            {
                RigidbodyAlma.AddForce(0, 300, 0);
            }
        }
        if (Keyboard.current[Key.X].isPressed == true)
        {
            RigidbodyAlma.AddRelativeForce(0, -50 * Velocidade, 0);
        }
        if (Keyboard.current[Key.LeftShift].isPressed == true)
        {
            Velocidade = 0.5f;
        }
        else
        {
            Velocidade = 1;
        }
    }
}
