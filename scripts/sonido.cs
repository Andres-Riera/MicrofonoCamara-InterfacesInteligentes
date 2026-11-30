using UnityEngine;

public class sonido : MonoBehaviour
{
    AudioSource m_MyAudioSource;
    
    //Play the music
    bool m_Play;
    //Detect when you use the toggle, ensures music isn’t played multiple times
    bool m_ToggleChange;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_MyAudioSource = GetComponent<AudioSource>();
        //Ensure the toggle is set to true for the music to play at start-up
        m_Play = false;
    }

    // Update is called once per frame
    void Update()
    {
        //Check to see if you just set the toggle to positive
       if (m_Play && m_ToggleChange)
        {
            m_MyAudioSource.Play();
            m_ToggleChange = false;
        }
        //Check if you just set the toggle to false
        else if (!m_Play && m_ToggleChange)
        {
            m_MyAudioSource.Stop();
            m_ToggleChange = false;
        }
    }

  void OnTriggerEnter(Collider other)
  {
    if (other.gameObject.layer == 7) {
        m_Play = true;
        m_ToggleChange = true;
    }
  }
}
