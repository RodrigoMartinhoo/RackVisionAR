using UnityEngine;
using TMPro;

public class AuthAndSettingsManager : MonoBehaviour
{
    [Header("Painéis de Interface")]
    public GameObject painelLogin;
    public GameObject painelDefinicoes;
    public GameObject painelMenuPrincipal;
    public GameObject botaoAbrirDefinicoes;

    [Header("Campos de Login")]
    public TMP_InputField inputUsername;
    public TMP_InputField inputPassword;
    public TextMeshProUGUI textoErroLogin;

    [Header("Campos de Definições (Admin)")]
    public TMP_InputField inputIPServidor;
    public TMP_InputField inputAPIKey;

    void Start()
    {
        ConfigRede.CarregarGuardado();

        textoErroLogin.text = "";
        painelLogin.SetActive(true);
        painelDefinicoes.SetActive(false);
        painelMenuPrincipal.SetActive(false);
    }

    public void TentarLogin()
    {
        string user = inputUsername.text;
        string pass = inputPassword.text;

        if (user == "admin" && pass == "admin123")
        {
            EntrarNaApp(true);
        }
        else if (user == "tecnico" && pass == "tec123")
        {
            EntrarNaApp(false);
        }
        else
        {
            textoErroLogin.text = "Credenciais incorretas!";
        }
    }

    private void EntrarNaApp(bool isAdmin)
    {
        painelLogin.SetActive(false);
        painelMenuPrincipal.SetActive(true);

        botaoAbrirDefinicoes.SetActive(isAdmin);

        inputUsername.text = "";
        inputPassword.text = "";
        textoErroLogin.text = "";
    }

    public void AbrirDefinicoes()
    {
        painelMenuPrincipal.SetActive(false);
        painelDefinicoes.SetActive(true);

        inputIPServidor.text = ConfigRede.Ip;
        inputAPIKey.text = ConfigRede.ApiKey;
    }

    public void FecharDefinicoes()
    {
        painelDefinicoes.SetActive(false);
        painelMenuPrincipal.SetActive(true);
    }

    public void GuardarDefinicoes()
    {
        ConfigRede.GuardarDefinicoes(inputIPServidor.text, inputAPIKey.text);
        FecharDefinicoes();
    }

    public void TerminarSessao()
    {
        painelMenuPrincipal.SetActive(false);
        painelLogin.SetActive(true);
    }
}