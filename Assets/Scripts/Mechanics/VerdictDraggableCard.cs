using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// UI drag source for one report card. Add this component to the root
/// ReportACard and ReportBCard objects, not to their TMP text children.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class VerdictDraggableCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Report Identity")]
    [SerializeField] private FinalVerdict reportVerdict = FinalVerdict.NotSubmitted;

    [Header("Controller Reference")]
    [SerializeField] private FinalVerdictController verdictController;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Canvas rootCanvas;

    private Transform homeParent;
    private int homeSiblingIndex;
    private Vector2 homeAnchorMin;
    private Vector2 homeAnchorMax;
    private Vector2 homeAnchoredPosition;
    private Vector2 homeSizeDelta;
    private Vector2 homePivot;
    private Quaternion homeLocalRotation;
    private Vector3 homeLocalScale;
    private bool hasCapturedHomeLayout;

    private float originalAlpha;
    private bool originalInteractable;
    private bool originalBlocksRaycasts;
    private bool isDragging;
    private bool dropAccepted;
    private Vector3 pointerOffset;

    public FinalVerdict ReportVerdict => reportVerdict;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        rootCanvas = GetComponentInParent<Canvas>()?.rootCanvas;

        CaptureHomeLayoutIfNeeded();

        if (reportVerdict != FinalVerdict.ReportA && reportVerdict != FinalVerdict.ReportB)
        {
            Debug.LogError(
                "VerdictDraggableCard: Set Report Verdict to ReportA or ReportB in the Inspector.",
                this
            );
        }

        if (verdictController == null)
        {
            Debug.LogWarning("VerdictDraggableCard: FinalVerdictController reference is not assigned.", this);
        }
    }

    private void OnDisable()
    {
        if (isDragging)
        {
            RestoreOriginalTransform();
            isDragging = false;
            dropAccepted = false;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isDragging || verdictController == null || !verdictController.CanBeginDrag())
            return;

        if (rootCanvas == null)
            rootCanvas = GetComponentInParent<Canvas>()?.rootCanvas;

        if (rootCanvas == null)
        {
            Debug.LogError("VerdictDraggableCard: No parent Canvas was found.", this);
            return;
        }

        CaptureHomeLayoutIfNeeded();

        Vector2 currentRectSize = rectTransform.rect.size;
        Vector3 currentWorldPosition = rectTransform.position;

        originalAlpha = canvasGroup.alpha;
        originalInteractable = canvasGroup.interactable;
        originalBlocksRaycasts = canvasGroup.blocksRaycasts;

        RectTransform canvasRect = rootCanvas.transform as RectTransform;
        if (canvasRect != null &&
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                canvasRect,
                eventData.position,
                eventData.pressEventCamera,
                out Vector3 pointerWorldPosition
            ))
        {
            pointerOffset = currentWorldPosition - pointerWorldPosition;
        }
        else
        {
            pointerOffset = Vector3.zero;
        }

        transform.SetParent(rootCanvas.transform, true);
        transform.SetAsLastSibling();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = homePivot;
        rectTransform.sizeDelta = currentRectSize;
        rectTransform.position = currentWorldPosition;

        // Let the Drop Zone receive the raycast while this card is being dragged.
        canvasGroup.blocksRaycasts = false;
        isDragging = true;
        dropAccepted = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || rootCanvas == null)
            return;

        RectTransform canvasRect = rootCanvas.transform as RectTransform;
        if (canvasRect == null)
            return;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 pointerWorldPosition
        ))
        {
            rectTransform.position = pointerWorldPosition + pointerOffset;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        RestoreOriginalTransform();
        isDragging = false;

        if (dropAccepted)
        {
            verdictController?.HandleCardDragEnded(true);
        }
        else
        {
            RestoreOriginalCanvasGroup();
            verdictController?.HandleCardDragEnded(false);
        }

        dropAccepted = false;
    }

    /// <summary>Called by VerdictDropZone after the drop attempt.</summary>
    public void SetDropAccepted(bool accepted)
    {
        dropAccepted = accepted;
    }

    /// <summary>Locks or unlocks the card after verdict submission/reset.</summary>
    public void SetLocked(bool locked)
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            return;

        canvasGroup.interactable = !locked;
        canvasGroup.blocksRaycasts = !locked;
        canvasGroup.alpha = locked ? 0.55f : 1f;
    }

    /// <summary>
    /// Restores the card to its original resting parent, anchors, size, and unlocked state.
    /// Called on new playthrough reset and when entering Night.
    /// </summary>
    public void ResetToHome()
    {
        isDragging = false;
        dropAccepted = false;
        RestoreOriginalTransform();
        SetLocked(false);

        if (!gameObject.activeSelf)
            gameObject.SetActive(true);
    }

    private void CaptureHomeLayoutIfNeeded()
    {
        if (hasCapturedHomeLayout)
            return;

        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        homeParent = transform.parent;
        homeSiblingIndex = transform.GetSiblingIndex();
        homeAnchorMin = rectTransform.anchorMin;
        homeAnchorMax = rectTransform.anchorMax;
        homeAnchoredPosition = rectTransform.anchoredPosition;
        homeSizeDelta = rectTransform.sizeDelta;
        homePivot = rectTransform.pivot;
        homeLocalRotation = transform.localRotation;
        homeLocalScale = transform.localScale;
        hasCapturedHomeLayout = true;
    }

    private void RestoreOriginalTransform()
    {
        if (!hasCapturedHomeLayout || homeParent == null)
            return;

        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        transform.SetParent(homeParent, false);
        transform.SetSiblingIndex(Mathf.Clamp(homeSiblingIndex, 0, homeParent.childCount - 1));
        rectTransform.anchorMin = homeAnchorMin;
        rectTransform.anchorMax = homeAnchorMax;
        rectTransform.pivot = homePivot;
        rectTransform.sizeDelta = homeSizeDelta;
        rectTransform.anchoredPosition = homeAnchoredPosition;
        rectTransform.localRotation = homeLocalRotation;
        rectTransform.localScale = homeLocalScale;
    }

    private void RestoreOriginalCanvasGroup()
    {
        if (canvasGroup == null)
            return;

        canvasGroup.alpha = originalAlpha;
        canvasGroup.interactable = originalInteractable;
        canvasGroup.blocksRaycasts = originalBlocksRaycasts;
    }
}
