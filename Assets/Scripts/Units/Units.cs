using UnityEngine;

public class Units : MonoBehaviour
{
    public static Units Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else 
            Destroy(this);
    }
}
