
using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour, IInteractable
{
    [Header("Door Settings")]
    public float openAngle = 90f;
    public float openSpeed = 7f;

    [Header("Door Direction")]
    public Vector3 doorForward = Vector3.forward;

    private bool isOpen;
    private bool isMoving;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private Transform player;

    void Start()
    {
        closedRotation = transform.localRotation;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    public void Interact()
    {
        if (isMoving || player == null)
            return;

        isOpen = !isOpen;

        if (isOpen)
        {
            Vector3 playerDirection = player.position - transform.position;
            playerDirection.y = 0;

            Vector3 doorRight = transform.right;

            float side = Vector3.Dot(playerDirection, doorRight);

            float direction = side > 0 ? 1f : -1f;

            openRotation = closedRotation * Quaternion.Euler(0, openAngle * direction, 0);
        }

        StartCoroutine(RotateDoor());
    }

    IEnumerator RotateDoor()
    {
        isMoving = true;

        Quaternion targetRotation = isOpen ? openRotation : closedRotation;

        while (Quaternion.Angle(transform.localRotation, targetRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                targetRotation,
                Time.deltaTime * openSpeed
            );

            yield return null;
        }

        transform.localRotation = targetRotation;

        isMoving = false;
    }
}
