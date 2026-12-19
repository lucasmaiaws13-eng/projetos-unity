using UnityEngine;
using UnityEngine.InputSystem;

public class Esconder : MonoBehaviour
{
    public GameObject TextoDisaparecedor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!Keyboard.current[Key.Escape].isPressed == true)
        {
            TextoDisaparecedor.SetActive(false);
        }
        if (Keyboard.current[Key.Escape].isPressed == true)
        {
            TextoDisaparecedor.SetActive(true);
        }
    }
}
