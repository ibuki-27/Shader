using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeController : MonoBehaviour
{
    public void TitleToChange()
    {
        SceneManager.LoadScene("TitleScene");
    }

    public void StartToChange()
    {
        SceneManager.LoadScene("FactoryNight");
    }
}
