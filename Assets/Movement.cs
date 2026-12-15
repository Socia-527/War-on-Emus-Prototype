using UnityEngine;

public class Movement : MonoBehaviour
{
    // List of waypoints
    [SerializeField]
    private Transform[] waypoints;
    // Wait time
    [SerializeField]
    private float waitTime = 1f;
    // How fast the emu runs
    [SerializeField]
    private float speed = 1f;
    // Distance to the waypoint before stopping
    [SerializeField]
    private float waypointDistance = 0.1f;
    private float waitTimer = 0f;
    private bool waiting = false;
    // Current waypoint
    private int currentWaypoint = 0;

    // Crops stuff copied from the player controller
    public float collisionOffset = 0.05f;
    private int score = 0;
    private int collectedCrops = 0;
    private GameObject[] crops;
    public TMPro.TextMeshProUGUI scoreText;

    Vector2 movementInput;
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    Animator animator;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        crops = GameObject.FindGameObjectsWithTag("Crop");
    }

    private void Update()
    {
        // Check if there are still waypoints
        if (waypoints == null || waypoints.Length == 0)
        {
            return;
        }
        // Sets up the emu to wait behind cover
        if (waiting)
        {
            waitTimer -= Time.deltaTime;
            animator.SetBool("isRunning", false);

            if (waitTimer > 0f)
            {
                return;
            }
            waiting = false;
        }

        // Seys up the target
        Transform targetWaypoint = waypoints[currentWaypoint];
        Vector2 movementDirection = targetWaypoint.position - transform.position;
        // I LOOK LEFT I LOOK RIGHT WEAPON ON SAFE MOOOOOOVING
        // Sorry just reminds me of the buddy team live fire
        // This is where the emu gathers all the strength and courage
        // it has to run to the next crop or pile of rocks
        transform.position = Vector2.MoveTowards(
            transform.position,
            targetWaypoint.position,
            speed * Time.deltaTime);
            animator.SetBool("isRunning", true);
        // Checks if the waypoint has been reached and stay behind cover
        if (Vector2.Distance(transform.position, targetWaypoint.position) <= waypointDistance)
        {
            currentWaypoint++;

            if (currentWaypoint >= waypoints.Length)
            {
                currentWaypoint = 0;
            }

            waitTimer = waitTime;
            waiting = true;
            animator.SetBool("isRunning", false);
        }
        // Switches animation direction
        if (movementDirection.x > 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (movementDirection.x < 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    // Collect crops
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Crop" && collision.gameObject.activeSelf == true)
        {
            collision.gameObject.SetActive(false);
            score += 1;
            collectedCrops += 1;
            scoreText.text = "Score: " + score;

            if (collectedCrops >= crops.Length)
            {
                ResetCrops();
            }
        }

    }

    // Reset crops
    private void ResetCrops()
    {
        foreach (GameObject crop in crops)
        {
            crop.SetActive(true);
        }

        collectedCrops = 0;
    }
}
