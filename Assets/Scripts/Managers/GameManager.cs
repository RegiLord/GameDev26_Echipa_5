using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static GameState CurrentState = GameState.Default;
        
    [SerializeField] private float gold = 0, goldGeneration = 1234567890.1f;
    private int _minesNumber = 0;
    
    [SerializeField] private float food = 0, foodGeneration = 1234567.8f;
    private int _farmsNumber = 0;

    public enum Resource { Gold, Food };
    public enum GameState { Default, AfterSelecting, PlacingTowers, Paused };


    // event functions
    void Awake()
    {
        if (Instance && Instance != this) Destroy(this);
        else Instance = this;
    }
    
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        gold += goldGeneration;
        food += foodGeneration;
    }
    
    
    
    // regular functions
    public float GetResourceValue(Resource type)
    {
        switch (type)
        {
            case Resource.Gold: return gold;
            case Resource.Food: return food;
            default: return -1;
        }
    }
    
    public string GetResourceDetails(Resource type)
    {
        switch (type)
        {
            case Resource.Gold: return $"Sources: {_minesNumber} Gold Mines\nGeneration: +{goldGeneration} / round";
            case Resource.Food: return $"Sources: {_farmsNumber} Farms\nGeneration: +{foodGeneration} / round";
            default: return "";
        }
    }
}
