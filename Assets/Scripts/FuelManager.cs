
using System.Collections;
using TMPro;
using UnityEngine;

public class FuelManager : MonoBehaviour
{
    [Header("Fuel Settings")]
    [SerializeField] private int totalFuelCans = 3;

    private int collectedFuelCans = 0;

    [Header("Subtitle Settings")]
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private float subtitleDuration = 3f;

    private Coroutine subtitleCoroutine;

    private void Start()
    {
        // Hide the subtitles when the game starts.
        if (subtitleText != null)
        {
            subtitleText.text = "";
        }
    }

    public void CollectFuelCan()
    {
        // Count the collected fuel can.
        collectedFuelCans++;

        // Check whether this was the final fuel can.
        if (collectedFuelCans >= totalFuelCans)
        {
            ShowSubtitle("Are those eyes? I have to leave");
        }
        else
        {
            ShowSubtitle("It's empty");
        }
    }

    public void ShowSubtitle(string message)
    {
        if (subtitleText == null)
        {
            Debug.LogWarning("Subtitle Text has not been assigned!");
            return;
        }

        // Stop the previous subtitle timer if one is running.
        if (subtitleCoroutine != null)
        {
            StopCoroutine(subtitleCoroutine);
        }

        // Display the new subtitle.
        subtitleText.text = message;

        // Start a timer to hide it.
        subtitleCoroutine = StartCoroutine(HideSubtitleAfterDelay());
    }

    private IEnumerator HideSubtitleAfterDelay()
    {
        yield return new WaitForSeconds(subtitleDuration);

        subtitleText.text = "";
        subtitleCoroutine = null;
    }
}
