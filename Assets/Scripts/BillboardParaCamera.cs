using UnityEngine;

public class BillboardParaCamera : MonoBehaviour
{
    [Tooltip("Se ligado, o 'cima' do objeto é sempre o cima do mundo (texto não roda com o telemóvel).")]
    public bool manterCimaDoMundo = true;

    static Camera camara;

    void LateUpdate()
    {
        if (camara == null) camara = Camera.main;
        if (camara == null) return;

        Vector3 frente = camara.transform.forward;
        Vector3 cima = manterCimaDoMundo ? Vector3.up : camara.transform.up;

        if (Mathf.Abs(Vector3.Dot(frente.normalized, Vector3.up)) > 0.999f) return;

        transform.rotation = Quaternion.LookRotation(frente, cima);
    }
}