using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
public class ButãoSpawnador : MonoBehaviour
{
    public GameObject Foguete;

    public void SpawnFoguete()
    {
        Instantiate(Foguete,Foguete.gameObject.transform.position, quaternion.identity);
    }
}
