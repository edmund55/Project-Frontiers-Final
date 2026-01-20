using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CutsceneManager : MonoBehaviour
{
    public GameObject cutsceneUI;

    [Header("Story Images")]
    public Image storyImage;
    public Sprite[] storySprites;

    [Header("Fade")]
    public Image fadeImage;
    public float fadeDuration = 0.5f;
    public float imageDisplayTime = 2f;

    [Header("Music")]
    public AudioSource cutsceneSource;

    [Header("Skybox")]
    public Material beforeCutsceneSkybox;
    public Material afterCutsceneSkybox;

    //[Header("Player")]
    //public Player player;

    private bool cutscenePlaying = false;
    private bool hasPlayed = false;
    private Player player;

    private void Start()
    {
        player = FindFirstObjectByType<Player>();
    }

    public void PlayCutscene()
    {
        if (cutscenePlaying || hasPlayed) return;

        hasPlayed = true;
        cutsceneUI.SetActive(true);
        StartCoroutine(CutsceneRoutine());
    }
    public void StartCutsceneAudio()
    {
        BGM.Instance.PauseBGM();
        cutsceneSource.Play();
    }
    public void EndCutsceneAudio()
    {
        cutsceneSource.Stop();
        BGM.Instance.ResumeBGM();
    }

    IEnumerator CutsceneRoutine()
    {
        cutscenePlaying = true;

        // Disable player control
        player.DisableControl();

        StartCutsceneAudio();

        yield return FadeScreen(0f, 1f);

        for (int i = 0; i < storySprites.Length; i++)
        {
            storyImage.sprite = storySprites[i];
            yield return FadeImage(storyImage, 0f, 1f);
            yield return new WaitForSeconds(imageDisplayTime);
            yield return FadeImage(storyImage, 1f, 0f);
        }

        RenderSettings.skybox = afterCutsceneSkybox;
        DynamicGI.UpdateEnvironment();

        yield return FadeScreen(1f, 0f);

        EndCutsceneAudio();

        cutsceneUI.SetActive(false);

        player.RestoreControl();
        cutscenePlaying = false;
    }

    IEnumerator FadeImage(Image img, float from, float to)
    {
        float t = 0f;
        Color c = img.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(from, to, t / fadeDuration);
            img.color = c;
            yield return null;
        }
    }

    IEnumerator FadeScreen(float from, float to)
    {
        float t = 0f;
        Color c = fadeImage.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(from, to, t / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }
    }
}
