using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSoundOnly : MonoBehaviour, IPointerEnterHandler
{
    public AudioSource audioSource;   // Drag your AudioManager's AudioSource here
    public AudioClip clickAndHoverSound; // Assign your click sound here

    private Button button;

    void Start()
    {
        // Get the Button component to detect clicks
        button = GetComponent<Button>();
        if (button != null)
            button.onClick.AddListener(OnButtonClick);
    }

    // Hover sound
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (audioSource != null && clickAndHoverSound != null)
            audioSource.PlayOneShot(clickAndHoverSound);
    }

    // Click sound
    private void OnButtonClick()
    {
        if (audioSource != null && clickAndHoverSound != null)
            audioSource.PlayOneShot(clickAndHoverSound);
    }
}
