using UnityEngine;

public class Bin : MonoBehaviour
{
    public TrashType acceptedType; // Set in Inspector

    private void OnTriggerEnter2D(Collider2D other)
    {
        Trash trash = other.GetComponent<Trash>();
        if (trash != null)
        {
            if (trash.trashType == acceptedType)
            {
                Debug.Log("✅ Correctly sorted: " + trash.name);
                if (ScoreManager.instance != null)
                {
                    ScoreManager.instance.AddScore(10);  // +10 for correct
                }
                Destroy(other.gameObject);

                // Notify GameManager
                if (GameManager.instance != null)
                {
                    GameManager.instance.TrashSorted();
                }
            }

            else
            {
                Debug.Log("❌ Wrong bin for: " + trash.name);
                if (ScoreManager.instance != null)
                {
                    ScoreManager.instance.SubtractScore(5); // -5 for wrong
                }
            }
        }
    }
}
