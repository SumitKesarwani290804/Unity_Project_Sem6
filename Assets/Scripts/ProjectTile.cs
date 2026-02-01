using UnityEngine;

public class ProjectTile : MonoBehaviour
{
    [SerializeField] private float speed;

    private bool hit;
    private float direction;
    private float lifetime;

    private BoxCollider2D boxCollider;
    private Animator animator;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (hit) return;

        float movementSpeed = speed * Time.deltaTime * direction;
        transform.Translate(movementSpeed, 0, 0);

        lifetime += Time.deltaTime;
        if(lifetime > 5f)
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hit) return;

        hit = true;
        boxCollider.enabled = false;
        animator.SetTrigger("Explode");
    }

    public void SetDirection(float Direction)
    {
        lifetime = 0f;
        direction = Direction;
        hit = false;

        gameObject.SetActive(true);
        boxCollider.enabled = true;

        float localScaleX = transform.localScale.x;
        if (Mathf.Sign(localScaleX) != Direction)
            localScaleX = -localScaleX;

        transform.localScale = new Vector3(
            localScaleX,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    // 🔥 Animation Event
    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
