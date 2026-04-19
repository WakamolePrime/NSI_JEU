using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public int zombies;
    public TextMeshProUGUI zombiesText;

    void Update()
    {
        print(zombies);
        zombiesText.text = "Nombres de zombies en vie : "+zombies;
        if(zombies <= 0);
        {
            int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
            if(nextScene < SceneManager.sceneCountInBuildSettings)
                SceneManager.LoadScene(nextScene);
            else
                Debug.Log("Dernier niveau atteint !");
        }
    }
    public void AddZombie()
    {
        zombies +=1;
    }

    public void RemoveZombie() 
    {
        zombies -=1;
        if(zombies <= 0)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}

