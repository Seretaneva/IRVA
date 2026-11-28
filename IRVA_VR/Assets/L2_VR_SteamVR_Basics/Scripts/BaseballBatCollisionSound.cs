using UnityEngine;

public class BaseballBatCollisionSound : MonoBehaviour
{
    [SerializeField]
    private AudioClip collisionSound;

    private void OnCollisionEnter(Collision other)
    {
        if (collisionSound != null && other.contactCount > 0)
        {
            AudioSource.PlayClipAtPoint(
                collisionSound,
                other.GetContact(0).point
            );
        }
    }
}