using System;
using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private AnimationCurve curve;
    public Transform ShootLocation;
    public Transform Destination;

    private Vector3 shootPos;
    private float currentTime = 0.0f;

    private void Start()
    {
        if (!Destination || !ShootLocation)
            Destroy(gameObject);
        
        shootPos = ShootLocation.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!Destination)
            Destroy(gameObject);
           
        currentTime += Time.deltaTime;
        
        // Calculate here new location of arrow
        float percent = currentTime / duration;
        float curveValue = curve.Evaluate(percent);
        
        float y = Mathf.Lerp(Destination.position.y, shootPos.y, 1 - curveValue);
        
        var xz = Vector2.Lerp(
            new Vector2(shootPos.x, shootPos.z),
            new Vector2(Destination.position.x, Destination.position.z),
            curveValue
            );

        transform.position = new Vector3(xz.x, y, xz.y);
        
        if (currentTime >= duration)
            Destroy(gameObject);
    }
}
