using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class BottomSheetAnimator : MonoBehaviour
{
    public float duracaoSegundos = 0.25f;
    public AnimationCurve curva = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    RectTransform rt;
    CanvasGroup grupo;
    Coroutine rotina;
    float altura;
    bool preparado;

    void Preparar()
    {
        if (preparado) return;
        preparado = true;

        rt = (RectTransform)transform;
        grupo = GetComponent<CanvasGroup>();
        if (grupo == null) grupo = gameObject.AddComponent<CanvasGroup>();
        altura = rt.rect.height;
    }

    public void Show()
    {
        Preparar();

        if (!gameObject.activeSelf)
        {
            DefinirY(-altura);
            grupo.alpha = 0f;
            gameObject.SetActive(true);
        }

        Iniciar(0f, 1f, false);
    }

    public void Hide()
    {
        Preparar();
        if (!gameObject.activeSelf) return;

        Iniciar(-altura, 0f, true);
    }

    void Iniciar(float yDestino, float alphaDestino, bool desativarNoFim)
    {
        if (rotina != null) StopCoroutine(rotina);
        rotina = StartCoroutine(Animar(yDestino, alphaDestino, desativarNoFim));
    }

    IEnumerator Animar(float yDestino, float alphaDestino, bool desativarNoFim)
    {
        float yInicio = rt.anchoredPosition.y;
        float alphaInicio = grupo.alpha;
        float t = 0f;

        while (t < duracaoSegundos)
        {
            t += Time.unscaledDeltaTime;
            float k = curva.Evaluate(Mathf.Clamp01(t / duracaoSegundos));
            DefinirY(Mathf.Lerp(yInicio, yDestino, k));
            grupo.alpha = Mathf.Lerp(alphaInicio, alphaDestino, k);
            yield return null;
        }

        DefinirY(yDestino);
        grupo.alpha = alphaDestino;
        rotina = null;

        if (desativarNoFim) gameObject.SetActive(false);
    }

    void DefinirY(float y)
    {
        Vector2 p = rt.anchoredPosition;
        p.y = y;
        rt.anchoredPosition = p;
    }
}