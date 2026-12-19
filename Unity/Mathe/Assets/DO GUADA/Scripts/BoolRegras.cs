using UnityEngine;
using UnityEngine.InputSystem;

public class BoolRegras : MonoBehaviour
{
    public GameObject SimGameobject;
    public GameObject NãoGameobject;
    public bool Regras;
    public bool ClickHold;
    void Start()
    {
        
    }

    void Update()
    {
        if (!Mouse.current.leftButton.isPressed)
        {
            ClickHold = false;
        }
        if (Regras == true)
        {
            SimGameobject.SetActive(true);
            NãoGameobject.SetActive(false);
        }
        if (Regras == false)
        {
            SimGameobject.SetActive(false);
            NãoGameobject.SetActive(true);
        }
    }
    public void OnMouseOver()
    {
        if (ClickHold == false)
        {
            if (Mouse.current.leftButton.isPressed)
            {
                if (Regras == true)
                {
                    Regras = false;
                }
                else
                {
                    Regras = true;
                }
                ClickHold = true;
            }
        }
    }
}
