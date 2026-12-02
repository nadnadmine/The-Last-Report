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

    private Transform originalParent;
    private int originalSiblingIndex;
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;
    private Vector3 originalLocalScale;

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

        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();
        originalLocalPosition = transform.localPosition;
        originalLocalRotation = transform.localRotation;
        originalLocalScale = transform.localScale;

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
            pointerOffset = rectTransform.position - pointerWorldPosition;
        }
        else
        {
            pointerOffset = Vector3.zero;
        }

        transform.SetParent(rootCanvas.transform, true);
        transform.SetAsLastSibling();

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

    private void RestoreOriginalTransform()
    {
        if (originalParent != null)
        {
            transform.SetParent(originalParent, false);
            transform.SetSiblingIndex(Mathf.Clamp(originalSiblingIndex, 0, originalParent.childCount - 1));
            transform.localPosition = originalLocalPosition;
            transform.localRotation = originalLocalRotation;
            transform.localScale = originalLocalScale;
        }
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
