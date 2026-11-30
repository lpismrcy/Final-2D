using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;
    [SerializeField] private float _time;

    // Add a member variable to represent the timer.

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        _time = _lifetime;
    }

    private void Update()
    {
        _time -= Time.deltaTime;
        if (_time <= 0.0f)
        {
            gameObject.SetActive(false);
        }
        
    }
    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Kickable> (out Kickable _rigidBody))
            {
            _rigidBody.Kick(_kickAmount);
            Debug.Log("ahh");
            }
    }

 }