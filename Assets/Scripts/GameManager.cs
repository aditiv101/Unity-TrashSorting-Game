using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // Singleton

    private int totalTrash;
    private int sortedTrash = 0;
    private bool gameEnded = false;
    private TrashSpawner trashSpawner;
    [SerializeField] private GameOverUI gameOverUI;
    [SerializeField] private int targetToSort = -1; // -1 uses scene count
    private float nextPollTime = 0f;

    private void Awake()
    {
        // Ensure only one instance exists
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // Count all trash in the scene
        int sceneTrash = FindObjectsOfType<Trash>().Length;
        totalTrash = targetToSort > 0 ? targetToSort : sceneTrash;
        Debug.Log("Total trash in scene: " + totalTrash);

        trashSpawner = FindObjectOfType<TrashSpawner>();
        if (gameOverUI == null)
        {
            gameOverUI = FindObjectOfType<GameOverUI>(true);
            if (gameOverUI == null)
            {
                gameOverUI = GameOverUI.CreateDefault();
                Debug.Log("[GameManager] Created default GameOverUI at Start.");
            }
        }
    }

    private void Update()
    {
        if (gameEnded) return;
        // Poll periodically to be extra safe with destruction timing
        if (Time.unscaledTime >= nextPollTime)
        {
            nextPollTime = Time.unscaledTime + 0.2f;
            int remaining = FindObjectsOfType<Trash>().Length;
            if (remaining == 0 && sortedTrash >= 0)
            {
                Debug.Log("[GameManager] Update poll detected no trash remaining. Ending game.");
                EndGame();
            }
        }
    }

    public void TrashSorted()
    {
        if (gameEnded) return;
        sortedTrash++;
        // Wait one frame so destroyed objects are removed from scene queries
        StartCoroutine(CheckEndNextFrame());
    }

    private bool AllTrashCleared()
    {
        // If spawner is finite and stopped, and no Trash remains, game is over.
        bool spawnerDone = trashSpawner == null || !trashSpawner.IsSpawning();
        bool noTrashLeft = FindObjectsOfType<Trash>().Length == 0;
        // If there is no spawner (pre-placed items only), rely on count.
        if (trashSpawner == null)
        {
            return true;
        }
        // If maxSpawns < 0 (infinite), only end when there is no Trash left currently and count met.
        return spawnerDone || noTrashLeft;
    }

    private System.Collections.IEnumerator CheckEndNextFrame()
    {
        // wait a frame so Destroy() completes, then a tiny unscaled delay for safety
        yield return null;
        yield return new UnityEngine.WaitForSecondsRealtime(0.02f);
        if (gameEnded) yield break;

        int remaining = FindObjectsOfType<Trash>().Length;
        bool countReached = sortedTrash >= totalTrash;
        bool noneLeft = remaining == 0;
        Debug.Log($"[GameManager] Check end: sorted={sortedTrash}/{totalTrash}, remaining={remaining}, countReached={countReached}, noneLeft={noneLeft}");
        if (countReached || noneLeft)
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        if (gameEnded) return;
        gameEnded = true;

        if (trashSpawner != null)
        {
            trashSpawner.StopSpawning();
        }

        // Stop player input if needed
        Time.timeScale = 0f;

        int finalScore = ScoreManager.instance != null ? ScoreManager.instance.GetScore() : 0;
        Debug.Log("🎉 All trash sorted! Final Score: " + finalScore);

        if (gameOverUI != null)
        {
            gameOverUI.Show(finalScore);
        }
        else
        {
            // Ensure UI exists even if missing earlier
            gameOverUI = GameOverUI.CreateDefault();
            if (gameOverUI != null)
            {
                Debug.Log("[GameManager] Created default GameOverUI at EndGame.");
                gameOverUI.Show(finalScore);
            }
            else
            {
                // Fallback
                Debug.LogWarning("[GameManager] GameOverUI could not be created; loading MainMenu.");
                GoToMainMenu();
            }
        }
    }

    private void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // Replace with your scene name
    }
}
