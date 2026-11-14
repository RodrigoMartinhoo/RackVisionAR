using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Ecrãs (filhos do Canvas)")]
    public GameObject painelMenu;
    public GameObject painelScanner;
    public GameObject painelARUI;

    [Header("Painel de detalhe da porta (Nível 2)")]
    public BottomSheetAnimator painelDetalhe;
    public TMP_Text textoEquipamentoDetalhe;
    public TMP_Text textoNomePorta;
    public TMP_Text textoEstadoPorta;

    [Header("Referências")]
    public QRAnchorManager qrAnchorManager;

    bool temEquipamentos;

    void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        if (qrAnchorManager != null)
            qrAnchorManager.OnEquipamentoDetetado += AoDetetarEquipamento;

        MostrarMenu();
    }

    void OnDestroy()
    {
        if (qrAnchorManager != null)
            qrAnchorManager.OnEquipamentoDetetado -= AoDetetarEquipamento;
    }

    public void IniciarScanner()
    {
        painelMenu.SetActive(false);
        painelScanner.SetActive(true);
        painelARUI.SetActive(false);
        if (painelDetalhe != null) painelDetalhe.Hide();

        if (qrAnchorManager != null) qrAnchorManager.aDigitalizar = true;
    }

    public void CancelarScanner()
    {
        if (qrAnchorManager != null) qrAnchorManager.aDigitalizar = false;

        if (temEquipamentos) MostrarAR();
        else MostrarMenu();
    }

    public void VoltarAoMenu()
    {
        if (qrAnchorManager != null) qrAnchorManager.LimparEquipamentos();
        temEquipamentos = false;
        MostrarMenu();
    }

    public void FecharDetalhe()
    {
        if (painelDetalhe != null) painelDetalhe.Hide();
    }

    [Header("Gráficos de Tráfego")]
    public TMP_Text textoTrafegoAtual;

    public void MostrarDetalhePorta(PortIndicatorVisual porta)
    {
        if (porta == null) return;

        if (textoEquipamentoDetalhe != null) textoEquipamentoDetalhe.text = porta.NomeEquipamento;
        if (textoNomePorta != null) textoNomePorta.text = porta.NomePorta;
        if (textoEstadoPorta != null)
        {
            textoEstadoPorta.text = porta.EstadoAtual ? "UP (ativa)" : "DOWN (inativa)";
            textoEstadoPorta.color = porta.EstadoAtual ? porta.corAtiva : porta.corInativa;
        }

        if (textoTrafegoAtual != null)
            textoTrafegoAtual.text = $"Download: {porta.DownloadAtual} Mbps\nUpload: {porta.UploadAtual} Mbps";

        if (painelDetalhe != null) painelDetalhe.Show();
    }

    public void MostrarDetalheWifi(WifiIndicatorVisual wifi)
    {
        if (wifi == null) return;

        if (textoEquipamentoDetalhe != null) textoEquipamentoDetalhe.text = wifi.NomeEquipamento;
        if (textoNomePorta != null) textoNomePorta.text = wifi.NomePorta;

        if (textoEstadoPorta != null)
        {
            if (wifi.EstadoCor == 2)
            {
                textoEstadoPorta.text = "OFF";
                textoEstadoPorta.color = new Color(0.88f, 0.29f, 0.29f);
            }
            else if (wifi.EstadoCor == 1)
            {
                textoEstadoPorta.text = "ON Sem dispositivos conectados";
                textoEstadoPorta.color = new Color(0.95f, 0.77f, 0.20f);
            }
            else if (wifi.EstadoCor == 0)
            {
                textoEstadoPorta.text = "ON";
                textoEstadoPorta.color = new Color(0.0f, 1.0f, 0.0f);
            }
        }

        if (textoTrafegoAtual != null)
            textoTrafegoAtual.text = $"Download: {wifi.DownloadAtual} Mbps\nUpload: {wifi.UploadAtual} Mbps";

        if (painelDetalhe != null) painelDetalhe.Show();
    }

    void AoDetetarEquipamento(string nome)
    {
        temEquipamentos = true;
        MostrarAR();
    }

    void MostrarMenu()
    {
        painelMenu.SetActive(true);
        painelScanner.SetActive(false);
        painelARUI.SetActive(false);
        if (painelDetalhe != null) painelDetalhe.Hide();
    }

    void MostrarAR()
    {
        painelMenu.SetActive(false);
        painelScanner.SetActive(false);
        painelARUI.SetActive(true);
    }
}