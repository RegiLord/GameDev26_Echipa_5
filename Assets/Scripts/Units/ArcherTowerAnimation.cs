using UnityEngine;

public class ArcherTowerAnimation : MonoBehaviour
{
    [SerializeField] private Transform shootLocation;
    [SerializeField] private GameObject archer;
    [SerializeField] private GameObject arrowProjectile;
    private AttackModule attackModule;

    void Awake()
    {
        attackModule = GetComponent<AttackModule>();
    }

    void OnEnable()
    {
        attackModule.OnAttackTarget += shootProjectile;
    }

    void OnDisable()
    {
        attackModule.OnAttackTarget -= shootProjectile;
    }

    private void shootProjectile(GameObject target)
    {
        // Should rotate the archer to shoot
        
        
        var arrow =  Instantiate(arrowProjectile, shootLocation.position, Quaternion.identity);
        var arrowScript = arrow.GetComponent<ArrowProjectile>();
        arrowScript.Destination = target.transform;
        arrowScript.ShootLocation = shootLocation;
    }
}
