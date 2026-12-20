using UnityEngine;

public class Exit : MonoBehaviour
{
    [SerializeField] private Transform player;
    private bool isWon = false;

    private void Update()
    {
        if (isWon) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < 1.5f)
        {
            isWon = true;
            Debug.Log("Kazandın!");
            Time.timeScale = 0f;
        }
    }
}