using UnityEngine;

public class microfono : MonoBehaviour
{
    AudioSource m_MyAudioSource;
    string dispositivoMic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_MyAudioSource = GetComponent<AudioSource>();
        if (Microphone.devices.Length > 0)
        {
            dispositivoMic = Microphone.devices[0];
        }
        else
        {
            Debug.LogError("No se encontró ningún micrófono.");
        }
        Debug.Log("hola");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            m_MyAudioSource.Play();
            Debug.Log("Reproducir");
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            m_MyAudioSource.Stop();
            m_MyAudioSource.clip = Microphone.Start(dispositivoMic, false, 10, 44100);
            Debug.Log("Grabando...");
        }
        
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (Microphone.IsRecording(dispositivoMic))
            {
                Microphone.End(dispositivoMic);
                Debug.Log("Stop");
            }
        }
    }
}
