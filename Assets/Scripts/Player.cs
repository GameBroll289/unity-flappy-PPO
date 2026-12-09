using UnityEngine;

public class Player : MonoBehaviour
{
    public Sprite[] sprites;
    public float strength = 6.2f;
    public float gravity = -22f;
    public float maxFallSpeed = -10f;
    public float tilt = 5f;

    
    public float VerticalVelocity => direction.y;

    private bool jumpRequested = false;

    private SpriteRenderer spriteRenderer;
    private BirdAgent agent;
    private Vector3 direction;
    private int spriteIndex;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        agent = GetComponent<BirdAgent>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }

    private void OnEnable()
    {
        ResetPlayer();
    }

    public void ResetPlayer()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;
        direction = Vector3.zero;
        transform.eulerAngles = Vector3.zero;
        jumpRequested = false;
    }

    public void TriggerJump() => jumpRequested = true;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.trainingMode) {
            return;
        }

        // 1. Capture the human input instantly 🎮
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) 
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        // 2. Apply the jump force 🚀
        if (jumpRequested) 
        {
            direction = Vector3.up * strength;
            jumpRequested = false; // Reset the flag so we don't jump forever!
        }

        // 3. Apply gravity and movement using the fixed physics timer ⏱️
        direction.y += gravity * Time.fixedDeltaTime;
        if (direction.y < maxFallSpeed) { direction.y = maxFallSpeed; }
        transform.position += direction * Time.fixedDeltaTime;

        // 4. Tilt the bird 📐
        Vector3 rotation = transform.eulerAngles;
        rotation.z = Mathf.Clamp(direction.y * 8f, -80f, 25f);
        transform.eulerAngles = rotation;
    }

    private void AnimateSprite()
    {
        spriteIndex++;

        if (spriteIndex >= sprites.Length) {
            spriteIndex = 0;
        }

        if (spriteIndex < sprites.Length && spriteIndex >= 0) {
            spriteRenderer.sprite = sprites[spriteIndex];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Obstacle")) {
            if (agent != null) {
                agent.AddReward(-1f);
            }

            if (GameManager.Instance != null && GameManager.Instance.trainingMode) {
                if (agent != null) {
                    agent.EndEpisode();
                }
            } else if (GameManager.Instance != null) {
                GameManager.Instance.GameOver();
            }
        } else if (other.gameObject.CompareTag("Scoring")) {
            GameManager.Instance.IncreaseScore();
            if (agent != null) {
                agent.AddReward(1f);
            }
        }
    }

}
