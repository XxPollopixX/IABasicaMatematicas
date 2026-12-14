using UnityEngine;
public class NPCPatrol : MonoBehaviour {

    public Transform[] waypoints;
    public Transform player;
    public float speed = 3f;
    public float rotSpeed = 5f;
    public float accuracy = 0.5f;
    public float chaseDistance = 6f;

    int current = 0;

    void Update() {
        if (waypoints.Length == 0) return;

        Vector3 target = waypoints[current].position;

        if (player != null && Vector3.Distance(transform.position, player.position) < chaseDistance) {
            target = player.position;
        }
        else if (Vector3.Distance(transform.position, target) < accuracy) {
            current = (current + 1) % waypoints.Length;
            target = waypoints[current].position;
        }

        Vector3 direction = target - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f) {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                Time.deltaTime * rotSpeed);
            transform.Translate(0, 0, speed * Time.deltaTime);
        }
    }
}