using UnityEngine;

public class Audio : MonoBehaviour
{
    void Start()
    {
        int numOfMusicPlayers = FindObjectsByType<Audio>(FindObjectsSortMode.None).Length;

        if (numOfMusicPlayers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }   
}
