using UnityEngine;
using UnityEngine.SceneManagement;

    public class Player : MonoBehaviour
    {
        [SerializeField] private HealthSystem healthSystem; // 👈 This will now be visible
        public int contactDamage = 10;
        public float hitCooldown = 1f;
        public int startingHealth = 100;


        void Start()
        {
            // Create a new HealthSystem for the player
            healthSystem = new HealthSystem(startingHealth);
        }

        void Update()
        {


            if (healthSystem.IsDead())
            {
                Debug.Log("Player is dead!");
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        // Detect when Player hits another collider
        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Check if we hit an enemy
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null)
            {
                Debug.Log("Player hit Enemy!");
                enemy.TakeHit(contactDamage);
            }
        }

        public void TakeHit(int damage)
        {
            healthSystem.TakeDamage(damage);

            if (healthSystem.IsDead())
            {
                Debug.Log("Player died!");
            }
        }

        public void Heal(int amount)
        {
            healthSystem.Heal(amount);
            Debug.Log($"Player healed by {amount}. Current health: {healthSystem.GetHealth()}");
        }
    }
