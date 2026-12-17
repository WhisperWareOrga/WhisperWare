using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButtonScript : MonoBehaviour
{
    public string zielSzene = "TestDialog";

    public void Update()
    {
        SceneManager.LoadScene(zielSzene);
    }
}
