using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class TitleManager : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            Debug.Log("SƒL[‚ª‰Ÿ‚³‚ê‚Ü‚µ‚½");
            SceneManager.LoadScene("GemeScene");
        }
    }
}