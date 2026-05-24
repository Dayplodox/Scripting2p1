using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private Animator animator;

    public AudioClip pickup;

    private Camera cam;
    private PlayerInput playerInput;

    private void Awake()
    {
        cam = Camera.main;
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        playerInput.actions["Interact"].started += Interaction;
    }

    private void OnDisable()
    {
        playerInput.actions["Interact"].started -= Interaction;
    }

    private void Interaction(InputAction.CallbackContext context)
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit; 

        if(Physics.Raycast(ray, out hit, interactionDistance))
        {
            if (hit.collider.CompareTag("Key"))
            {
                Debug.Log("You recieved a Key");
                if(pickup != null)
                {
                    AudioSource.PlayClipAtPoint(pickup, transform.position);
                }

                if(animator != null)
                {
                    animator.SetTrigger("Interact");
                }
                Destroy(hit.collider.gameObject);

                GameManager.Instance.AddKey();
            }
        }
    }

  
}
