using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;


public class TileOtocavel : MonoBehaviour
{
    public bool DáPraBotarBool;
    public bool Destruição;
    public bool SeMatar;
    public int TempoDeVida;
    public int IntQuemTaJogando;
    public TileOtocavel TileOtocavelScript;
    public Colletador ColletadorScript;
    public Regras RegrasScript;
    public Time TimeScript;
    public GameObject MaisGameObject;
    public GameObject MaisDiagonalGameObject;
    public GameObject MenosGameObject;
    public GameObject MenosPraCimaGameObject;
    public GameObject TimeN1GameObject;
    public GameObject Time1GameObject;
    public GameObject Time2GameObject;
    public GameObject Time3GameObject;
    public GameObject Time4GameObject;
    public GameObject Time5GameObject;
    public GameObject GlobalMenosCimaGameObject;
    public GameObject ObjetoIncima;
    public GameObject TimeIncima;
    public void OnMouseOver()
    {
        if (Keyboard.current[Key.Q].isPressed == true)
        {
            Destruição = true;
            SeMatar = true;
        }
        if (Keyboard.current[Key.S].isPressed == true)
        {
            Destruição = true;
        }
        if (Keyboard.current[Key.A].isPressed == true)
        {
            if (TimeIncima == null)
            {
                if (RegrasScript.QuemTaJogando == -1)
                {
                    Instantiate(ColletadorScript.TimeN1GameObject, this.gameObject.transform.position, quaternion.identity);
                }
                if (RegrasScript.QuemTaJogando == 1)
                {
                    Instantiate(ColletadorScript.Time1GameObject, this.gameObject.transform.position, quaternion.identity);
                }
                if (RegrasScript.QuemTaJogando == 2)
                {
                    Instantiate(ColletadorScript.Time2GameObject, this.gameObject.transform.position, quaternion.identity);
                }
                if (RegrasScript.QuemTaJogando == 3)
                {
                    Instantiate(ColletadorScript.Time3GameObject, this.gameObject.transform.position, quaternion.identity);
                }
                if (RegrasScript.QuemTaJogando == 4)
                {
                    Instantiate(ColletadorScript.Time4GameObject, this.gameObject.transform.position, quaternion.identity);
                }
                if (RegrasScript.QuemTaJogando == 5)
                {
                    Instantiate(ColletadorScript.Time5GameObject, this.gameObject.transform.position, quaternion.identity);
                }
            }
            if (ObjetoIncima == null)
            {
                if (RegrasScript.Rotação == 1)
                {
                    if (RegrasScript.QueTile == 1)
                    {
                        Instantiate(MaisGameObject, this.gameObject.transform.position, quaternion.identity);
                    }
                    if (RegrasScript.QueTile == 2)
                    {
                        Instantiate(MenosGameObject, this.gameObject.transform.position, quaternion.identity);
                    }

                }
                if (RegrasScript.Rotação == 2)
                {
                    if (RegrasScript.QueTile == 1)
                    {
                        Instantiate(MaisDiagonalGameObject, this.gameObject.transform.position, quaternion.identity);
                    }
                    if (RegrasScript.QueTile == 2)
                    {
                        Instantiate(MenosPraCimaGameObject, this.gameObject.transform.position, quaternion.identity);
                    }
                }
            }
        }
    }
    void Update()
    {
        TempoDeVida++;
        if (Keyboard.current[Key.G].isPressed == true)
        {
            Destruição = true;
        }
        if (Keyboard.current[Key.T].isPressed == true)
        {
            Destruição = true;
            SeMatar = true;
        }
        if (Destruição == true)
        {
            Destroy(ObjetoIncima.gameObject);
            Destroy(TimeIncima.gameObject);
            if (ObjetoIncima == null && TimeIncima == null && SeMatar == false)
            {
                Destruição = false;
            }
            if (SeMatar == true)
            {
                if (ObjetoIncima == null && TimeIncima == null)
                {
                    Destroy(this.gameObject);
                }
            }
        }

    }
    public void OnTriggerStay(Collider collision)
    {
        if (collision.CompareTag("TilesTag"))
        {
            ObjetoIncima = collision.gameObject;
        }
        if (collision.CompareTag("RegrasTag"))
        {
            RegrasScript = collision.gameObject.GetComponent<Regras>();
        }
        if (collision.CompareTag("Times"))
        {
            TimeIncima = collision.gameObject;

            TimeScript = TimeIncima.GetComponent<Time>();
            IntQuemTaJogando = TimeScript.QueTime;
        }
        if (collision.CompareTag("TileVazio"))
        {
            TileOtocavelScript = collision.gameObject.GetComponent<TileOtocavel>();
            if (TempoDeVida > TileOtocavelScript.TempoDeVida)
            {
                Destroy(collision.gameObject);
            }
        }
        if (collision.CompareTag("Colletador"))
        {
            ColletadorScript = collision.gameObject.GetComponent<Colletador>();
        }
    }
}