using System.Collections.Generic;
using UnityEngine;

public static class ConfigRede
{
    const string ChavePrefsIp = "api_ip";
    const string ChavePrefsKey = "api_key";

    public static string Ip = "";
    public static string ApiKey = "";
    public static string Porta = "5000";
    

    public static string UrlBase { get { return "http://" + Ip + ":" + Porta; } }

    public static void CarregarGuardado()
    {
        Ip = PlayerPrefs.GetString(ChavePrefsIp, Ip);
        ApiKey = PlayerPrefs.GetString(ChavePrefsKey, ApiKey);
    }

    public static void GuardarDefinicoes(string novoIp, string novaKey)
    {
        if (!string.IsNullOrWhiteSpace(novoIp)) Ip = novoIp.Trim();
        if (!string.IsNullOrWhiteSpace(novaKey)) ApiKey = novaKey.Trim();

        PlayerPrefs.SetString(ChavePrefsIp, Ip);
        PlayerPrefs.SetString(ChavePrefsKey, ApiKey);
        PlayerPrefs.Save();
    }
}

[System.Serializable]
public class LayoutEquipamento
{
    public float origem_x, origem_y, origem_z, espacamento, espacamento_y;
    public int colunas;
}

[System.Serializable]
public class CpuCore
{
    public int core_id;
    public int percent;
}

[System.Serializable]
public class WifiStatus
{
    public string banda;
    public int estado_cor;
    public int clientes;
}

[System.Serializable]
public class InterfaceItem
{
    public string nome;
    public string status;
    public float download_mbps;
    public float upload_mbps;
}

[System.Serializable]
public class DadosRouter
{
    public string equipamento;
    public string estado_geral;
    public string uptime, identidade, versao_os, ping, temperatura;
    public List<CpuCore> cpu_cores;
    public long ram_total, ram_usada;
    public long disco_total, disco_usado;
    public List<WifiStatus> wifis;
    public List<InterfaceItem> lista_interfaces;
    public LayoutEquipamento layout;
}