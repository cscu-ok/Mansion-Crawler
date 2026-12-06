using System;
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Transform castOrigin;
    [SerializeField] private float castRadius = 0.25f;
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private LayerMask interactionLayers = ~0;
    [SerializeField] private KeyCode interactionKey = KeyCode.E;
    [SerializeField] private InteractionPromptUI promptUI;

    private RaycastHit[] hitBuffer = new RaycastHit[16];
    private IInteractable currentTarget;

    private void Awake()
    {
        if (promptUI != null)
        {
            promptUI.Hide();
        }
    }

    private void Update()
    {
        RefreshTarget();

        if (!IsAvailable(currentTarget))
        {
            currentTarget = null;
            if (promptUI != null)
            {
                promptUI.Hide();
            }
            return;
        }

        if (promptUI != null)
        {
            promptUI.Show(interactionKey);
        }

        if (Input.GetKeyDown(interactionKey))
        {
            currentTarget.Interact();
            RefreshTarget();

            if (IsAvailable(currentTarget))
            {
                if (promptUI != null)
                {
                    promptUI.Show(interactionKey);
                }
            }
            else
            {
                currentTarget = null;
                if (promptUI != null)
                {
                    promptUI.Hide();
                }
            }
        }
    }

    private void RefreshTarget()
    {
        Vector3 origin = castOrigin != null
            ? castOrigin.position
            : transform.position;
        Vector3 direction = -transform.forward;

        int hitCount;
        while (true)
        {
            hitCount = Physics.SphereCastNonAlloc(
                origin,
                Mathf.Max(0f, castRadius),
                direction,
                hitBuffer,
                Mathf.Max(0f, interactionDistance),
                interactionLayers,
                QueryTriggerInteraction.Ignore);

            if (hitCount < hitBuffer.Length)
            {
                break;
            }

            Array.Resize(ref hitBuffer, hitBuffer.Length * 2);
        }

        int nearestHitIndex = -1;
        float nearestHitDistance = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hitCollider = hitBuffer[i].collider;
            if (hitCollider == null ||
                hitCollider.transform == transform ||
                hitCollider.transform.IsChildOf(transform))
            {
                continue;
            }

            if (hitBuffer[i].distance < nearestHitDistance)
            {
                nearestHitIndex = i;
                nearestHitDistance = hitBuffer[i].distance;
            }
        }

        Collider nearestCollider = nearestHitIndex < 0
            ? null
            : hitBuffer[nearestHitIndex].collider;

        currentTarget = nearestCollider == null
            ? null
            : nearestCollider.GetComponentInParent<IInteractable>();

        if (!IsAvailable(currentTarget))
        {
            currentTarget = null;
        }
    }

    private static bool IsAvailable(IInteractable target)
    {
        if (target == null)
        {
            return false;
        }

        UnityEngine.Object targetObject = target as UnityEngine.Object;
        return targetObject != null && target.CanInteract;
    }
}
