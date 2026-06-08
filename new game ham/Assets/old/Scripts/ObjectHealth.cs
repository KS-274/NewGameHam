using UnityEngine;

public class ObjectHealth : SimpleHealth
{
    protected override void OnHealthEmpty()
    {
        Destroy(gameObject);
    }
}
