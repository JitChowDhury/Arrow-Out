using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class DemoAdSimulator : MonoBehaviour
{
    public GameObject adOverlay;
    public TMP_Text adText;

    public void PlayFakeAd(System.Action onAdFinished = null)
    {
        if (adOverlay == null)
        {
            Debug.LogWarning("⚠️ Ad Overlay not assigned!");
            onAdFinished?.Invoke();
            return;
        }

        StartCoroutine(PlayFakeAdRoutine(onAdFinished));
    }

    IEnumerator PlayFakeAdRoutine(System.Action onAdFinished)
    {
        adOverlay.SetActive(true);
        adText.text = "Playing Ad...";
        yield return new WaitForSeconds(2.5f);
        adText.text = "Ad Finished!";
        yield return new WaitForSeconds(0.8f);
        adOverlay.SetActive(false);

        onAdFinished?.Invoke();
    }
}
