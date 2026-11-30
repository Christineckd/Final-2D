using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    // Add a member variable to represent the timer.
    private float _timeLeft;

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        // Setup timer
        _timeLeft = _lifetime;
        Debug.Log("攻击范围开启：" + gameObject.name);
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out
    private void Update()
    {
        _timeLeft -= Time.deltaTime;

        if (_timeLeft <= 0f)
        {
            gameObject.SetActive(false);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //     if so, Kick it!
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("攻击范围碰到：" + other.name);
        Kickable kickable = other.GetComponentInParent<Kickable>();

        if (kickable != null)
        {
            Debug.Log("kicked：" + kickable.gameObject.name);
            kickable.Kick(_kickAmount);
        }
    }
}