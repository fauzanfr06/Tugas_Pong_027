using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float deadZone = 0.2f;

    [SerializeField] private float visionLimitX = 0f;

    private GameObject ball;

    void Start()
    {
        ball = GameObject.Find("bounchball");
    }

    void Update()
    {
        if (ball == null) return;

        if (ball.transform.position.x < visionLimitX) return;

        float targetY = ball.transform.position.y;

        if (Mathf.Abs(targetY - transform.position.y) < deadZone) return;

        float newY = Mathf.MoveTowards(transform.position.y, targetY, speed * Time.deltaTime);

        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}