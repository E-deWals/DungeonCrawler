using System;
using UnityEngine;

public enum EnemyMode
{
    NORMAL = 0,
    ALERT
}
public class EnemyModeController : MonoBehaviour
{
    
    public static float alertTime = 0f;
    [SerializeField] private float alertDuration = 60f;
    private static EnemyMode enemyMode;
    public static EnemyMode EnemyMode
    {
        set
        {
            if (value == EnemyMode.NORMAL)
            {
                alertTime = 0f;
            }
            if (value != enemyMode)
            {
                enemyMode = value;
                onEnemyModeChanged?.Invoke(value);
            }
        }
        get => enemyMode;
    }

    public static Action<EnemyMode> onEnemyModeChanged;

    private void Update()
    {
        if (EnemyMode == EnemyMode.ALERT)
        {
            if (alertTime < alertDuration)
            {
                alertTime += Time.deltaTime;
                Debug.Log("enemy mode alert");
                if (alertTime > alertDuration)
                {
                    EnemyMode = EnemyMode.NORMAL;
                    Debug.Log("enemy mode back to normal");
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EnemyMode = EnemyMode.ALERT;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EnemyMode = EnemyMode.ALERT;
        }
    }
}
