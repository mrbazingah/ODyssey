using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HighManager : MonoBehaviour
{
    public static HighManager instance;

    float realHigh;
    public static float high { get; private set; }
    [SerializeField] float highSmoothing;
    [SerializeField] float SecondsHighLasts;
    [SerializeField] AnimationCurve highCurve;
    [SerializeField] float SecondsShakeLasts;
    [SerializeField] AnimationCurve shakeCurve;
    [SerializeField] MusicManager music;
    float highFallof;
    float shakeTime;
    bool isStarted;
    public bool isTalking;
    public bool isFinished = true;
    float deathHigh;
    [SerializeField]float deathHighSpeed;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
        }

        if (SceneManager.GetActiveScene().name == "Level1")
        {
            isStarted = false;
        }
        shakeTime = SecondsShakeLasts;
        highFallof = 1/SecondsHighLasts;

        realHigh = 0;
        high = 0;
    }

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        print(scene.name);
    }

    public void StartHigh()
    {
        isStarted = true;
    }

    private void Update()
    {
        if (isFinished) 
        {
            deathHigh += deathHighSpeed;
            Shader.SetGlobalFloat("_High", deathHigh);
            return;
        }
        if (isTalking) 
        {
            deathHigh = highCurve.Evaluate(high);
            return;
        }

        realHigh -= highFallof * Time.deltaTime;
        if(realHigh <= 0 && isStarted)
        {
            FindFirstObjectByType<PlayerHealth>().Death();
        }
        realHigh = Mathf.Clamp(realHigh, 0, 1);
        high = Mathf.Clamp(high, 0, 1);

        Shader.SetGlobalFloat("_High", highCurve.Evaluate(high));

        high += (realHigh - high) * highSmoothing * Time.deltaTime;
        if(shakeTime <= 1)
        {
            shakeTime += Time.deltaTime * (1 / SecondsShakeLasts);

            Shader.SetGlobalFloat("_ShakeIntesity", shakeCurve.Evaluate(shakeTime));
        }
    }

    public void AddDrugs(float amount)
    {
        shakeTime = 0;
        realHigh += amount;
        realHigh = Mathf.Clamp(realHigh, 0, 1);
        music.StartHighMusic();
    }

    public void Damage(float amount)
    {
        AddDrugs(-amount);
    }
}
