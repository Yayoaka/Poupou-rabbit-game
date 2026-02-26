using NUnit.Framework.Constraints;
using UnityEngine;

public class Chest : MonoBehaviour
{
    private GameObject _player;
    private Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _player = null;
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (_player is not null && Input.GetKey(KeyCode.E))
        {
            _animator.SetBool("isOpen", true);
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
}
