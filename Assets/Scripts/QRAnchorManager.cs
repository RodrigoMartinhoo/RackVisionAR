using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using ZXing;
using ZXing.Common;

public class QRAnchorManager : MonoBehaviour
{
    [Header("Referências (arrasta da cena)")]
    [Tooltip("A câmara AR (dentro do XR Origin). Se vazio, usa Camera.main.")]
    public Camera arCamera;
    [Tooltip("ARCameraManager da AR Camera. Se vazio, procura sozinho.")]
    public ARCameraManager cameraManager;
    [Tooltip("ARRaycastManager do XR Origin. Se vazio, procura sozinho.")]
    public ARRaycastManager raycastManager;

    [Header("Prefab")]
    [Tooltip("Prefab_Equipamento (tem o GerenciadorEquipamento).")]
    public GameObject prefabEquipamento;

    [Header("Leitura")]
    [Tooltip("Só lê QR quando isto está ligado (o UIManager controla).")]
    public bool aDigitalizar;
    [Tooltip("Tenta descodificar 1 em cada N frames. Mais alto = poupa bateria.")]
    public int processarACadaNFrames = 6;
    [Tooltip("Se o ARCore não achar superfície, coloca o equipamento a esta distância (m).")]
    public float distanciaReservaMetros = 0.5f;


    public event Action<string> OnEquipamentoDetetado;

    readonly HashSet<string> jaCriados = new HashSet<string>();
    readonly List<GameObject> ancoras = new List<GameObject>();
    readonly List<ARRaycastHit> hitsTemp = new List<ARRaycastHit>();

    BarcodeReaderGeneric leitor;
    int contadorFrames;
    bool aProcessar;

    void Awake()
    {
        if (arCamera == null) arCamera = Camera.main;
        if (cameraManager == null) cameraManager = FindAnyObjectByType<ARCameraManager>();
        if (raycastManager == null) raycastManager = FindAnyObjectByType<ARRaycastManager>();

        leitor = new BarcodeReaderGeneric
        {
            AutoRotate = false,
            Options = new DecodingOptions
            {
                TryHarder = false,
                PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE }
            }
        };
    }

    void OnEnable()
    {
        if (cameraManager != null) cameraManager.frameReceived += AoReceberFrame;
    }

    void OnDisable()
    {
        if (cameraManager != null) cameraManager.frameReceived -= AoReceberFrame;
    }

    void AoReceberFrame(ARCameraFrameEventArgs args)
    {
        if (!aDigitalizar || aProcessar) return;

        contadorFrames++;
        if (contadorFrames % Mathf.Max(1, processarACadaNFrames) != 0) return;

        XRCpuImage imagem;
        if (cameraManager == null || !cameraManager.TryAcquireLatestCpuImage(out imagem)) return;

        aProcessar = true;
        int largura, altura;
        byte[] rgba = ConverterImagem(imagem, out largura, out altura);

        if (rgba == null)
        {
            aProcessar = false;
            return;
        }

        StartCoroutine(DescodificarEmSegundoPlano(rgba, largura, altura));
    }

    byte[] ConverterImagem(XRCpuImage imagem, out int largura, out int altura)
    {
        largura = imagem.width / 2;
        altura = imagem.height / 2;

        try
        {
            var parametros = new XRCpuImage.ConversionParams
            {
                inputRect = new RectInt(0, 0, imagem.width, imagem.height),
                outputDimensions = new Vector2Int(largura, altura),
                outputFormat = TextureFormat.RGBA32,
                transformation = XRCpuImage.Transformation.None
            };

            int tamanho = imagem.GetConvertedDataSize(parametros);
            var buffer = new NativeArray<byte>(tamanho, Allocator.Temp);
            try
            {
                imagem.Convert(parametros, buffer);
                return buffer.ToArray();
            }
            finally
            {
                buffer.Dispose();
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[QR] Falha a converter imagem: " + e.Message);
            return null;
        }
        finally
        {
            imagem.Dispose();
        }
    }

    IEnumerator DescodificarEmSegundoPlano(byte[] rgba, int largura, int altura)
    {
        Task<Result> tarefa = Task.Run(() => Descodificar(rgba, largura, altura));
        while (!tarefa.IsCompleted) yield return null;

        if (tarefa.Status == TaskStatus.RanToCompletion &&
            tarefa.Result != null &&
            !string.IsNullOrWhiteSpace(tarefa.Result.Text) &&
            aDigitalizar)
        {
            CriarEquipamento(tarefa.Result.Text.Trim());
        }

        aProcessar = false;
    }

    Result Descodificar(byte[] rgba, int largura, int altura)
    {
        try
        {
            var fonte = new RGBLuminanceSource(rgba, largura, altura,
                                               RGBLuminanceSource.BitmapFormat.RGBA32);
            return leitor.Decode(fonte);
        }
        catch (Exception)
        {
            return null;
        }
    }

    void CriarEquipamento(string nomeEquipamento)
    {
        if (jaCriados.Contains(nomeEquipamento)) return;
        if (prefabEquipamento == null)
        {
            Debug.LogError("[QR] Falta arrastar o Prefab_Equipamento no QRAnchorManager.");
            return;
        }

        Vector3 posicao;
        Quaternion rotacao;
        CalcularPose(out posicao, out rotacao);

        GameObject ancora = new GameObject("Ancora_" + nomeEquipamento);
        ancora.transform.SetPositionAndRotation(posicao, rotacao);
        ancora.AddComponent<ARAnchor>();

        GameObject equipamento = Instantiate(prefabEquipamento, ancora.transform);
        equipamento.transform.localPosition = Vector3.zero;
        equipamento.transform.localRotation = Quaternion.identity;

        var gerenciador = equipamento.GetComponent<GerenciadorEquipamento>();
        if (gerenciador != null)
            gerenciador.Inicializar(nomeEquipamento);
        else
            Debug.LogError("[QR] O Prefab_Equipamento não tem o GerenciadorEquipamento.");

        jaCriados.Add(nomeEquipamento);
        ancoras.Add(ancora);
        aDigitalizar = false;

        if (OnEquipamentoDetetado != null) OnEquipamentoDetetado(nomeEquipamento);
    }

    void CalcularPose(out Vector3 posicao, out Quaternion rotacao)
    {
        Transform cam = (arCamera != null ? arCamera : Camera.main).transform;

        Vector2 centro = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        bool acertou = raycastManager != null &&
                       raycastManager.Raycast(centro, hitsTemp,
                           TrackableType.PlaneWithinPolygon | TrackableType.FeaturePoint) &&
                       hitsTemp.Count > 0;

        posicao = acertou
            ? hitsTemp[0].pose.position
            : cam.position + cam.forward * distanciaReservaMetros;

        Vector3 direcao = posicao - cam.position;
        direcao.y = 0f;
        if (direcao.sqrMagnitude < 0.0001f)
        {
            direcao = cam.forward;
            direcao.y = 0f;
        }
        if (direcao.sqrMagnitude < 0.0001f) direcao = Vector3.forward;

        rotacao = Quaternion.LookRotation(direcao.normalized, Vector3.up);
    }

    public void LimparEquipamentos()
    {
        foreach (GameObject a in ancoras)
            if (a != null) Destroy(a);

        ancoras.Clear();
        jaCriados.Clear();
        aDigitalizar = false;
    }
}