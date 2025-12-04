using UnityEngine;

public class MouseHand : MonoBehaviour
{
    public RectTransform handTransform;
    public RectTransform pressedHandChild;
    public CanvasGroup canvasGroup;
    public Vector2 offset;

    Vector3 targetScale = Vector3.one;

    void Awake()
    {
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    void Update()
    {
        handTransform.position = Input.mousePosition + (Vector3)offset;

        if (Input.GetMouseButtonDown(0))
        {
            pressedHandChild.gameObject.SetActive(true);
            pressedHandChild.localScale = Vector3.zero;
        }

        if (Input.GetMouseButtonUp(0))
        {
            pressedHandChild.gameObject.SetActive(false);
        }

        if (pressedHandChild.gameObject.activeSelf)
        {
            pressedHandChild.localScale = Vector3.Lerp(pressedHandChild.localScale, targetScale, Time.deltaTime * 20);
        }
    }
}

