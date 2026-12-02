using UnityEngine;

public class projectile : MonoBehaviour
{
    public float speed;
    public Rigidbody2D rb;
    private GameObject Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {

    }
}
