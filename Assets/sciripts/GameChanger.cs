using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameChanger : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            Debug.Log("WƒL[‚ª‰Ÿ‚³‚ê‚Ü‚µ‚½");
            SceneManager.LoadScene("TitleScene");
        }
    }
}