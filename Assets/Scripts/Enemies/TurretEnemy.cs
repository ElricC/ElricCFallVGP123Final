using System;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Shoot))]
public class TurretEnemy : BaseEnemy
{
    [SerializeField] private float fireRate = 1.0f; // Time in seconds between shots
    [SerializeField] private float detectionRange = 3f; // Range within which the turret detects the player
    private float timeSinceLastShot = 0.0f;

    private Shoot shoot;
    private PlayerController playerInstance;

    void Awake()
    {
        GameManager.Instance.OnPlayerSpawned += (player) => playerInstance = player; // Subscribe to the OnPlayerSpawned event
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();

        shoot = GetComponent<Shoot>();

        if (fireRate <= 0)
        {
            fireRate = 1.0f; // Default fire rate if not set
            Debug.LogWarning("TurretEnemy: Fire rate not defined - setting to a default of 1 second");
        }

        shoot.OnShotFired += (velocity) => timeSinceLastShot = 0.0f;// Subscribe to the OnShotFired event
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerInstance)
        {
            Debug.LogWarning("TurretEnemy: Player instance is null. Ensure the event is subscribed correctly.");
            return; // Exit if playerInstance is null
        }

        sr.flipX = (playerInstance.transform.position.x < transform.position.x);

        if (!CheckDistance())
        {
            sr.color = Color.white; // Reset color if the player is out of detection range
            return; // Exit if the player is out of detection range
        }

        //if we reach here - that means that we are in range of the player and we can fire at them
        sr.color = Color.red;

        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("Idle"))
        {
            timeSinceLastShot += Time.deltaTime;
            if (timeSinceLastShot >= fireRate)
            {
                anim.SetTrigger("Fire");
            }
        }
    }

    bool CheckDistance()
    {
        float distanceToPlayer = Mathf.Abs(playerInstance.transform.position.x - transform.position.x);
        return distanceToPlayer <= detectionRange;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawCube(transform.position, new Vector3(detectionRange * 2, 1, 1));
        //Gizmos.DrawLine(transform.position, transform.position + Vector3.left * detectionRange);
    }
}
