using UnityEngine;
using System.IO;

public class camara : MonoBehaviour
{
    private Material tvMaterial;
    int captureCounter = 1;
    private Material originMaterial;
    private WebCamTexture webcamTexture;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;
        webcamTexture = new WebCamTexture();
        Debug.Log(webcamTexture.deviceName);
        originMaterial = tvMaterial;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (webcamTexture.isPlaying)
            {
                webcamTexture.Stop();
                Debug.Log("Webcam stopped.");
                tvMaterial = originMaterial;
            }
            else
            {
                webcamTexture.Play();
                Debug.Log("Webcam started.");
            }
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            if (webcamTexture.isPlaying)
            {
                webcamTexture.Pause();
                Debug.Log("Webcam paused.");
            }
        }

        if (Input.GetKeyDown(KeyCode.V) && webcamTexture.isPlaying)
        {
            Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
            snapshot.SetPixels(webcamTexture.GetPixels());
            snapshot.Apply();
            string carpetaDestino = Path.Combine(Application.dataPath, "Capturas").Replace("\\", "/");
            if (!Directory.Exists(carpetaDestino))
            {
                Directory.CreateDirectory(carpetaDestino);
            }
            string ruta = Path.Combine(carpetaDestino, "captura_" + captureCounter.ToString() + ".png");
            File.WriteAllBytes(ruta, snapshot.EncodeToPNG());

            // Liberar la textura de la RAM para evitar fugas de memoria (Memory Leaks)
            Destroy(snapshot);

            Debug.Log("Imagen guardada en: " + ruta);
            captureCounter++;
        }

        if (webcamTexture.isPlaying)
        {
            tvMaterial.mainTexture = webcamTexture;
        }
    }
}
