using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFacing : MonoBehaviour
{
    [SerializeField] private bool spriteLooksRight = true;
    [SerializeField] private float threshold = 0.1f;

    private SpriteRenderer _sr;
    private Rigidbody2D _rb;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
    }

    void LateUpdate()
    {
        if (_rb == null) return;
        float vx = _rb.linearVelocity.x;
        if (Mathf.Abs(vx) < threshold) return;

        bool movingRight = vx > 0f;
        _sr.flipX = spriteLooksRight ? !movingRight : movingRight;
    }
}
