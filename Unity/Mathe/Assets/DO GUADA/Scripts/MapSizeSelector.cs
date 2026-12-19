using NUnit.Framework.Interfaces;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class MapSizeSelector : MonoBehaviour
{
    public int HoldCount;
    public bool ClickHold;
    public string QueSeta;
    public Spawnador spawnadorScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(HoldCount > 60)
        {
            HoldCount = 60;
        }
        if (HoldCount < 0)
        {
            HoldCount = 0;
        }
        if (!Mouse.current.leftButton.isPressed)
        {
            ClickHold = false;
            HoldCount -= 20;
        }
        if (HoldCount == 60)
        {
            if (QueSeta == ">X")
            {
                spawnadorScript.xQuantidadeDeTiles++;
            }
            if (QueSeta == "<X")
            {
                spawnadorScript.xQuantidadeDeTiles--;
            }
            if (QueSeta == ">Y")
            {
                spawnadorScript.yQuantidadeDeTiles++;
            }
            if (QueSeta == "<Y")
            {
                spawnadorScript.yQuantidadeDeTiles--;
            }
        }
    }
    public void OnMouseOver()
    {
        HoldCount += 20;
        if (Mouse.current.leftButton.isPressed)
        {
             if (ClickHold == false)
             {
                if(QueSeta == ">X")
                {
                    spawnadorScript.xQuantidadeDeTiles++;
                }
                if (QueSeta == "<X")
                {
                    spawnadorScript.xQuantidadeDeTiles--;
                }
                if (QueSeta == ">Y")
                {
                    spawnadorScript.yQuantidadeDeTiles++;
                }
                if (QueSeta == "<Y")
                {
                    spawnadorScript.yQuantidadeDeTiles--;
                }
                ClickHold = true;            
             }
        }

    }

}
