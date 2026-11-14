using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class InteractionManager : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("A AR Camera. Se vazio, usa Camera.main.")]
    public Camera arCamera;
    public UIManager uiManager;

    [Header("Configuração")]
    [Tooltip("Distância máxima do raio, em metros.")]
    public float distanciaMaxima = 5f;
    [Tooltip("Áreas do ecrã onde um toque NÃO deve abrir portas (painel de detalhe, botões...).")]
    public RectTransform[] areasUiBloqueadas;

    void Update()
    {
        Vector2 posicao;
        if (!ObterToque(out posicao)) return;
        if (ToqueEmAreaDeUI(posicao)) return;

        Camera cam = arCamera != null ? arCamera : Camera.main;
        if (cam == null) return;

        Ray raio = cam.ScreenPointToRay(posicao);
        RaycastHit hit;
        if (Physics.Raycast(raio, out hit, distanciaMaxima))
        {
            PortIndicatorVisual porta = hit.collider.GetComponentInParent<PortIndicatorVisual>();
            if (porta != null && uiManager != null)
            {
                uiManager.MostrarDetalhePorta(porta);
                return;
            }

            WifiIndicatorVisual wifi = hit.collider.GetComponentInParent<WifiIndicatorVisual>();
            if (wifi != null && uiManager != null)
            {
                uiManager.MostrarDetalheWifi(wifi);
            }
        }
    }

    bool ObterToque(out Vector2 posicao)
    {
#if ENABLE_INPUT_SYSTEM
        Touchscreen ecra = Touchscreen.current;
        if (ecra != null && ecra.primaryTouch.press.wasPressedThisFrame)
        {
            posicao = ecra.primaryTouch.position.ReadValue();
            return true;
        }

        Mouse rato = Mouse.current;
        if (rato != null && rato.leftButton.wasPressedThisFrame)
        {
            posicao = rato.position.ReadValue();
            return true;
        }
#else
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            posicao = Input.GetTouch(0).position;
            return true;
        }

        if (Input.GetMouseButtonDown(0))
        {
            posicao = Input.mousePosition;
            return true;
        }
#endif
        posicao = Vector2.zero;
        return false;
    }

    bool ToqueEmAreaDeUI(Vector2 posicao)
    {
        if (areasUiBloqueadas == null) return false;

        foreach (RectTransform area in areasUiBloqueadas)
        {
            if (area == null || !area.gameObject.activeInHierarchy) continue;
            if (RectTransformUtility.RectangleContainsScreenPoint(area, posicao, null))
                return true;
        }
        return false;
    }
}