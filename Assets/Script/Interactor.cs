using UnityEngine;

public interface IInteractable
{
    void Interact();
}

public class Interactor : MonoBehaviour
{
    [SerializeField, Header("상호작용 범위")]
    private float _interactRange = 3f;

    [SerializeField, Header("상호작용 안내 UI")]
    private GameObject _interactUI;

    private void Awake()
    {
        _interactUI.SetActive(false);
    }

    private void Update()
    {
        IInteractable target = Detect_Interactable();
        _interactUI.SetActive(target != null);

        if (target != null && Input.GetKeyDown(KeyCode.E))
            target.Interact();
    }

    private IInteractable Detect_Interactable()
    {
        Camera camera = Camera.main;
        if (camera == null)
            return null;

        Ray ray = new Ray(camera.transform.position, camera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, _interactRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
        {
            hit.collider.TryGetComponent<IInteractable>(out var target);
            return target;
        }

        return null;
    }
}