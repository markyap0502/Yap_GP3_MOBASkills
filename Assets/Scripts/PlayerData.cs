using UnityEngine;
using System.Collections;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.Serialization;

public class PlayerData : MonoBehaviour, IAttackable
{
    [Header("Required: Player Data")] 
    [SerializeField] private float health;
    [SerializeField] private float helixCooldown;
    [SerializeField] private int helixChance;
    [SerializeField] private float helixDuration;
    [SerializeField] private float cullingBladeDistance;
    [SerializeField] private float cullingBladeHealthThreshold;
    [SerializeField] private Collider axeCollider;
    [SerializeField] private float iFrames;
    [SerializeField] private TextMeshProUGUI messageText;
    
    private bool isAttacking;
    private bool cantBeHit;
    private bool CullingMode;
    private Rigidbody rb;
    private Transform cullingTarget;
    
    NavMeshAgent m_Agent;
    RaycastHit m_HitInfo = new RaycastHit();

    private void Start()
    {
        messageText.gameObject.SetActive(false);
        m_Agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        if (axeCollider.enabled)
        {
            axeCollider.enabled = false;
        }
    }
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !Input.GetKey(KeyCode.LeftShift) && !EventSystem.current.IsPointerOverGameObject())
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray.origin, ray.direction, out m_HitInfo) && !CullingMode)
                m_Agent.destination = m_HitInfo.point;
            else if (CullingMode && m_HitInfo.collider.CompareTag("Enemy"))
            {
                StartCoroutine(CullingBlade(m_HitInfo.collider.transform));
            }
            else
            {
                StartCoroutine(DisplayMessage("No Enemy Detected"));
                StopCullingBlade();
            }
        }
    }
    
    private IEnumerator StartCounterHelix()
    {
        float elapsed = 0f;
        Quaternion startRotation = rb.rotation;
        
        axeCollider.enabled = true;
        while (elapsed < helixDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / helixDuration;
            
            Quaternion rotationOffset = Quaternion.Euler(0, -360f * progress, 0);
            rb.MoveRotation(startRotation * rotationOffset);
            yield return new WaitForFixedUpdate();
        }
        axeCollider.enabled = false;
        rb.MoveRotation(startRotation);
            
        yield return new WaitForSeconds(helixCooldown);
        isAttacking = false;
    }

    private void RollCounterHelix()
    {
        int rollNum =  Random.Range(0, helixChance);
        Debug.Log(rollNum);
        if (rollNum == 1 && !isAttacking)
        {
            isAttacking = true;
            StartCoroutine(StartCounterHelix());
        }
    }
    
    public void Attack(float damage)
    {
        if (!cantBeHit)
        {
            RollCounterHelix();
            TriggerIFrames();
        }
    }
    
    private IEnumerator TriggerIFrames()
    {
        cantBeHit = true;
        yield return new WaitForSeconds(iFrames);
        cantBeHit = false;
    }

    public void StartCullingBlade()
    {
        CullingMode = true;
        StartCoroutine(DisplayMessage("Click on an Enemy to Activate Culling Blade"));
    }

    private IEnumerator CullingBlade(Transform target)
    {
        m_Agent.destination = target.position;
        while (CullingMode)
        {
            var distance = Vector3.Distance(target.position, transform.position);
            if (distance < cullingBladeDistance)
            {
                var attackable =  target.GetComponent<IAttackable>();
                if (attackable != null)
                {
                    attackable.CullingBlade(cullingBladeHealthThreshold);
                    StopCullingBlade();
                }
            }
            yield return null;
        }
        yield return null;
    }

    public void CullingBlade(float threshold)
    {
        health -= threshold;
    }

    public void StopCullingBlade()
    {
        CullingMode = false;
        m_Agent.destination = transform.position;
    }

    public IEnumerator DisplayMessage(string message)
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(1);
        messageText.gameObject.SetActive(false);
    }
}
