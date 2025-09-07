using _scripts.Systems;
using UnityEngine;

public class EnemyBomb : MonoBehaviour
{
    [SerializeField] private int damage;
    [SerializeField] private bool landMine;
    [SerializeField] private float lifeTime;

    private Rigidbody rb;
    float timer;
    bool onLand;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        onLand = false;
        timer = 0f;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer > lifeTime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            return;
        }

        if (!landMine)
        {
            Explosion(other);
        }

        if (onLand)
        {
            Explosion(other);
        }
        else
        {
            onLand = true;
        }
    }

    private void Explosion(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.TakeDamage(damage);
        }
        Destroy(gameObject);
    }

    public void SetLinearVelocity(Vector3 velocity)
    {
        rb.linearVelocity = velocity;
    }
}
