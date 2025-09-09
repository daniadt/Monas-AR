using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Fungsi-fungsi harus publik agar dapat diakses oleh event OnClick di Unity
    public void Exit()
    {
        Application.Quit();
        Debug.Log("Game Telah Keluar");
    }

    public void Quiz()
    {
        SceneManager.LoadScene("Quiz");
    }

    public void Play()
    {
        SceneManager.LoadScene("Play");
    }
}
