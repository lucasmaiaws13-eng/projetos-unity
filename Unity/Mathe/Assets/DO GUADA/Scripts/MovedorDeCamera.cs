using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovedorDeCamera : MonoBehaviour
{
    public float Xcamera;
    public float Ycamera;
    public float TamanhoCamera;
    public GameObject ObjectCamera;
    Camera CameraConfi;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CameraConfi = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        ObjectCamera.transform.position = new Vector3(Xcamera, Ycamera,-10);
        CameraConfi.orthographicSize = TamanhoCamera;
        if (Keyboard.current[Key.UpArrow].isPressed == true)
        {
            Ycamera += (0.12f * TamanhoCamera);
        }
        if (Keyboard.current[Key.DownArrow].isPressed == true)
        {
            Ycamera -= (0.12f *TamanhoCamera);
        }
        if (Keyboard.current[Key.LeftArrow].isPressed == true)
        {
            Xcamera -= (0.12f * TamanhoCamera);
        }
        if (Keyboard.current[Key.RightArrow].isPressed == true)
        {
            Xcamera += (0.12f * TamanhoCamera);
        }
        if (Keyboard.current[Key.K].isPressed == true)
        {
            if (TamanhoCamera > 8.25 || TamanhoCamera < 0.000000000000001)
            {
                TamanhoCamera--;
            }
            if (TamanhoCamera < 8.25 && TamanhoCamera > 1)
            {
                TamanhoCamera -= 0.1f;
            }
            if (TamanhoCamera < 1 && TamanhoCamera > 0.1)
            {
                TamanhoCamera -= 0.01f;
            }
            if (TamanhoCamera < 0.1 && TamanhoCamera > 0.01)
            {
                TamanhoCamera -= 0.001f;
            
            }
            if (TamanhoCamera < 0.01 && TamanhoCamera > 0.001)
            {
                TamanhoCamera -= 0.0001f;

            }
            if (TamanhoCamera < 0.001 && TamanhoCamera > 0.0001)
            {
                TamanhoCamera -= 0.00001f;

            }
            if (TamanhoCamera < 0.0001 && TamanhoCamera > 0.00001)
            {
                TamanhoCamera -= 0.0000001f;
               
            }
            if (TamanhoCamera < 0.00001 && TamanhoCamera > 0.000001)
            {
                TamanhoCamera -= 0.000000001f;
               
            }
            if (TamanhoCamera < 0.000001 && TamanhoCamera > 0.0000001)
            {
                TamanhoCamera -= 0.0000000001f;
            }
            if (TamanhoCamera < 0.0000001 && TamanhoCamera > 0.00000001)
            {
                TamanhoCamera -= 0.00000000001f;
            }
            if (TamanhoCamera < 0.00000001 && TamanhoCamera > 0.000000001)
            {
                TamanhoCamera -= 0.000000000001f;
                //oh no
            }
            if (TamanhoCamera < 0.000000001 && TamanhoCamera > 0.0000000001)
            {
                TamanhoCamera -= 0.0000000000001f;
                
            }
            if (TamanhoCamera < 0.00000000001 && TamanhoCamera > 0.0000000001)
            {
                TamanhoCamera -= 0.000000000000001f;
            }
            if (TamanhoCamera < 0.000000000001 && TamanhoCamera > 0.0000000000001)
            {
                TamanhoCamera -= 0.000000000000001f;
                //we are getting there
            }
            if (TamanhoCamera < 0.0000000000001 && TamanhoCamera > 0.00000000000001)
            {
                TamanhoCamera -= 0.0000000000000001f;

            }
            if (TamanhoCamera < 0.00000000000001 && TamanhoCamera > 0.000000000000001)
            {
                TamanhoCamera -= 0.00000000000000001f;
            }
            if (TamanhoCamera < 0.000000000000001 && TamanhoCamera > 0.0000000000000001)
            {
                TamanhoCamera -= 0.000000000000000001f;
            }
            //into the negatives
        }
        if (Keyboard.current[Key.L].isPressed == true)
        {
            TamanhoCamera++;
        }
    }
}
