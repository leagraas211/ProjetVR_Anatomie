using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{ 
    public void ChangerScene(string Accueil)
    {
        SceneManager.LoadScene(Accueil);
    }
}