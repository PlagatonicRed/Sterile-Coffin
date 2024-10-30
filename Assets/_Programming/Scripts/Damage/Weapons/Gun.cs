
using UnityEngine;
/*
* This class the base behavior for gun weapons
*
*/
public abstract class Gun : Weapon
{

    [SerializeField]
    protected Transform fireLocationTransform;

    [SerializeField]
    protected float range;

    [SerializeField]
    protected float fireRate;

    [SerializeField, Tooltip("Time in seconds it takes for this gun to cool down from max")]
    protected float cooldownRate;

    [SerializeField, Tooltip("How long before gun starts cooling down")]
    protected float cooldownCooldownRate;

    [SerializeField]
    private float heatMult = 1;

    [SerializeField, Range(0f, 1f), Tooltip("The percentage of heat buildup per shot represented as a normalized value from 0 to 1 (example: 0.5 would mean that 2 shots will fully oveerheat the gun)")]
    protected float heatupRate;

    protected float currentHeat = 0;

    protected float fireRateTimer = 1;

    protected float cooldownTimer = 1;

    public float getHeat()
    {
        return currentHeat;
    }

    protected void Update()
    {
        Debug.Log("Fired");
        if(cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
        if(fireRateTimer > 0)
        {
            fireRateTimer -= Time.deltaTime;
        }
        HandleHeatBuildup();

    }

    protected abstract bool Fire();
    
    protected Vector3 GetFireDirection()
    {
        // Fire A raycast from towards the camera forward vector
        if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit destHit, Mathf.Infinity, ~(1 <<LayerMask.NameToLayer("Player"))))
        {
            Vector3 direction = (destHit.point - fireLocationTransform.position).normalized;
            
            Debug.DrawRay(fireLocationTransform.position, destHit.point - fireLocationTransform.position, Color.red, 0.1f);
            return direction;
        }
        //if nothing is hit return a zero vector
        return Camera.main.transform.forward;
    }

    public override void Use()
    {
        Debug.Log(currentHeat);
        if(Fire())
        {
            cooldownTimer = cooldownCooldownRate;
            IncreaseHeat();
            fireRateTimer = currentHeat*heatMult/fireRate;
            if(AudioManager.instance)
            {
                AudioManager.instance.PlaySound(audioSource, "Gunshot_1");
            }
        }
    }

    public override void StopUse()
    {

    }

    private void HandleHeatBuildup()
    {
        if(currentHeat > 0 && cooldownTimer <= 0)
        {
            currentHeat -= Time.deltaTime*cooldownRate;
        }
        else if (currentHeat < 0)
        {
            currentHeat = 0;
        }

        currentHeat = Mathf.Clamp(currentHeat, 0, 1);
    }

    protected void IncreaseHeat()
    {
        currentHeat += heatupRate;
    }

}
