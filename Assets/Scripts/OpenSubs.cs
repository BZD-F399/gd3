
using UnityEngine;
using TMPro;
using System.Collections;

public class OpeningSubtitles : MonoBehaviour
{
    public TextMeshProUGUI subtitleText;
    public float displayTime = 4f;

    void Start()
    {
        StartCoroutine(ShowSubtitle());
    }

    IEnumerator ShowSubtitle()
    {
        // Show the subtitle
        subtitleText.gameObject.SetActive(true);

        // Wait for a few seconds
        yield return new WaitForSeconds(displayTime);

        // Hide the subtitle
        subtitleText.gameObject.SetActive(false);
    }
}
