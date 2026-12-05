using System.Security.Claims;
using UnityEngine;

public class cameraFollow : MonoBehaviour
{
    public enum CameraState
    {
        None,
        Follow,
        Bound,
        Transition
    }

    public CameraState currentState;
    public float minXPos;
    public float maxXPos;
    public Transform target;
    public float cameraSpeed = 5;

    void Awake()
    {
        GameManager.Instance.OnPlayerSpawned += SetTarget;
        GameManager.Instance.OnPlayerRespawned += MoveToPlayer;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerSpawned -= SetTarget;
            GameManager.Instance.OnPlayerRespawned -= MoveToPlayer;
        }
    }

    private void SetTarget(PlayerController pc)
    {
        target = pc.transform;
    }

    private void MoveToPlayer(PlayerController pc)
    {
        transform.position = new Vector3(
            pc.transform.position.x,
            pc.transform.position.y,
            transform.position.z
        );
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 currentPos = transform.position;
        currentPos.x = Mathf.Clamp(target.position.x, minXPos, maxXPos);

        transform.position = Vector3.MoveTowards(
            transform.position,
            currentPos,
            cameraSpeed * Time.deltaTime
        );
    }
}