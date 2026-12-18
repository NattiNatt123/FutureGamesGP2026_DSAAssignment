using UnityEngine;

interface IInteractable {
    public void OnInteract();
}

public class Interactor : MonoBehaviour
{
    public Transform InteractorSource;
    public float InteractRange;
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E)) {
            Ray r = new Ray(InteractorSource.position, InteractorSource.forward);
            if(Physics.Raycast(r, out RaycastHit hit, InteractRange)) {
              if (hit.collider.gameObject.TryGetComponent(out IInteractable interactable)) {
                    interactable.OnInteract();
                }
            }
        }
    }
}
