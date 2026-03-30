using UnityEngine;

public class scr_Animation : MonoBehaviour
{
    Animator animComponent;
    void Start()
    {
        animComponent = GetComponent<Animator>();
    }

    void Update()
    {
        animComponent.GetFloat(0);
        
    }
}
