using UnityEngine;

public class PipeMover : MonoBehaviour
{
    public float speed = 3f;
    public float destroyX = -12f;

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}