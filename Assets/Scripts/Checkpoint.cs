using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Перевіряємо наявність компонента, а не тег
        if (other.TryGetComponent<PlayerRespawn>(out var respawn))
            respawn.SetCheckpoint(transform.position);
            SaveSystem.Save(GameProgress.ToData());
    }
}
