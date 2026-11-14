using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class WifiIndicatorVisual : MonoBehaviour
{
    public string NomeEquipamento { get; private set; }
    public string NomePorta { get; private set; }

    public int EstadoCor { get; private set; }

    public float DownloadAtual { get; private set; }
    public float UploadAtual { get; private set; }

    void Awake()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        RectTransform rt = GetComponent<RectTransform>();
        if (col != null && rt != null)
        {
            col.size = new Vector3(rt.rect.width, rt.rect.height, 0.1f);
        }
    }

    public void Configurar(string equip, string nome)
    {
        NomeEquipamento = equip;
        NomePorta = nome;
    }

    public void SetStatus(int cor, float down, float up)
    {
        EstadoCor = cor;
        DownloadAtual = down;
        UploadAtual = up;

    }
}