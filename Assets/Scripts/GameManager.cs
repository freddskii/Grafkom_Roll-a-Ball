using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public GameObject restartButton;

    public AudioSource sfxSource;
    public AudioClip pickupSfx;
    public AudioClip jumpSfx;
    public AudioClip winSfx;
    public AudioClip loseSfx;

    private float elapsedTime;
    private bool isGameEnded;

    void Start()
    {
        if (sfxSource == null) sfxSource = GetComponent<AudioSource>();
        restartButton.SetActive(false);
        UpdateTimerText();
    }

    void Update()
    {
        if (!isGameEnded)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerText();
        }

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    void UpdateTimerText()
    {
        timerText.text = "Time: " + elapsedTime.ToString("F1") + "s";
    }

    void PlaySfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
    }

    public void PlayPickupSfx() => PlaySfx(pickupSfx);
    public void PlayJumpSfx() => PlaySfx(jumpSfx);
    public void OnPlayerWin() => EndGame(winSfx);
    public void OnPlayerLose() => EndGame(loseSfx);

    void EndGame(AudioClip clip)
    {
        if (isGameEnded) return;
        isGameEnded = true;
        restartButton.SetActive(true);
        PlaySfx(clip);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}