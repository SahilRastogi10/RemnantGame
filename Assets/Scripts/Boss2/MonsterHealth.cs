using UnityEngine;

public class MonsterHealth : MonoBehaviour
{
    public int maxHP = 200;
    public int currentHP;
    public FlyingChaser ai;

    private void Awake()
    {
        currentHP = maxHP;
        if (ai == null) ai = GetComponent<FlyingChaser>();
    }

    public void TakeDamage(int amount, GameObject source)
    {

    }
}