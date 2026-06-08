using UnityEngine;

public class EnemyHealth : SimpleHealth
{
    protected override void OnHealthEmpty()
    {
        Destroy(gameObject);
    }
}
