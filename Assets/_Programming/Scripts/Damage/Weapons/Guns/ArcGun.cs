using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcGun : BeamGun
{



    [SerializeField]
    private int arcs = 1;

    [SerializeField]
    private float arcDistance = 4;

    private List<Enemy> enemies= new();

    protected override void Start()
    {
        base.Start();
        lineRenderer.positionCount = 2+arcs;

    }

    private void Update()
    {
        base.Update(); // Calls the inherited Gun.Update() for timer and cooldown updates
    }
    
    public void FireBeam(Vector3 start, Vector3 end, Enemy enemy)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        if(enemy != null)
        {
            enemies.Add(enemy);
            HandleArcs();
        }
        else
        {
            for(int i = 1; i < lineRenderer.positionCount; i++)
            {
                lineRenderer.SetPosition(i,end);
            }
        }
    }

    public override void StopUse()
    {

    }

    protected override bool Fire()
    {

        if(fireRateTimer > 0)
        {
            return false;
        }



        Vector3 direction = GetFireDirection();

        Enemy enemyHit = null;

        Vector3 hit = direction*range;

        if(Physics.Raycast(fireLocationTransform.position, direction, out RaycastHit destHit))
        {
            enemyHit = destHit.transform.GetComponent<Enemy>();
            hit = destHit.point;
        }
        FireBeam(fireLocationTransform.position, hit, enemyHit);

        return true;
    }


    public void Arc(int arc)
    {
        
        Vector3 enemyPos = enemies[arc].gameObject.transform.position;
        Collider[] hitColliders = Physics.OverlapSphere(enemyPos, arcDistance);

        Enemy nearestEnemy = null;
        float nearestDistance = arcDistance + 1;
        foreach(Collider collider in hitColliders)
        {
            
            if(collider.TryGetComponent(out Enemy enemy))
            {
                float distance = Vector3.Distance(enemyPos, enemy.transform.position);
                if(distance < nearestDistance && !enemies.Contains(enemy))
                {
                    nearestDistance = distance;
                    nearestEnemy = enemy;
                }
            }

        }
        if(nearestEnemy != null)
        {
            AddEnemy(nearestEnemy);
        }
    }

    public void HandleArcs()
    {
        // Ensure that the number of arcs matches the number of enemies found, or fewer
        for (int i = 0; i < arcs && i < enemies.Count; i++)
        {
            Arc(i); // Find enemies to chain the arc to
        }

        // Now update the line renderer positions
        for (int i = 0; i < lineRenderer.positionCount; i++)
        {
            if (i < enemies.Count)
            {
                // Set the line renderer position to each enemy in order
                lineRenderer.SetPosition(i + 1, enemies[i].transform.position);
                DealDamage(enemies[i]); // Apply damage to each enemy
            }
            else if(i + 1 < lineRenderer.positionCount)
            {
                
                lineRenderer.SetPosition(i + 1, lineRenderer.GetPosition(i));
            }
        }

        // Clear the list after handling all arcs
        enemies.Clear();
    }

    private void DealDamage(Enemy enemy)
    {
        enemy.health.TakeDamage(damage);
    }

    public void AddEnemy(Enemy enemy)
    {
        enemies.Add(enemy);    
    }

    public void RemoveEnemy(Enemy enemy)
    {
        enemies.Remove(enemy);
    }


}
