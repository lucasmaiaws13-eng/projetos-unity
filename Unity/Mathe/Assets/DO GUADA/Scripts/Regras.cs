using UnityEngine;
using UnityEngine.InputSystem;

public class Regras : MonoBehaviour
{
    public int QuemTaJogando;
    public int Rotação;
    public int QueTile;
    public int TrackerDeQJ;

    void Start()
    {
    }
    void Update()
    {
        if (Keyboard.current[Key.Digit7].isPressed == true)
        {
            QuemTaJogando = -1;
        }
        if (Keyboard.current[Key.Digit6].isPressed == true)
        {
            QuemTaJogando = 0;
        }
        if (Keyboard.current[Key.Digit1].isPressed == true)
        {
            QuemTaJogando = 1;
        }
        if (Keyboard.current[Key.Digit2].isPressed == true)
        {
            QuemTaJogando = 2;
        }
        if (Keyboard.current[Key.Digit3].isPressed == true)
        {
            QuemTaJogando = 3;
        }
        if (Keyboard.current[Key.Digit4].isPressed == true)
        {
            QuemTaJogando = 4;
        }
        if (Keyboard.current[Key.Digit5].isPressed == true)
        {
            QuemTaJogando = 5;
        }
        if (Keyboard.current[Key.Z].isPressed == true)
        {
            Rotação = 1;
        }
        if (Keyboard.current[Key.X].isPressed == true)
        {
            Rotação = 2;
        }
        if (Keyboard.current[Key.C].isPressed == true)
        {
            QueTile = 1;
        }
        if (Keyboard.current[Key.V].isPressed == true)
        {
            QueTile = 2;
        }
        if (Keyboard.current[Key.B].isPressed == true)
        {
            QueTile = 0;
        }
    }
}
