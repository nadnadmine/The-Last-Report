using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// UI drop target for Daendels. Place this component on DaendelsDropZone,
/// whose Image must have Raycast Target enabled.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Image))]
public class VerdictDropZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Controller Reference")]
    [SerializeField] private FinalVerdictController verdictController;

    [Header("Optional Visual Highlight")]
    [SerializeField] private GameObject dropZoneHighlight;
    [SerializeField] private CharacterMovementController daendelsMovement;

    private Image dropZoneImage;

    private void Awake()
    {
        dropZoneImage = GetComponent<Image>();
        dropZoneImage.raycastTarget = true;

        if (dropZoneHighlight != null)
            dropZoneHighlight.SetActive(false);

        if (verdictController == null)
        {
            Debug.LogWarning("VerdictDropZone: FinalVerdictController reference is not assigned.", this);
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (dropZoneHighlight != null)
            dropZoneHighlight.SetActive(false);

        if (daendelsMovement != null)
            daendelsMovement.SetApproachReaction(false);

        if (verdictController == null || eventData.pointerDrag == null)
            return;

        VerdictDraggableCard draggedCard =
            eventData.pointerDrag.GetComponent<VerdictDraggableCard>();

        if (draggedCard == null)
            return;

        bool accepted = verdictController.TrySubmitVerdict(draggedCard.ReportVerdict);
        draggedCard.SetDropAccepted(accepted);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            if (dropZoneHighlight != null)
                dropZoneHighlight.SetActive(true);

            if (daendelsMovement != null)
                daendelsMovement.SetApproachReaction(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (dropZoneHighlight != null)
            dropZoneHighlight.SetActive(false);

        if (daendelsMovement != null)
            daendelsMovement.SetApproachReaction(false);
    }
}
