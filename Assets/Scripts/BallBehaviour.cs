using System.IO;
using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField] float speed = 2.0f;
    [SerializeField] float incrementSpeed = 0.5f;
    [SerializeField] float maxBallSpeed = 60f;

    Vector3 direction = Vector3.right;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LanzarPelota();
    }

    void LanzarPelota()
    {
        direction = Vector3.zero;

        if (Random.Range(0.0f, 1.0f) > 0.5f)
        {
            direction = Vector3.left;
        }
        else
        {
            direction = Vector3.right;
        }

        if (Random.Range(0.0f, 1.0f) > 0.5f)
        {
            direction += Vector3.up;
        }
        else
        {
            direction += Vector3.down;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += direction * Time.deltaTime * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("PaloPlayer"))
        {
            direction.x = direction.x * -1f;

            if (speed < maxBallSpeed)
            {
                speed += incrementSpeed;
            }
        }

        if(collision.gameObject.CompareTag("Borde"))
        {
            direction.y = direction.y * -1f;
        }
    }
}
