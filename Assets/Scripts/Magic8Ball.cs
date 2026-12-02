using System.Collections;
using TMPro;
using UnityEngine;

public class Magic8Ball : MonoBehaviour
{
    public TextMeshProUGUI answerText;
    public AudioSource audioSource;
    public AudioClip audioClip;
    private bool isAnimating = false;
    
    /// <summary>
    /// This function reads the Magic8BallAnswers.txt file in the resources folder, and then splits the content of
    /// the file into it's individual lines and chooses a random entry in the list. There are only twenty lines in the default .txt file, so
    /// it is quite common for some messages to not be displayed for a while, or for the same message to display multiple times in a row.
    /// </summary>
    private string GetMessage()
    {
        var textFile = Resources.Load<TextAsset>("Magic8BallAnswers");
        if (!textFile)
        {
            //This literally cannot happen unless you delete the .txt file from the project directory. Please don't do that.
            return "<No Answer Source Provided>";
        }
        var lines = textFile.text.Split('\n');
        var randomLine = Random.Range(0, lines.Length);
        return lines[randomLine];
    }

    public void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
        Answer();
    }
    /// <summary>
    /// The loop logic that allows the player to get a random answer from the Magic 8 Ball. I added a sound effect for memetic purposes that prevents
    /// the player from refreshing until it ends. The sound effect was shortened and digitally altered from its original source to make the wait less tedious.
    /// </summary>
    private void Answer()
    {
        if (!Input.GetKeyDown(KeyCode.Space))
        {
            return;
        }
        if (isAnimating)
        {
            return;
        }
        isAnimating = true;
        audioSource.clip = audioClip;
        audioSource.Play();
        answerText.SetText(GetMessage());
        StartCoroutine(Wait());
    }
    /// <summary>
    /// This coroutine prevents the player from refreshing the Magic 8 Ball until the sound effect finishes playing.
    /// </summary>
    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(audioClip.length);
        isAnimating = false;
    }
}
