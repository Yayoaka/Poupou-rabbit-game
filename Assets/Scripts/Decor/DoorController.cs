using Unity.VisualScripting;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private DoorController otherDoor;

    private GameObject _player;
    
    private float _openCooldown;
    private float _teleportCooldown;
    private static float OPENCOOLDOWNSTATIC = 0.8f;
    
    private Animator _animator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _player = null;
        _openCooldown = 0f;
        _animator = GetComponent<Animator>();
    }
    

    // Update is called once per frame
    void FixedUpdate()
    {
        
        if (_player is not null && Input.GetKey(KeyCode.E) && _openCooldown <= 0f)
        {
            _animator.SetBool("isOpen", true);
            _openCooldown = OPENCOOLDOWNSTATIC;
            _teleportCooldown = 0.4f;
        }

        if (_openCooldown > 0f)
            _openCooldown -= Time.fixedDeltaTime;
        else
            _animator.SetBool("isOpen", false);

        if (_teleportCooldown > 0f)
        {
            _teleportCooldown -= Time.fixedDeltaTime;
            if (_teleportCooldown <= 0f && _player is not null)
            {
                otherDoor.OpenDoor();
                _player.transform.position = otherDoor.transform.position;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        _player = other.gameObject;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        _player = null;
    }

    private void OpenDoor()
    {
        _openCooldown = OPENCOOLDOWNSTATIC;
        _animator.SetBool("isOpen", true);
    }
}
