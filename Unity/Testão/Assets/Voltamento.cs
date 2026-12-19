using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
public class Voltamento : MonoBehaviour
{
    public GameObject CuboVolta;
    public float XcuboVolta;
    public float YcuboVolta;
    public float ZcuboVolta;
    public float GXcuboVolta;
    public float GYcuboVolta;
    public float GZcuboVolta;
    public bool MouseSeguir;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GXcuboVolta = XcuboVolta;
        GYcuboVolta = YcuboVolta;
        GZcuboVolta = ZcuboVolta;

        CuboVolta.transform.position = new Vector3(XcuboVolta, YcuboVolta, ZcuboVolta);
    }

    // Update is called once per frame
    void Update()
    {
        if (MouseSeguir == true)
        {
            GXcuboVolta = Mouse.current.position.value.x;
            GYcuboVolta = Mouse.current.position.value.y;
            GZcuboVolta += Mouse.current.scroll.value.y;
        }

        if (GXcuboVolta < XcuboVolta)
        {
            XcuboVolta--;
            CuboVolta.transform.position = new Vector3(XcuboVolta, YcuboVolta, ZcuboVolta);

        }
        if (GXcuboVolta > XcuboVolta)
        {
            XcuboVolta++;
            CuboVolta.transform.position = new Vector3(XcuboVolta, YcuboVolta, ZcuboVolta);
        }
        if (GYcuboVolta < YcuboVolta)
        {
            YcuboVolta--;
            CuboVolta.transform.position = new Vector3(XcuboVolta, YcuboVolta, ZcuboVolta);

        }
        if (GYcuboVolta > YcuboVolta)
        {
            YcuboVolta++;
            CuboVolta.transform.position = new Vector3(XcuboVolta, YcuboVolta, ZcuboVolta);
        }
        if (GZcuboVolta < ZcuboVolta)
        {
            ZcuboVolta--;
            CuboVolta.transform.position = new Vector3(XcuboVolta, YcuboVolta, ZcuboVolta);

        }
        if (GZcuboVolta > ZcuboVolta)
        {
            ZcuboVolta++;
            CuboVolta.transform.position = new Vector3(XcuboVolta, YcuboVolta, ZcuboVolta);
        }
        XcuboVolta = CuboVolta.transform.position.x;
        YcuboVolta = CuboVolta.transform.position.y;
        ZcuboVolta = CuboVolta.transform.position.z;
    }
}
