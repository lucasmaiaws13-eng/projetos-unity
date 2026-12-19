using Unity.VisualScripting;
using UnityEngine;

public class MostradorDeX : MonoBehaviour
{
    public string oque;
    public TextMesh Texto;
    public Spawnador spawnadorScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(oque == "X")
        {
            Texto.text = ("X" + spawnadorScript.xQuantidadeDeTiles.ToString());
        }
        if (oque == "Y")
        {
            Texto.text = ("Y" + spawnadorScript.yQuantidadeDeTiles.ToString());
        }
    }
}
