using System.Threading;
using Unity.Mathematics;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
public class SetasMobile : MonoBehaviour
{
    public MovedorDeCamera ScriptMovedor;
    public string Lado;
    public InputActionAsset inputActions;
    void Start()
    {

    }
    void Update()
    {
            Invoke("OnTop", 0);
        

       
                             
    }
    public void OnTop()
    {
        print("onmousehover");
        if (Lado == "cima")
        {
            ScriptMovedor.Ycamera += (0.12f * ScriptMovedor.TamanhoCamera);
        }
        if (Lado == "baixo")
        {
            ScriptMovedor.Ycamera -= (0.12f * ScriptMovedor.TamanhoCamera);
        }
        if (Lado == "direita")
        {

            ScriptMovedor.Xcamera += (0.12f * ScriptMovedor.TamanhoCamera);
        }
        if (Lado == "esquerda")
        {
            ScriptMovedor.Xcamera -= (0.12f * ScriptMovedor.TamanhoCamera);
        }
    }
}
