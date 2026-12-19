using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class MobileSwitcher : MonoBehaviour
{
    public bool MobileBool;
    public bool Msegurando;
    public GameObject GameMobile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.M].isPressed == true)
        {
            if (Msegurando == false)
            {
                if(MobileBool == false)
                {
                    Invoke("a", 0);
                }
                else
                {
                    Invoke("b", 0);
                }
            }
            Msegurando = true;
        }
        else
        {
            Msegurando = false;
        }
        if (MobileBool == false)
        {
            GameMobile.SetActive(false);
        }
        if (MobileBool == true)
        {
            GameMobile.SetActive(true);
        }
    }
    void a()
    {
        MobileBool = true;
        CancelInvoke("a");
    }
    void b()
    {
        MobileBool = false;
        CancelInvoke("a");
    }
}

