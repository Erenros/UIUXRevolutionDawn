using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonHoverScaleSmooth : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Scale")]
    [SerializeField] public float scaleMultiplier = 1.2f;

    [Header("Smooth")]
    [SerializeField] public float smoothSpeed = 10f;

    private Vector3 baseScale;
    private Vector3 targetScale;

    void Awake()
    {
        baseScale = transform.localScale;
        targetScale = baseScale;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.unscaledDeltaTime * smoothSpeed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = baseScale * scaleMultiplier;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = baseScale;
    }
}
