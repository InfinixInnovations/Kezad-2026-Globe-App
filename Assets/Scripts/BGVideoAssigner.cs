using UnityEngine;
using UnityEngine.Video;

public class BGVideoAssigner : MonoBehaviour
{
    [SerializeField] string m_path;
    [SerializeField] VideoPlayer m_bg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_path = $"{Application.streamingAssetsPath}/01 MAIN BG.webm";
        m_bg.url= m_path;
        m_bg.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
