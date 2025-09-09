using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 5f;   // how fast the pipes move left
    public float deadZone = -20f;  // when to destroy pipes off-screen

    void Update()
    {
        // Move the pipe left
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // Destroy pipe when it goes too far left (optimization)
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}
