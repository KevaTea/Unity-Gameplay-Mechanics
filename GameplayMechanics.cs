using UnityEngine;
using UnityEngine.UI;

// 1. Управление игроком и частицы при движении
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private ParticleSystem moveParticles;

    private Rigidbody rb;
    private Vector3 moveDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        moveDirection = new Vector3(h, 0f, v).normalized;

        if (moveParticles != null)
        {
            bool isMoving = moveDirection.sqrMagnitude > 0.01f;
            if (isMoving && !moveParticles.isPlaying) moveParticles.Play();
            else if (!isMoving && moveParticles.isPlaying) moveParticles.Stop();
        }
    }

    private void FixedUpdate()
    {
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            rb.velocity = new Vector3(moveDirection.x * moveSpeed, rb.velocity.y, moveDirection.z * moveSpeed);
            Quaternion targetRot = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
        }
        else
        {
            rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
        }
    }
}

// 2. Кошелёк игрока и обновление UI
public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private int coins = 0;
    [SerializeField] private Text coinsText;

    public int Coins => coins;

    private void Start() => UpdateUI();

    public void AddCoins(int amount)
    {
        if (amount > 0)
        {
            coins += amount;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if (coinsText != null) coinsText.text = $"Монеты: {coins}";
    }
}

// 3. Монетка с подбором по триггеру
[RequireComponent(typeof(Collider))]
public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 1;
    [SerializeField] private float rotateSpeed = 90f;

    private void Awake() => GetComponent<Collider>().isTrigger = true;

    private void Update() => transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);

    private void OnTriggerEnter(Collider other)
    {
        PlayerWallet wallet = other.GetComponent<PlayerWallet>();
        if (wallet != null)
        {
            wallet.AddCoins(value);
            Destroy(gameObject);
        }
    }
}

// 4. Бонус с запуском анимации через триггер и Animator
[RequireComponent(typeof(Collider))]
public class BonusTrigger : MonoBehaviour
{
    [SerializeField] private Animator bonusAnimator;
    [SerializeField] private string triggerName = "Activate";
    [SerializeField] private int bonusCoins = 10;

    private bool isActivated = false;

    private void Awake() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (isActivated) return;

        PlayerWallet wallet = other.GetComponent<PlayerWallet>();
        if (wallet != null)
        {
            isActivated = true;
            if (bonusAnimator != null) bonusAnimator.SetTrigger(triggerName);
            wallet.AddCoins(bonusCoins);
        }
    }
}

// 5. Взрывающаяся бочка / подвижное препятствие с HP
public class DestructibleObstacle : MonoBehaviour
{
    [SerializeField] private int maxHp = 30;
    [SerializeField] private int collisionDamage = 10;
    [SerializeField] private bool isExplosiveBarrel = true;
    [SerializeField] private float explosionRadius = 4f;
    [SerializeField] private int explosionDamage = 50;
    [SerializeField] private ParticleSystem explosionEffect;

    [SerializeField] private bool isMoving = false;
    [SerializeField] private Vector3 moveOffset = new Vector3(3f, 0f, 0f);
    [SerializeField] private float moveSpeed = 2f;

    private int currentHp;
    private Vector3 startPosition;

    private void Awake()
    {
        currentHp = maxHp;
        startPosition = transform.position;
    }

    private void Update()
    {
        if (isMoving)
        {
            float t = Mathf.PingPong(Time.time * moveSpeed, 1f);
            transform.position = Vector3.Lerp(startPosition, startPosition + moveOffset, t);
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHp ();
                    if (other != null) other.TakeDamage(explosionDamage);
                }
            }
        }

        Destroy(gameObject);
    }
}
