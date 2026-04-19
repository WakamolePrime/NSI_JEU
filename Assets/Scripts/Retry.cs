using UnityEngine;

public class Retry : MonoBehaviour

{
    public GameObject GameOverMenu;
    public PlayerHealth player;
    public void Retry_game()
    {
        GameOverMenu.SetActive(false);
        player.Respawn();
    }

}
