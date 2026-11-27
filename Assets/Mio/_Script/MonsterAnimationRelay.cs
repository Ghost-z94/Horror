using UnityEngine;

public class MonsterAnimationRelay : MonoBehaviour
{
    public Monster monster;

    void Awake()
    {
        if (monster == null)
        {
            monster = GetComponentInParent<Monster>();
        }
    }

    public void OnAttackHit()
    {
        if (monster != null)
        {
            monster.OnAttackHit();
        }
    }
}
