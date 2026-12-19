using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TextoMostradorDeRotação : MonoBehaviour
{
    public Regras ScriptRegras;
    public Text TextoQueMostraRotação;
    void Update()
    {
                       
        if(ScriptRegras.Rotação == 0 || ScriptRegras.QueTile == 0)
        {
            TextoQueMostraRotação.text = ("Nada");
            TextoQueMostraRotação.color = Color.gray;
        }
        if (ScriptRegras.Rotação == 1)
        {
            if (ScriptRegras.QueTile == 1)
            {
                TextoQueMostraRotação.text = ("Rotacão +");
                TextoQueMostraRotação.color = Color.green;
            }
            if (ScriptRegras.QueTile == 2)
            {
                TextoQueMostraRotação.text = ("Rotacão -");
                TextoQueMostraRotação.color = Color.purple;
            }
        }
        if (ScriptRegras.Rotação == 2)
        {
            if (ScriptRegras.QueTile == 1)
            {
                TextoQueMostraRotação.text = ("Rotacão x");
                TextoQueMostraRotação.color = Color.red;
            }
            if (ScriptRegras.QueTile == 2)
            {
                TextoQueMostraRotação.text = ("Rotacão |");     
                TextoQueMostraRotação.color = Color.orange;
            }
        }
    }
}
