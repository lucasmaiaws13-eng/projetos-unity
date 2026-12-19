using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class Tiles : MonoBehaviour
{
    public string QueTipo;
    public int QueTime;
    public TileOtocavel ScriptTileOTocavel;
    void Update()
    {
        QueTime = ScriptTileOTocavel.IntQuemTaJogando;
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.CompareTag("TileVazio") == true)
        {
            ScriptTileOTocavel = other.gameObject.GetComponent<TileOtocavel>();
        }
    }
}
