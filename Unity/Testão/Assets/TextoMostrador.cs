using System.Diagnostics.Metrics;
using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;
public class TextoMostrador : MonoBehaviour
{
    public bool ApareceTexto;
    public GameObject GameText;
    public GameObject Voador;
    public voador ScriptVoador;
    public UnityEngine.UI.Text texttext;
    void Start()
    {
        ScriptVoador = (voador)this.GetComponent(typeof(voador));
        ScriptVoador = Voador.GetComponent<voador>();
    }
    void Update()
    {
        
        if (Input.GetButtonDown("Fire1"))
        {
            if (ApareceTexto == false)
            {
                ApareceTexto = true;
            }
        }
        if (Input.GetButtonDown("Fire2"))
        {
            if (ApareceTexto == true)
            {
                ApareceTexto = false;
            }
        }
        if (ApareceTexto == true)
        {
            texttext.text = ("Foguete Vontade: X" + ScriptVoador.Xvontade + " Y" + ScriptVoador.Yvontade + " Z" + ScriptVoador.Zvontade);
        }
        if (ApareceTexto == false)
        {
            texttext.text = ("");
        }
    }
}
