using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Test : MonoBehaviour
{
    float _moveSpeed = 10f;
    [SerializeField] Rigidbody2D _rb_pacman;
    [SerializeField] private TMP_Text _score;
    int _score_count;

    //moving
    float _moveHorizontal;
    float _moveVertical;
    Vector2 _moveVelocity;
    Vector2 _direction;

    private void Awake()
    {
        _rb_pacman = gameObject.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _moveHorizontal = Input.GetAxisRaw("Horizontal");
        _moveVertical = Input.GetAxisRaw("Vertical");

        _moveVelocity = new Vector2(_moveHorizontal, _moveVertical) * _moveSpeed;
        _direction = new Vector2(_moveHorizontal, _moveVertical);
    }

    private void FixedUpdate()
    {
        MovePlayer();
        RotatePlayer();
    }

    void MovePlayer()
    {
        if (_moveHorizontal !=0 || _moveVertical != 0)
        {
            _rb_pacman.linearVelocity = _moveVelocity;
        }
        else
        {
            _moveVelocity = new Vector2(0f, 0f);
            _rb_pacman.linearVelocity = _moveVelocity;
        }
    }

    void RotatePlayer()
    {
        if (_direction != Vector2.zero)
        {
            if (_direction == Vector2.right)
                transform.rotation = Quaternion.Euler(0, 0, 0);
            else if (_direction == Vector2.left)
                transform.rotation = Quaternion.Euler(0, 0, 180);
            else if (_direction == Vector2.up)
                transform.rotation = Quaternion.Euler(0, 0, 90);
            else if (_direction == Vector2.down)
                transform.rotation = Quaternion.Euler(0, 0, -90);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Pill_script>() != null)
        {
            _score_count++;
            Destroy(collision.gameObject);
            _score.text = "Score: " + _score_count;
        }
        if (collision.tag == "Enemy")
        {
            SceneManager.LoadScene(1);
            Debug.Log("Мы перешли в другую руму");
        }
    }
}
