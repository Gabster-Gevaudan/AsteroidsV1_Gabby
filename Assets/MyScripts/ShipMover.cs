using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ShipMover : MonoBehaviour
{
    [SerializeField] private Transform _bullet;
    [SerializeField] private Transform _tracker;
    [SerializeField] private int _healthMax = 5;
    [SerializeField] private int _healthCurrent;
    [SerializeField] private float _moveForce;
    [SerializeField] private float _rotateSpeed;
    [SerializeField] private float _trackerAmmo;
    //don't forget to make ammo add section
    public int _score = 0;
    public ScreenFlash Flash;
    private Rigidbody2D _rb;
    public GameObject ExplosionRef;
    public ScreenShake Shake;
    public GameOverUI GameOverUI;
    public PauseMenuUI PauseMenuUI;
    public int GetHighScore()
    {
        return PlayerPrefs.GetInt("Hiscore", 0);
    }

    public void SetHighScore(int score)
    {
        PlayerPrefs.SetInt("Hiscore", score);
    }

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _healthCurrent = _healthMax;
    }

    public void GameOver()
    {
        if (_healthCurrent <= 0)
        {
            GameOverUI.Reveal();
        }
    }

    void Update()
    {
        float horis = Input.GetAxis("Horizontal");
        float vert = Input.GetAxis("Vertical");
        
        ApplyThrust(vert);
        ApplyTurn(horis);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(SlowTime());
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Target();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseMenuUI.Reveal();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Ouch");
    }

    private void ApplyThrust(float amount)
    {
        Vector2 thrust = transform.up * _moveForce * Time.unscaledDeltaTime * amount;
        _rb.AddForce(thrust);
    }

    private void ApplyTurn(float amount)
    {
        transform.Rotate(transform.forward, -_rotateSpeed * amount * Time.unscaledDeltaTime);
        Debug.Log("Hello!");
    }

    private void Shoot ()
    {
        Instantiate(_bullet, transform.position + transform.up * 0.35f, transform.rotation);
    }
    private void Target()
    {
        Instantiate(_tracker, transform.position + transform.up * 0.35f, transform.rotation);
    }

    public void TakeDamage(int damage)
    {
        _healthCurrent = _healthCurrent - damage;
        if (_healthCurrent <= 0)
        {
            Explode();
        }
        StartCoroutine(Flash.FlashRoutine());
        StartCoroutine(Shake.ShakeRoutine());
    }

    public void Heal(int heal)
    {
        _healthCurrent = _healthCurrent + heal;
    }

    public IEnumerator SlowTime()
    {
        TimeController.mainTimeScale = 0.4f;
        yield return new WaitForSeconds(5f);
        TimeController.mainTimeScale = 1f;
    }

    public void Explode()
    {
        Instantiate(ExplosionRef, transform.position, Quaternion.identity);
        Destroy(gameObject);
        GameOver();
    }
}
