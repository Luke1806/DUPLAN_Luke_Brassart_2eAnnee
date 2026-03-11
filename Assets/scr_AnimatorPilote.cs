using UnityEngine;


[RequireComponent(typeof(Animator))]

public class scr_AnimatorPilote : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private async void Start()
    {

      await Awaitable.WaitForSecondsAsync(5);

      
    }
}
