using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;
public class Spawnador : MonoBehaviour
{
    public bool ClickHold;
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
    public GameObject TileGameObject;
    public int xQuantidadeDeTilesComeço;
    public int yQuantidadeDeTilesComeço;
    public int xQuantidadeDeTiles;
    public int yQuantidadeDeTiles;
    public int xColocamento;
    public int yColocamento;
    public Vector2 LugarDeTile;
    public bool ComeçouBool;
    public int AleatorizadorDetime;
    public int AleatorizadorDeTile;
    public int AleatorizadorTileOuNão;
    public Colletador ColletadorScript;
    public bool AleatorioAtivado;
    public Regras RegrasScript;
    public Time TimeScript;
    public void OnMouseOver()
    {
        if (ClickHold == false)
        {
            if (Mouse.current.leftButton.isPressed)
            {
                Invoke("Começou", 0);
                ClickHold = true;
            }
        }
    }
    void Update()
    {
        if (!Mouse.current.leftButton.isPressed)
        {
            ClickHold = false;
        }
        if (ComeçouBool == false)
        {
            if (Keyboard.current[Key.Y].isPressed == true)
            {
                Invoke("Começou", 0);
            }
        }
        if (xQuantidadeDeTiles <= 0 && yQuantidadeDeTiles <= 0)
        {
            ComeçouBool = false;
            yQuantidadeDeTiles = yQuantidadeDeTilesComeço;
            xQuantidadeDeTiles = yQuantidadeDeTilesComeço;
        }
        if (ComeçouBool == false)
        {
            xColocamento = 0;
            yColocamento = 0;
        }
        if (ComeçouBool == true)
        {
            if (xQuantidadeDeTiles > 0)
            {
                xColocamento += 2;
                xQuantidadeDeTiles--;
                if (AleatorioAtivado == true)
                {
                    AleatorizadorDeTile = Random.Range(1, 6);
                    AleatorizadorDetime = Random.Range(1, 8);
                    AleatorizadorTileOuNão = Random.Range(1, 3);
                    if (AleatorizadorTileOuNão == 1)
                    {
                        Instantiate(TileGameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        if (AleatorizadorDeTile == 1)
                        {
                            Instantiate(MaisGameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                        if (AleatorizadorDeTile == 2)
                        {
                            Instantiate(MaisDiagonalGameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                        if (AleatorizadorDeTile == 3)
                        {
                            Instantiate(MenosGameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                        if (AleatorizadorDeTile == 4)
                        {
                            Instantiate(MenosPraCimaGameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                        if (AleatorizadorDetime == 1)
                        {
                            Instantiate(ColletadorScript.TimeN1GameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                        if (AleatorizadorDetime == 2)
                        {
                            Instantiate(ColletadorScript.Time1GameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                        if (AleatorizadorDetime == 3)
                        {
                            Instantiate(ColletadorScript.Time2GameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                        if (AleatorizadorDetime == 4)
                        {
                            Instantiate(ColletadorScript.Time3GameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                        if (AleatorizadorDetime == 5)
                        {
                            Instantiate(ColletadorScript.Time4GameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                        if (AleatorizadorDetime == 6)
                        {
                            Instantiate(ColletadorScript.Time5GameObject, new Vector2(xColocamento, yColocamento), quaternion.identity);
                        }
                    }
                }
                else
                {
                    Instantiate(TileGameObject, new Vector2(xColocamento, yColocamento), Quaternion.identity);
                }

            }
            else
            {
                if (yQuantidadeDeTiles > 0)
                {
                    yQuantidadeDeTiles--;
                    yColocamento += 2;
                    xColocamento = 0;
                    xQuantidadeDeTiles = xQuantidadeDeTilesComeço;
                }
            }
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Colletador"))
        {
            ColletadorScript = other.gameObject.GetComponent<Colletador>();
        }
    }
    void Começou()
    {
        xQuantidadeDeTilesComeço = xQuantidadeDeTiles;
        yQuantidadeDeTilesComeço = yQuantidadeDeTiles;
        yQuantidadeDeTiles--;
        ComeçouBool = true;
        //GameObjectMainCamera.transform.position = new Vector3(xQuantidadeDeTiles / 2 + 2, yQuantidadeDeTiles / 2 + 2, -10);
        //MainCamera.orthographicSize = xQuantidadeDeTiles + yQuantidadeDeTiles;
    }
}