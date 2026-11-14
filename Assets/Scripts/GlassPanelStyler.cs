using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(RectTransform))]
public class GlassPanelStyler : MonoBehaviour
{
    [Header("Cores do painel")]
    public Color corFundo = new Color(0.043f, 0.059f, 0.078f, 0.80f);
    public Color corBorda = new Color(1f, 1f, 1f, 0.18f);

    [Header("Texto")]
    public bool restilizarTextos = true;
    public Color corTextoPrincipal = new Color(0.91f, 0.92f, 0.93f);
    public Color corTextoSecundario = new Color(0.60f, 0.64f, 0.67f);
    public float tamanhoTextoPrincipal = 36f;
    public float tamanhoTextoSecundario = 24f;
    [Tooltip("Textos com fontSize >= este valor são tratados como principais.")]
    public float limiarFontePrincipal = 30f;

    void OnEnable()
    {
        AplicarEstilo();
    }

    public void AplicarEstilo()
    {
        Image imagemBorda = GetComponent<Image>();
        if (imagemBorda == null) imagemBorda = gameObject.AddComponent<Image>();
        imagemBorda.sprite = null;
        imagemBorda.type = Image.Type.Simple;
        imagemBorda.color = corBorda;

        Transform fundo = transform.Find("__Fundo");
        if (fundo == null)
        {
            GameObject fundoGO = new GameObject("__Fundo",
                typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            fundoGO.transform.SetParent(transform, false);
            fundoGO.transform.SetAsFirstSibling();

            RectTransform rt = fundoGO.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(1f, 1f);
            rt.offsetMax = new Vector2(-1f, -1f);

            fundoGO.GetComponent<LayoutElement>().ignoreLayout = true;
            fundo = fundoGO.transform;
        }

        Image imagemFundo = fundo.GetComponent<Image>();
        imagemFundo.color = corFundo;
        imagemFundo.raycastTarget = false;

        if (!restilizarTextos) return;

        TextMeshProUGUI[] textos = GetComponentsInChildren<TextMeshProUGUI>(true);
        foreach (TextMeshProUGUI t in textos)
        {
            bool principal = t.fontSize >= limiarFontePrincipal;
            t.color = principal ? corTextoPrincipal : corTextoSecundario;
            t.fontSize = principal ? tamanhoTextoPrincipal : tamanhoTextoSecundario;
        }
    }
}