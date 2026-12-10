using UnityEngine;
using System.Collections.Generic;
using System.Collections;


public class Animation_manager : MonoBehaviour
{
    void Awake()
    {
        Debug.Log(gameObject.name);
        Debug.Log(gameObject.tag);
    }
    private Animator _animator;
    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    void Update()
    {
        if(Input.GetKeyDown("1"))
        {
            Debug.Log("pressed");
            _animator.ResetTrigger("Attack1");
            _animator.SetTrigger("Attack1");
        }
        if(Input.GetKeyDown("2"))
        {
            _animator.SetTrigger("Attack2");
        }
        if(Input.GetKeyDown("3"))
        {
            _animator.SetTrigger("Run");
        }
        if(Input.GetKeyDown("5"))
        {
            _animator.SetTrigger("Jump");
        }
        if(Input.GetKeyDown("4"))
        {
            _animator.SetTrigger("Walk");
        }

        if(Input.GetKeyDown("6"))
        {
            _animator.SetTrigger("Idle");
        }

        
    }

}