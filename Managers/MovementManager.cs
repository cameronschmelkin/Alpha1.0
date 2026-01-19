using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MovementManager : MonoBehaviour
{

    public bool lockYToGroundPlane = true;

    [Min(0.01f)] public float moveSpeed = 2.5f;
    [Min(0.001f)] public float arriveDistance = 0.12f;
    private Vector3 nextTarget;
    public Vector3 NextTarget => nextTarget;
    public bool IsMoving => moveRoutine != null;
    private Coroutine moveRoutine;

    public void travelAlongPath(List<ClaimManager> path, CharacterAgent agent)
    {
        Debug.Log($"{agent.characterName} is traveling along a path with {path.Count} nodes.");
        if (moveRoutine != null)
            StopCoroutine(moveRoutine);
        moveRoutine = StartCoroutine(TravelPathRoutine(path, agent));
    }
    private IEnumerator TravelPathRoutine(List<ClaimManager> path, CharacterAgent agent)
    {
        if (path == null || path.Count == 0 || agent == null)
            yield break;

        foreach (ClaimManager node in path)
        {
            agent.targetPosition = node.transform.position;
            yield return StartCoroutine(MoveTo(agent.targetPosition, agent));
        }
        moveRoutine = null;
    }

    public void MoveToNode(NodeManager node, CharacterAgent agent)
    {

        if (node == null || agent == null)
            return;
        agent.ClearActions();
        Debug.Log($"{agent.characterName} is moving to node {node.name}");
        agent.lastClaim = agent.activeClaim;
        Vector3 targetPos = node.TryClaimNode(agent);
        if (float.IsNaN(targetPos.x) || float.IsNaN(targetPos.y) || float.IsNaN(targetPos.z))
            return;
        else
        {
            if (agent.lastClaim != null) { agent.lastClaim.Release(agent); }

            agent.currentNode = node;
        }
        agent.targetPosition = targetPos;
    }
    public IEnumerator MoveTo(Vector3 targetPos, CharacterAgent agent)
    {
        if (agent == null)
            yield break;


        agent.ClearActions();
        Vector3 direction = targetPos - transform.position;
        direction.y = 0f; // critical: prevents tilting up/down

        if (direction.sqrMagnitude > 0.001f)
        {
            agent.transform.rotation = Quaternion.LookRotation(direction);
        }
        if (lockYToGroundPlane)
            targetPos.y = transform.position.y;

        while (true)
        {
            Vector3 pos = transform.position;
            float sqrDist = (pos - targetPos).sqrMagnitude;

            if (sqrDist <= arriveDistance * arriveDistance)
                break;

            transform.position = Vector3.MoveTowards(pos, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPos;
        agent.OnArrived();
    }
}
