using UnityEngine;
using System.Collections;
using UnityEngine.AI;
using UnityEngine.Serialization;

public class EnemyBehavior : MonoBehaviour, IAttackable
{
    [Header("Enemy Data")]
    public float health;
    public float attackDistance;
    public float attackAngle;
    public float chopDuration;
    public float attackRate;
    public Transform player;
    public Collider axeCollider;
    public HealthBar healthBar;
    public GameObject explosionEffect;
    public bool isDummy;
    
    private float distance;
    private NavMeshAgent thisAgent;
    private bool attacking;
    private Rigidbody rb;
    
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        thisAgent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        if (axeCollider.enabled)
        {
            axeCollider.enabled = false;
        }
        healthBar.UpdateBar(health);
    }
    
    void Update()
    {
        if (!isDummy)
        {
            thisAgent.SetDestination(player.position);
        }
        distance =  Vector3.Distance(player.position, transform.position);
        if (distance <= attackDistance && !attacking && !isDummy)
        {
            StartCoroutine("AttackPlayer");
        }
    }

    private IEnumerator AttackPlayer()
    {
        attacking = true;
        
        var startRotation = transform.localRotation;
        var attackRotation = startRotation * Quaternion.Euler(0, attackAngle, 0);
        
        float chopTime = 0;
        while (chopTime < chopDuration)
        {
            float t = chopTime / chopDuration;
            rb.MoveRotation (Quaternion.Slerp(startRotation, attackRotation, t));
            chopTime += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        StartCoroutine(ActivateAxe());
        rb.MoveRotation (attackRotation);
        chopTime = 0;
        while (chopTime < chopDuration) 
        {
            float t = chopTime / chopDuration;
            rb.MoveRotation (Quaternion.Slerp(attackRotation, startRotation, t));
            chopTime += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        rb.MoveRotation(startRotation);
        yield return new WaitForSeconds(attackRate);
        attacking = false;
    }

    private IEnumerator ActivateAxe()
    {
        axeCollider.enabled = true;
        yield return new WaitForSeconds(0.3f);
        axeCollider.enabled = false;
    }

    public void Attack(float damage)
    {
        health -= damage;
        healthBar.UpdateBar(health);
        if (health <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    public void CullingBlade(float threshold)
    {
        if (health <= threshold)
        {
            Instantiate(explosionEffect,  transform.position, transform.rotation);
            Destroy(this.gameObject);
        }
        else
        {
            health -=  20;
            healthBar.UpdateBar(health);
        }
    }
}
