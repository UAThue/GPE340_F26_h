using UnityEngine;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{

    public Image[] livesImages;
    public ControllerPlayer playerToTrack;

    // Update is called once per frame
    void Update()
    {
        UpdateLives(playerToTrack.lives);
    }

    void UpdateLives(int numLives)
    {
        for (int i = 0; i < livesImages.Length; i++)
        {
            if (i < numLives)
            {
                livesImages[i].enabled = true;
            } else
            {
                livesImages[i].enabled = false;
            }
        }
    }
}
