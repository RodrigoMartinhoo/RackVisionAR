using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

public class GerenciadorEquipamento : MonoBehaviour
{
    public float intervaloSegundos = 3f;
    public float timeoutSegundos = 4f;
    public LayoutEquipamento layoutReserva = new LayoutEquipamento { espacamento = 0.05f };

    [Header("UI Global (Strings)")]
    public TMP_Text txtNomeIdentity;
    public TMP_Text txtUptime, txtPing, txtTemperatura, txtVersaoOS;

    [Header("UI RAM e Disco")]
    public Slider sliderRAM;
    public TMP_Text txtRAMDetalhe;
    public Slider sliderDisco;
    public TMP_Text txtDiscoDetalhe;

    [Header("UI CPUs")]
    public GameObject prefabSliderCPU;
    public Transform containerCPUs;

    [Header("UI WiFi")]
    public Image iconeWifi24;
    public Image iconeWifi50;
    public Color corWifiVerde = Color.green;
    public Color corWifiAmarelo = Color.yellow;
    public Color corWifiVermelho = Color.red;

    string nomeEquipamento, url;
    bool iniciado;
    readonly Dictionary<string, PortIndicatorVisual> portas = new Dictionary<string, PortIndicatorVisual>();
    readonly List<Slider> slidersCpuCriados = new List<Slider>();

    public void Inicializar(string nome)
    {
        nomeEquipamento = nome;
        url = ConfigRede.UrlBase + "/api/equipamento/" + UnityWebRequest.EscapeURL(nome);

        if (iconeWifi24 != null) iconeWifi24.GetComponent<WifiIndicatorVisual>()?.Configurar(nome, "Rede WiFi 2.4GHz");
        if (iconeWifi50 != null) iconeWifi50.GetComponent<WifiIndicatorVisual>()?.Configurar(nome, "Rede WiFi 5GHz");

        MostrarEstado("A conectar...", "A aguardar resposta da API...");

        if (!iniciado) { iniciado = true; StartCoroutine(CicloDePolling()); }
    }

    IEnumerator CicloDePolling()
    {
        while (true)
        {
            using (UnityWebRequest pedido = UnityWebRequest.Get(url))
            {
                pedido.timeout = Mathf.CeilToInt(timeoutSegundos);
                pedido.SetRequestHeader("Authorization", "Bearer " + ConfigRede.ApiKey);

                yield return pedido.SendWebRequest();

                if (pedido.result == UnityWebRequest.Result.Success)
                {
                    ProcessarResposta(pedido.downloadHandler.text);
                }
                else if (pedido.responseCode == 404)
                {
                    MostrarEstado("EQUIPAMENTO DESCONHECIDO", "Este router não está autorizado.");
                }
                else
                {
                    MostrarEstado("ERRO DE LIGAÇÃO", "Verifique o Wi-Fi ou o estado do servidor.");
                }
            }
            yield return new WaitForSeconds(intervaloSegundos);
        }
    }

    void ProcessarResposta(string json)
    {
        DadosRouter dados = JsonUtility.FromJson<DadosRouter>(json);
        if (dados == null) return;

        if (txtNomeIdentity != null) txtNomeIdentity.text = dados.identidade;
        if (txtUptime != null) txtUptime.text = "Uptime: " + dados.uptime;
        if (txtPing != null) txtPing.text = "Ping: " + dados.ping;
        if (txtTemperatura != null) txtTemperatura.text = "Temp: " + dados.temperatura;
        if (txtVersaoOS != null) txtVersaoOS.text = dados.versao_os;

        long ramLivre = dados.ram_total - dados.ram_usada;
        if (sliderRAM != null) { sliderRAM.maxValue = dados.ram_total; sliderRAM.value = dados.ram_usada; }
        if (txtRAMDetalhe != null) txtRAMDetalhe.text = $"RAM: {dados.ram_usada / 1024}MB Usada / {ramLivre / 1024}MB Livre";

        long discoLivre = dados.disco_total - dados.disco_usado;
        if (sliderDisco != null) { sliderDisco.maxValue = dados.disco_total; sliderDisco.value = dados.disco_usado; }
        if (txtDiscoDetalhe != null) txtDiscoDetalhe.text = $"Disco: {dados.disco_usado / 1024}MB Usado / {discoLivre / 1024}MB Livre";

        if (dados.cpu_cores != null && prefabSliderCPU != null && containerCPUs != null)
        {
            while (slidersCpuCriados.Count < dados.cpu_cores.Count)
            {
                GameObject go = Instantiate(prefabSliderCPU, containerCPUs);
                slidersCpuCriados.Add(go.GetComponentInChildren<Slider>());
            }
            for (int i = 0; i < dados.cpu_cores.Count; i++)
            {
                slidersCpuCriados[i].value = dados.cpu_cores[i].percent;
                TMP_Text txt = slidersCpuCriados[i].GetComponentInChildren<TMP_Text>();
                if (txt != null) txt.text = $"Core {dados.cpu_cores[i].core_id}: {dados.cpu_cores[i].percent}%";
            }
        }

        if (dados.wifis != null)
        {
            foreach (var w in dados.wifis)
            {
                Color corEstado = w.estado_cor == 0 ? corWifiVerde : (w.estado_cor == 1 ? corWifiAmarelo : corWifiVermelho);

                float down = 0f, up = 0f;
                if (dados.lista_interfaces != null)
                {
                    foreach (var item in dados.lista_interfaces)
                    {
                        if (item.nome.Contains(w.banda))
                        {
                            down = item.download_mbps;
                            up = item.upload_mbps;
                        }
                    }
                }

                if (w.banda == "2.4GHz" && iconeWifi24 != null)
                {
                    iconeWifi24.color = corEstado;
                    iconeWifi24.GetComponent<WifiIndicatorVisual>()?.SetStatus(w.estado_cor, down, up);
                }
                if (w.banda == "5GHz" && iconeWifi50 != null)
                {
                    iconeWifi50.color = corEstado;
                    iconeWifi50.GetComponent<WifiIndicatorVisual>()?.SetStatus(w.estado_cor, down, up);
                }
            }
        }

        LayoutEquipamento l = dados.layout != null && dados.layout.espacamento > 0 ? dados.layout : layoutReserva;
        if (dados.lista_interfaces != null)
        {
            foreach (InterfaceItem item in dados.lista_interfaces)
            {
                if (string.IsNullOrEmpty(item.nome)) continue;
                if (item.nome.Contains("WiFi")) continue;

                if (!portas.TryGetValue(item.nome, out PortIndicatorVisual porta))
                    porta = CriarPorta(item.nome, l);

                porta.SetStatus(item.status == "UP", item.download_mbps, item.upload_mbps);
            }
        }
    }

    PortIndicatorVisual CriarPorta(string nome, LayoutEquipamento l)
    {
        int indice = portas.Count;
        GameObject go = new GameObject("Porta_" + nome);
        go.transform.SetParent(transform, false);

        go.transform.localPosition = new Vector3(l.origem_x + indice * l.espacamento, l.origem_y, l.origem_z);

        PortIndicatorVisual p = go.AddComponent<PortIndicatorVisual>();
        p.Configurar(nomeEquipamento, nome, Mathf.Clamp(l.espacamento * 0.9f, 0.02f, 0.06f));
        portas[nome] = p;
        return p;
    }

    void MostrarEstado(string mensagemPrincipal, string mensagemSecundaria)
    {
        if (txtNomeIdentity != null) txtNomeIdentity.text = mensagemPrincipal;
        if (txtUptime != null) txtUptime.text = mensagemSecundaria;

        if (txtPing != null) txtPing.text = "Ping: N/D";
        if (txtTemperatura != null) txtTemperatura.text = "Temp: N/D";
        if (txtVersaoOS != null) txtVersaoOS.text = "SO: N/D";

        if (sliderRAM != null) sliderRAM.value = 0;
        if (txtRAMDetalhe != null) txtRAMDetalhe.text = "RAM: A aguardar dados...";

        if (sliderDisco != null) sliderDisco.value = 0;
        if (txtDiscoDetalhe != null) txtDiscoDetalhe.text = "Disco: A aguardar dados...";

        if (iconeWifi24 != null) iconeWifi24.color = Color.gray;
        if (iconeWifi50 != null) iconeWifi50.color = Color.gray;
    }
}