using System;
using UnityEngine;

public class AxeBlade : MonoBehaviour
{
    [SerializeField] private float damage;
    private void OnTriggerEnter(Collider other)
    {
        var attackable = other.gameObject.GetComponent<IAttackable>();
        attackable?.Attack(damage);
    }
}
