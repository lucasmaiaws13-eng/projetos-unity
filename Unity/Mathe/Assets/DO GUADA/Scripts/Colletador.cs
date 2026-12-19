using Unity.VisualScripting;
using UnityEngine;

public class Colletador : MonoBehaviour
{
    public Time TimeScript;
    public GameObject TimeN1GameObject;
    public GameObject Time1GameObject;
    public GameObject Time2GameObject;
    public GameObject Time3GameObject;
    public GameObject Time4GameObject;
    public GameObject Time5GameObject;
    public BoolRegras BoolRegrasScript;

    private void OnTriggerStay(Collider other)
    {
        TimeScript = other.gameObject.GetComponent<Time>();
        if (other.gameObject.name == "Time -1")
        {
            TimeN1GameObject = other.gameObject;
        }
        if (other.gameObject.name == "Time 1")
        {
            Time1GameObject = other.gameObject;
        }
        if (other.gameObject.name == "Time 2")
        {
            Time2GameObject = other.gameObject;
        }
        if (other.gameObject.name == "Time 3")
        {
            Time3GameObject=other.gameObject;
        }
        if (other.gameObject.name == "Time 4")
        {
            Time4GameObject = other.gameObject;
        }
        if (other.gameObject.name == "Time 5")
        {
            Time5GameObject = other.gameObject;
        }
        if (other.gameObject.name == "BoolRegras")
        {
            BoolRegrasScript = other.gameObject.GetComponent<BoolRegras>();
        }
    }
}
