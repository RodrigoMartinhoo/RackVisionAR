using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderGradientColor : MonoBehaviour
{
    [Tooltip("Arrasta o objeto 'Fill' (dentro do teu Slider) para aqui.")]
    public Image imagemPreenchimento;

    [Tooltip("Se ativo, ignora o gradiente abaixo e usa Verde -> Amarelo -> Vermelho automaticamente.")]
    public bool forcarCoresPadrao = true;

    public Gradient gradiente;

    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();

        if (forcarCoresPadrao || gradiente == null || gradiente.colorKeys.Length < 3)
        {
            gradiente = new Gradient();
            GradientColorKey[] cores = new GradientColorKey[3];
            cores[0] = new GradientColorKey(new Color(0.0f, 1.0f, 0.0f), 0.0f);
            cores[1] = new GradientColorKey(new Color(1.0f, 0.9f, 0.0f), 0.5f);
            cores[2] = new GradientColorKey(new Color(1.0f, 0.0f, 0.0f), 1.0f);

            GradientAlphaKey[] alphas = new GradientAlphaKey[2] {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(1.0f, 1.0f)
            };

            gradiente.SetKeys(cores, alphas);
        }

        slider.onValueChanged.AddListener(AtualizarCor);
    }

    void Start()
    {
        AtualizarCor(slider.value);
    }

    public void AtualizarCor(float valor)
    {
        if (imagemPreenchimento != null)
        {
            imagemPreenchimento.color = gradiente.Evaluate(slider.normalizedValue);
        }
    }
}