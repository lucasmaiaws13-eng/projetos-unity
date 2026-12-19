using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;
public class voador : MonoBehaviour
{
    public Vector3 PosiçãoDoInterese;
    public Vector3 PosiçãoDoFoguete;
    public GameObject Interese;
    public GameObject Foguete;
    public Rigidbody rig;
    public float PoderDeFoguete;
    public float Xvontade;
    public float Yvontade;
    public float Zvontade;
    public float XpoderDeFoguete;
    public float YpoderDeFoguete;
    public float ZpoderDeFoguete;
    public int XQualDireção;
    public int YQualDireção;
    public int ZQualDireção;

    //1=Xdireita
    //2=Xesquerda
    //3=Ycima
    //4=Ybaixo
    //5=Zdireita
    //6=Zesquerda
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        rig = GetComponent<Rigidbody>();
        if (PosiçãoDoFoguete.x < PosiçãoDoInterese.x)
        {
            Ximpulso();
            Xvontade = 1 * XpoderDeFoguete * PoderDeFoguete;
            XQualDireção = 2;
        }
        else
        {
            Ximpulso();
            Xvontade = -1 * XpoderDeFoguete * PoderDeFoguete;
            XQualDireção = 1;
        }
        if (PosiçãoDoFoguete.y < PosiçãoDoInterese.y)
        {
            Yimpulso();
            Yvontade = 1 * YpoderDeFoguete * PoderDeFoguete;
            YQualDireção = 4;
        }
        else
        {
            Yimpulso();
            Yvontade = -1 * YpoderDeFoguete * PoderDeFoguete;
            YQualDireção = 3;
        }
        if (PosiçãoDoFoguete.z < PosiçãoDoInterese.z)
        {
            Zimpulso();
            Zvontade = 1 * ZpoderDeFoguete * PoderDeFoguete;
            ZQualDireção = 6;
        }
        else
        {
            Zimpulso();
            Zvontade = -1 * ZpoderDeFoguete * PoderDeFoguete;
            ZQualDireção = 5;
        }
        PosiçãoDoInterese = Interese.transform.position;
        PosiçãoDoFoguete = Foguete.transform.position;
        Vector3 move = new Vector3(Xvontade, Xvontade, Xvontade);
        rig.AddForce(move);
    }
    void Ximpulso()
    {
        if (PosiçãoDoFoguete.x < PosiçãoDoInterese.x)
        {
            Xvontade = 99 * XpoderDeFoguete * PoderDeFoguete;
        }
        else
        {
            Xvontade = -99 * XpoderDeFoguete * PoderDeFoguete;
        }
    }
    void Yimpulso()
    {
        if (PosiçãoDoFoguete.y < PosiçãoDoInterese.y)
        {
            Yvontade = 99 * YpoderDeFoguete * PoderDeFoguete;
        }
        else
        {
            Yvontade = -99 * YpoderDeFoguete * PoderDeFoguete;
        }
    }
    void Zimpulso()
    {
        if (PosiçãoDoFoguete.z < PosiçãoDoInterese.z)
        {
            Zvontade = 99 * ZpoderDeFoguete * PoderDeFoguete;
        }
        else
        {
            Zvontade = -99 * ZpoderDeFoguete * PoderDeFoguete;
        }
    }
}