using JetBrains.Annotations;
using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MapLoader : MonoBehaviour
{
    public GameObject SiMesmo;
    public GameObject Mapa;
    public bool ClickHold;
    public float X;
    public float Y;
    private void Update()
    {
        if (!Mouse.current.leftButton.isPressed)
        {
            ClickHold = false;
        }
    }
    public void OnMouseOver()
    {
        if (ClickHold== false)
        {
            if (Mouse.current.leftButton.isPressed)
            {

                ClickHold = true;
                Instantiate(Mapa, new Vector2(X, Y), quaternion.identity);
            }
        }
    }      
}
   
    
   

