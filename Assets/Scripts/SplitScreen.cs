using UnityEngine;

public class SplitScreen : MonoBehaviour
{
    public GameObject splitLine; // arrasta a linha do Canvas aqui

    void Start()
    {
        Invoke("Setup", 0.3f);
    }

    void Setup()
    {
        Camera[] cams = Camera.allCameras;

        if (cams.Length >= 2)
        {
            // ativa divisão
            cams[0].rect = new Rect(0, 0, 0.5f, 1);
            cams[1].rect = new Rect(0.5f, 0, 0.5f, 1);

            if (splitLine != null)
                splitLine.SetActive(true);
        }
        else
        {
            // tela cheia
            if (cams.Length == 1)
            {
                cams[0].rect = new Rect(0, 0, 1, 1);
            }

            if (splitLine != null)
                splitLine.SetActive(false);
        }
    }
}