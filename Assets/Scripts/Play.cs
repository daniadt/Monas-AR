using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Play : MonoBehaviour
{
    public void Kembali()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Info()
    {
        SceneManager.LoadScene("InfoMonas");
    }
}
