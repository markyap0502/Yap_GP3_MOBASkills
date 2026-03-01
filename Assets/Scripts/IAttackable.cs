using UnityEngine;

public interface IAttackable
{
    void Attack(float damage);

    void CullingBlade(float threshold);
}
