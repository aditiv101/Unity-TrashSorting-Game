using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro; // Needed for TextMeshPro

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Vector3 hoverScale = new Vector3(1.1f, 1.1f, 1.1f); // button scales on hover
    public Color hoverButtonColor = Color.yellow; // button background color on hover
    public Color hoverTextColor = Color.black;   // text color on hover

    private Vector3 originalScale;
    private Color originalButtonColor;
    private Color originalTextColor;

    private Image buttonImage;
    private TMP_Text buttonText;

    void Start()
    {
        originalScale = transform.localScale;

        // Get the Image component for the button background
        buttonImage = GetComponent<Image>();
        if (buttonImage != null)
            originalButtonColor = buttonImage.color;

        // Get the TMP Text component in the child
        buttonText = GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
            originalTextColor = buttonText.color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = hoverScale;

        if (buttonImage != null)
            buttonImage.color = hoverButtonColor;

        if (buttonText != null)
            buttonText.color = hoverTextColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = originalScale;

        if (buttonImage != null)
            buttonImage.color = originalButtonColor;

        if (buttonText != null)
            buttonText.color = originalTextColor;
    }
}
