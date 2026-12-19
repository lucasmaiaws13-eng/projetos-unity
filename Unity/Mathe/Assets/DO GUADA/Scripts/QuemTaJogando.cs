using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class QuemTaJogando : MonoBehaviour
{
    public Text TextoQuemTaJogando;
    public Regras ScriptRegras;
    public int QuemTaJogandoValor;
    void Update()
    {
        if (ScriptRegras.QuemTaJogando == -1)
        {
            TextoQuemTaJogando.color = Color.navajoWhite;
            TextoQuemTaJogando.text = ("Agora: Global");
        }
        if(ScriptRegras.QuemTaJogando == 0)
        {
            TextoQuemTaJogando.color = Color.gray;
            TextoQuemTaJogando.text = ("Agora: Niguem");
        }
        if (ScriptRegras.QuemTaJogando == 1)
        {
            TextoQuemTaJogando.color = Color.white;
            TextoQuemTaJogando.text = ("Agora: Time 1");
        }
        if (ScriptRegras.QuemTaJogando == 2)
        {
            TextoQuemTaJogando.color = Color.black;
            TextoQuemTaJogando.text = ("Agora: Time 2");
        }
        if (ScriptRegras.QuemTaJogando == 3)
        {
            TextoQuemTaJogando.color = Color.red;
            TextoQuemTaJogando.text = ("Agora: Time 3");
        }
        if (ScriptRegras.QuemTaJogando == 4)
        {
            TextoQuemTaJogando.color = Color.yellow;
            TextoQuemTaJogando.text = ("Agora: Time 4");
        }
        if (ScriptRegras.QuemTaJogando == 5)
        {
            TextoQuemTaJogando.color = Color.green;
            TextoQuemTaJogando.text = ("Agora: Time 5");
        }
    }
}
