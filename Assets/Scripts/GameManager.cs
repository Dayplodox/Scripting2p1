using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
  public static GameManager Instance {  get; private set; }

    [Header("Win Condition")]
    [SerializeField] private int WinKeys = 6;
    private int currentKeys = 0;

    public AudioSource gameAudio;
    public AudioClip victorySound;
    public AudioClip defeatSound;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI counter;
    [SerializeField] private TextMeshProUGUI endText;
    [SerializeField] private GameObject restart;


    private void Awake()
    {

        Time.timeScale = 1f;
        if(Instance == null) 
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        endText.gameObject.SetActive(false);
        restart.gameObject.SetActive(false);
        RefreshCounter();
    }

    public void AddKey()
    {
        currentKeys++;
        RefreshCounter();
        Debug.Log($"Keys: {currentKeys} out of {WinKeys}");

        if(currentKeys >= WinKeys)
        {
            Victory();
        }
    }

    private void RefreshCounter()
    {
        counter.text = $"Keys: {currentKeys} out of {WinKeys}";
    }

    public void Victory()
    {

        if (gameAudio != null && victorySound != null)
        {
            gameAudio.PlayOneShot(victorySound);
        }

        Debug.Log("Escape has been succesful, you win!");
        Time.timeScale = 0f;
        UnlockCursor();

        endText.gameObject.SetActive(true);
        endText.text = "You Win!";

        restart.SetActive(true);
    }

    public void Defeat()
    {

        if (gameAudio != null && victorySound != null)
        {
            gameAudio.PlayOneShot(defeatSound);
        }
        Debug.Log("You have been catched, You Lose!");
        Time.timeScale = 1f;
        UnlockCursor();

        endText.gameObject.SetActive(true);
        endText.text = "You Lose!";

        restart.SetActive(true);

    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
