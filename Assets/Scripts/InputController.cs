using UnityEngine;
using UnityEngine.EventSystems;

public class InputController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameController gameController;
    [SerializeField] private Camera mainCamera;

    [Header("Layer Settings")]
    [SerializeField] private LayerMask crystalLayer = 1 << 6;

    [Header("Visual Feedback")]
    [SerializeField] private bool enableHoverHighlight = true;

    private ICrystal lastHoveredCrystal = null;

    private void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !IsPointerOverUI())
        {
            HandleMouseClick();
        }

        if (enableHoverHighlight)
        {
            HandleHover();
        }

        if (Input.GetMouseButtonDown(1))
        {
            CrystalSelectionManager.Instance.ResetAllVisuals();
        }
    }

    private void HandleMouseClick()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, crystalLayer);

        if (hit.collider != null)
        {
            var crystal = hit.collider.GetComponent<CrystalBase>();
            if (crystal != null)
            {
                gameController.OnCrystalSelected(crystal.GridPosition);
            }
        }
    }

    private void HandleHover()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, crystalLayer);

        ICrystal currentHovered = null;

        if (hit.collider != null)
        {
            currentHovered = hit.collider.GetComponent<CrystalBase>();
        }

        if (currentHovered != lastHoveredCrystal)
        {
            if (lastHoveredCrystal != null)
            {
                var selected = CrystalSelectionManager.Instance.GetSelectedCrystal();
                if (selected != lastHoveredCrystal)
                {
                    lastHoveredCrystal.SetHighlighted(false);
                }
            }

            if (currentHovered != null)
            {
                var selected = CrystalSelectionManager.Instance.GetSelectedCrystal();
                if (selected != currentHovered)
                {
                    currentHovered.SetHighlighted(true);
                }
            }

            lastHoveredCrystal = currentHovered;
        }
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}