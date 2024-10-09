using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMelee : EnemyAttack
{

    [SerializeField]
    private float bodyLength = 1;

    [SerializeField]
    private float width = 1;

    [SerializeField]
    private float height = 1;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Attack();
        DrawAttackRange();
    }

    public override void Attack()
    {
        if (true) // Make sure to call attack on a key press
        {
            // Calculate the center and dimensions of the box cast
            Vector3 center = transform.position + transform.forward * (range / 2 + bodyLength);
            Vector3 halfExtents = new Vector3(width / 2, height / 2, range / 2);
            Quaternion orientation = transform.rotation; // Use the object's rotation
            Vector3 direction = transform.forward;
            float distance = 10f; // Adjust as necessary

            // Perform the BoxCastAll and get all hits
            RaycastHit[] hits = Physics.BoxCastAll(center, halfExtents, direction, orientation, 0);

            // Damage entities hit by the box cast
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider != null)
                {
                    Entity entity = hit.collider.GetComponent<Entity>();
                    if (entity != null)
                    {
                        entity.health.TakeDamage(damage);
                        Debug.Log(entity.name);
                    }
                }
            }
        }
    }

    private void DrawAttackRange()
    {
        Vector3 center = transform.position + transform.forward * (range / 2 + bodyLength);
        Vector3 halfExtents = new Vector3(width / 2, height / 2, range / 2);
        Quaternion orientation = transform.rotation; // Use the object's rotation
        Vector3 direction = transform.forward;
        ExtDebug.DrawBoxCastBox(center, halfExtents, orientation, direction, 0, Color.red);

    }
}
