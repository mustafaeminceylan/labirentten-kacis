using UnityEngine;

public class MovingWall : MonoBehaviour
{
    [SerializeField] private float offset;
    void Start()
    {
        
    }

    void Update()
    {
        float y = Mathf.PingPong(Time.time * 1.5f + offset, 5f) - 4f;
        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }
}
