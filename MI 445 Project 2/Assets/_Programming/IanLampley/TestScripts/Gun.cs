using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
/// <summary>
/// This class handles the setup of a gun
/// </summary>
/*
public class Gun : MonoBehaviour
{

    public static event Action<float> OnPlayerFire;

    [Header("Prefab Settings")]

        [Tooltip("The projectile game object to instantiate when firing this gun")]
        public GameObject projectileGameObject;

        [Tooltip("Whether or not the fired projectile should be a child of the fire location")]
        public bool childProjectileToFireLocation = false;

        [Tooltip("The effect prefab to instantiate when firing this gun")]
        public GameObject fireEffect;

        [SerializeField]
        private Transform projectileParent;

    [Header("Fire settings")]

        [SerializeField]
        private Transform fireLocationTransform;

        [SerializeField, Tooltip("How much damage the weapon does per shot")]
        private float damage = 1;

        [SerializeField]
        private float fireDelay = 0.02f;

        [SerializeField]
        private float projectileSpeed;

        [SerializeField]
        private float bulletWeight;

        [SerializeField]
        private float burstFireDelay = 0.01f;
        public FireType fireType = FireType.semiAutomatic;
    
        // enum for setting the fire type
        public enum FireType { semiAutomatic, automatic, burst };
        

        // The time when this gun will be able to fire again
        private float fireTimer = 0;


        [Tooltip("The number of projectiles to fire when firing")]
        public int projectileCount = 1;

        [SerializeField, Tooltip("The number of shots fired in burst mode")]
        private int burstShotCount = 2;

        [Tooltip("The maximum degree (eular angle) of spread shots can be fired in"), Range(0, 45)]
        public float maximumSpreadDegree = 0;

    [Header("Equipping settings")]
        
        [Tooltip("Whether or not this gun is available for use")]
        public bool available = false;

        [SerializeField]
        private bool playerControlled = true;

    [Header("Animation Settings")]

        [Tooltip("The animator that animates this gun.")]
        public Animator gunAnimator = null;

        [Tooltip("Shoot animator trigger name")]
        public string shootTriggerName = "Shoot";

        [Tooltip("The animation state anme when the gun is idle (used to handle when we are able to fire again)")]
        public string idleAnimationName = "Idle";

    [Header("Ammo Settings")]

        [Tooltip("Whether this gun requires ammunition.")]
        public bool useAmmo = false;
        
        [Tooltip("The ID of ammo that can be used with this gun.")]
        public int ammunitionID = 0;

        [Tooltip("Whether this gun must be reloaded.")]
        public bool mustReload = false;

        [Tooltip("The number of shots that can be fired without reloading. \n" +
            "A magazine size of 1 means the player must reload after every shot.")]
        public int magazineSize = 1;

        [Tooltip("The number of shots currently loaded into this gun")]
        public int roundsLoaded = 0;

        [Tooltip("The time it takes to reload")]
        public float reloadTime = 1.0f;

    [Header("UI Display Settings")]

        [Tooltip("The weapon Image to display on the UI")]
        public Sprite weaponImage;
        
        [Tooltip("The ammo image to display on the UI")]
        public Sprite ammoImage;


    private void Start()
    {

    }

    private void Update()
    {
        if(!playerControlled || CursorManager.currentCursorState == CursorManager.CursorState.Menu)
        {
            return;
        }
        if(Input.GetKeyDown(KeyCode.V))
        {
            switch(fireType)
            {
                case FireType.automatic:
                    fireType = FireType.burst;
                    break;
                case FireType.burst:
                    fireType = FireType.semiAutomatic;
                    break;
                case FireType.semiAutomatic:
                    fireType = FireType.automatic;
                    break;
            }
        }
        //fire weapon based on firerate
        if(fireTimer <= 0)
        {
            if(Input.GetMouseButtonDown(0))
            {
                if (fireType == FireType.semiAutomatic)
                {
                    fireTimer = fireDelay;
                    Fire();
                }
                if (fireType == FireType.burst)
                {
                    fireTimer = fireDelay + burstFireDelay * burstShotCount;
                    StartCoroutine(BurstShot(burstShotCount));
                }
            }
            
            if (fireType == FireType.automatic)
            {
                fireTimer = fireDelay;
                if (Input.GetMouseButton(0))
                {
                    Fire();
                }            
            }
        }
        else
        {
            fireTimer -= Time.deltaTime;
        }
    }

    public void Fire()
    {
        if(playerControlled)
        {
            OnPlayerFire?.Invoke(bulletWeight*projectileSpeed*projectileSpeed);
        }
        if (HasAmmo())
        {
            
            if (projectileGameObject != null)
            {
                for (int i = 0; i < projectileCount; i++)
                {
                    SpawnProjectile();
                }
            }
            // if no projectile prefab or gun is hitscan
            else
            {
                for (int i = 0; i < projectileCount; i++)
                {
                    FireRay();
                }
            }

            if (fireEffect != null)
            {
                Instantiate(fireEffect, fireLocationTransform.position, fireLocationTransform.rotation, fireLocationTransform);
            }

            PlayShootAnimation();

            GunSmokeHandler.OnGunFire(this);

            if (useAmmo)
            {
                AmmoTracker.OnFire(this);
                roundsLoaded = Mathf.Clamp(roundsLoaded - 1, 0, magazineSize);
            }
        }
        else if (useAmmo && mustReload && roundsLoaded == 0)
        {
            StartCoroutine(Reload());
        }
        GameManager.UpdateUIElements();
    }

    private void HandleNormalRecoil()
    {

    }

    private void SpawnProjectile()
    {
        float fireDegreeX = UnityEngine.Random.Range(-maximumSpreadDegree, maximumSpreadDegree);
        float fireDegreeY = UnityEngine.Random.Range(-maximumSpreadDegree, maximumSpreadDegree);
        Vector3 fireRotationInEular = fireLocationTransform.rotation.eulerAngles + new Vector3(fireDegreeX, fireDegreeY, 0);
        GameObject projectile;
        if(playerControlled)
        {            
            if(Physics.Raycast(GetComponentInParent<Camera>().transform.position, GetComponentInParent<Camera>().transform.forward, out RaycastHit destHit))
            {
                Quaternion rotation = Quaternion.LookRotation(destHit.point - fireLocationTransform.position);
                // Calculate the rotation to face the hit normal

                projectile = Instantiate(projectileGameObject, fireLocationTransform.position, Quaternion.identity, null);
                projectile.transform.rotation = rotation;
            }
            else
            {
                projectile = Instantiate(projectileGameObject, fireLocationTransform.position, fireLocationTransform.rotation, null);

            }

        }
        else
        {
            projectile = Instantiate(projectileGameObject, fireLocationTransform.position, fireLocationTransform.rotation, null);
        }

        projectile.GetComponent<Damage>().damageAmount = (int)damage;
        projectile.GetComponent<Projectile>().projectileSpeed = (int)projectileSpeed;
        if (childProjectileToFireLocation)
        {
            projectile.transform.SetParent(fireLocationTransform);
        }
        else
        {
            projectile.transform.SetParent(projectileParent);
        }
    }

    private void FireRay()
    {
        float fireDegreeX = UnityEngine.Random.Range(-maximumSpreadDegree, maximumSpreadDegree);
        float fireDegreeY = UnityEngine.Random.Range(-maximumSpreadDegree, maximumSpreadDegree);
        Vector3 fireRotationInEular = new Vector3(fireDegreeX, fireDegreeY, 0);
        Vector3 fireDirection = Quaternion.Euler(fireRotationInEular) * fireLocationTransform.forward;
        


        RaycastHit hit;
        Physics.Raycast(GetComponentInParent<Camera>().transform.position, GetComponentInParent<Camera>().transform.forward, out RaycastHit destHit);
        if(Physics.Raycast(fireLocationTransform.position, destHit.point - fireLocationTransform.position, out hit, 1000f, ~LayerMask.NameToLayer("Player")))
        {
            Debug.DrawRay(fireLocationTransform.position, destHit.point - fireLocationTransform.position, Color.red, 0.1f);

            Debug.Log(hit.transform.gameObject.name);
            HitScanDamage(hit);
        }
    }

    private void HitScanDamage(RaycastHit hit)
    {
        if(hit.transform.gameObject.TryGetComponent<BetterHealth>(out BetterHealth health))
        {
            
            health.TakeDamage(damage);
            Debug.Log(health.currentHealth, health.gameObject);
        }
    }


    private IEnumerator BurstShot(int shotsPerBurst)
    {
        for (int i = 0; i < shotsPerBurst; i++)
        {
            Fire();
            yield return new WaitForSeconds(burstFireDelay);
        }
    }

    public bool HasAmmo()
    {
        if (useAmmo)
        {
            if (mustReload)
            {
                return roundsLoaded > 0;
            }
            else
            {
                return AmmoTracker.HasAmmo(this);
            }
        }
        else
        {
            return true;
        }
    }

    private IEnumerator Reload()
    {
        fireTimer = reloadTime;
        if (AmmoTracker.HasAmmo(this))
        {
            float t = 0;
            while (t < reloadTime)
            {
                t += Time.deltaTime;
                yield return null;
            }
            AmmoTracker.Reload(this);
        }
    }



    public void PlayShootAnimation()
    {
        if (gunAnimator != null)
        {
            gunAnimator.SetTrigger(shootTriggerName);
        }
    }
}

*/