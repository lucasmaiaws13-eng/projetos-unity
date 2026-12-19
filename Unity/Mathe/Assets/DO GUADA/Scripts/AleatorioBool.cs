using UnityEngine;
using UnityEngine.InputSystem;

public class AleatorioBool : MonoBehaviour
{
    public Spawnador SpawnadorScript;
    public GameObject SimGameobject;
    public GameObject NãoGameobject;
    public bool Aleatorio;
    public bool ClickHold;
    void Update()
    {
        if (!Mouse.current.leftButton.isPressed)
        {
            ClickHold = false;
        }
        if(Aleatorio == true)
        {
            SpawnadorScript.AleatorioAtivado = true;
            SimGameobject.SetActive(true);
            NãoGameobject.SetActive(false);
        }
        if (Aleatorio == false)
        {
            SpawnadorScript.AleatorioAtivado = false;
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
                if(Aleatorio == true)
                {
                    Aleatorio = false;
                }
                else
                {
                    Aleatorio = true;
                }
                ClickHold = true;
            }
        }
    }
}
