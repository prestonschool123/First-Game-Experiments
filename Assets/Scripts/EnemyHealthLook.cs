using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthLook : MonoBehaviour
{
    public float lookDistance = 100f;

    private EnemyHealth currentEnemy;

    private void Update()
    {
        EnemyHealth targetedEnemy = null;

        Ray ray = GetComponent<Camera>().ScreenPointToRay(
            new Vector3(
                Screen.width / 2f,
                Screen.height / 2f,
                0f
            )
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, lookDistance))
        {
            targetedEnemy =
                hit.collider.GetComponentInParent<EnemyHealth>();
        }

        if (currentEnemy != targetedEnemy)
        {
            if (currentEnemy != null)
                currentEnemy.SetBeingLookedAt(false);

            currentEnemy = targetedEnemy;

            if (currentEnemy != null)
                currentEnemy.SetBeingLookedAt(true);
        }
    }

    private void OnDisable()
    {
        if (currentEnemy != null)
        {
            currentEnemy.SetBeingLookedAt(false);
            currentEnemy = null;
        }
    }
}
