using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public class PortIndicatorVisual : MonoBehaviour
{
    [Header("Cores")]
    public Color corAtiva = new Color(0.365f, 0.792f, 0.647f);
    public Color corInativa = new Color(0.886f, 0.294f, 0.290f);
    public Color corDesconhecida = new Color(0.60f, 0.64f, 0.67f);

    [Header("Tamanhos (em metros)")]
    public float diametroPonto = 0.02f;
    public float diametroGlow = 0.055f;

    [Header("Etiqueta (nome da porta)")]
    public float tamanhoTexto = 0.15f;
    public float alturaEtiqueta = 0.045f;

    public string NomeEquipamento { get; private set; }
    public string NomePorta { get; private set; }
    public bool EstadoAtual { get; private set; }

    public float DownloadAtual { get; private set; }
    public float UploadAtual { get; private set; }

    SpriteRenderer glow;
    SpriteRenderer ponto;
    TextMeshPro etiqueta;
    BoxCollider area;
    bool temEstado;
    Coroutine pulso;

    static readonly Dictionary<int, Sprite> cacheCirculo = new Dictionary<int, Sprite>();
    static readonly Dictionary<int, Sprite> cacheGlow = new Dictionary<int, Sprite>();

    void Awake()
    {
        ConstruirVisual();
    }

    void ConstruirVisual()
    {
        if (ponto != null) return;

        GameObject glowGO = new GameObject("Glow");
        glowGO.transform.SetParent(transform, false);
        glow = glowGO.AddComponent<SpriteRenderer>();
        glow.sprite = ObterSpriteGlow(128);
        glow.sortingOrder = 0;
        glowGO.transform.localScale = Vector3.one * diametroGlow;

        GameObject pontoGO = new GameObject("Ponto");
        pontoGO.transform.SetParent(transform, false);
        ponto = pontoGO.AddComponent<SpriteRenderer>();
        ponto.sprite = ObterSpriteCirculo(64);
        ponto.sortingOrder = 1;
        pontoGO.transform.localScale = Vector3.one * diametroPonto;

        AplicarCor(corDesconhecida);

        if (GetComponent<BillboardParaCamera>() == null)
            gameObject.AddComponent<BillboardParaCamera>();

        area = gameObject.AddComponent<BoxCollider>();
        area.size = new Vector3(0.05f, 0.05f, 0.02f);
    }

    public void Configurar(string nomeEquipamento, string nomePorta, float larguraToque)
    {
        ConstruirVisual();

        NomeEquipamento = nomeEquipamento;
        NomePorta = nomePorta;
        gameObject.name = "Porta_" + nomePorta;

        area.size = new Vector3(larguraToque, larguraToque, 0.02f);

        if (etiqueta == null)
        {
            GameObject etiquetaGO = new GameObject("Etiqueta");
            etiquetaGO.transform.SetParent(transform, false);
            etiquetaGO.transform.localPosition = new Vector3(0f, alturaEtiqueta, 0f);
            etiqueta = etiquetaGO.AddComponent<TextMeshPro>();
            etiqueta.alignment = TextAlignmentOptions.Center;
            etiqueta.color = Color.white;
            etiqueta.fontSize = tamanhoTexto;
            etiqueta.rectTransform.sizeDelta = new Vector2(0.3f, 0.06f);
        }
        etiqueta.text = nomePorta;
    }

    public void SetStatus(bool ativo, float downMbps, float upMbps)
    {
        ConstruirVisual();

        bool mudou = !temEstado || ativo != EstadoAtual;
        temEstado = true;
        EstadoAtual = ativo;

        DownloadAtual = downMbps;
        UploadAtual = upMbps;


        AplicarCor(ativo ? corAtiva : corInativa);

        if (mudou)
        {
            if (pulso != null) StopCoroutine(pulso);
            pulso = StartCoroutine(Pulsar());
        }
    }

    void AplicarCor(Color cor)
    {
        ponto.color = cor;
        glow.color = new Color(cor.r, cor.g, cor.b, 0.35f);
    }

    IEnumerator Pulsar()
    {
        float duracao = 0.25f;
        float t = 0f;
        while (t < duracao)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duracao);
            float extra = 0.6f * (1f - k) * Mathf.Sin(k * Mathf.PI);
            ponto.transform.localScale = Vector3.one * diametroPonto * (1f + extra);
            yield return null;
        }
        ponto.transform.localScale = Vector3.one * diametroPonto;
    }

    static Sprite ObterSpriteCirculo(int diametroPx)
    {
        Sprite existente;
        if (cacheCirculo.TryGetValue(diametroPx, out existente) && existente != null)
            return existente;

        Texture2D tex = new Texture2D(diametroPx, diametroPx, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        float raio = diametroPx / 2f;
        Vector2 centro = new Vector2(raio, raio);

        for (int y = 0; y < diametroPx; y++)
            for (int x = 0; x < diametroPx; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), centro);
                float alpha = Mathf.Clamp01(raio - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }

        tex.Apply();
        Sprite s = Sprite.Create(tex, new Rect(0, 0, diametroPx, diametroPx),
                                 new Vector2(0.5f, 0.5f), diametroPx);
        cacheCirculo[diametroPx] = s;
        return s;
    }

    static Sprite ObterSpriteGlow(int diametroPx)
    {
        Sprite existente;
        if (cacheGlow.TryGetValue(diametroPx, out existente) && existente != null)
            return existente;

        Texture2D tex = new Texture2D(diametroPx, diametroPx, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        float raio = diametroPx / 2f;
        Vector2 centro = new Vector2(raio, raio);

        for (int y = 0; y < diametroPx; y++)
            for (int x = 0; x < diametroPx; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), centro) / raio;
                float alpha = Mathf.Clamp01(1f - d);
                alpha *= alpha;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }

        tex.Apply();
        Sprite s = Sprite.Create(tex, new Rect(0, 0, diametroPx, diametroPx),
                                 new Vector2(0.5f, 0.5f), diametroPx);
        cacheGlow[diametroPx] = s;
        return s;
    }
}