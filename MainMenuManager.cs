using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;


public class MainMenu : MonoBehaviour
{

    public Sprite tutorialImage;
    public TextMeshProUGUI controlsX;

    public Button controlsClose;
    public GameObject tutorial;

    void Start()
    {
        hideControls();
    }
    public void PlayGame()
    {
        
        SceneManager.LoadScene("MainGame");
    }

    public void showControls()
    {
        tutorial.GetComponent<UnityEngine.UI.Image>().enabled = true;
        controlsClose.GetComponent<UnityEngine.UI.Image>().enabled = true;
        controlsX.text = "X";
        
    }

    public void hideControls()
    {
        tutorial.GetComponent<UnityEngine.UI.Image>().enabled = false;
        controlsClose.GetComponent<UnityEngine.UI.Image>().enabled = false;
        controlsX.text = null;
    }
}