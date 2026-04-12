using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public static Timer instance;

    public static float time { get; private set; }
    [SerializeField] GameObject canvas;
    [SerializeField] TextMeshProUGUI[] texts;
    [SerializeField] int savedTimes;
    //If a time in times = 0 then it has not been set and can just not be drawn in the leader-board
    float[] times;
    [SerializeField] bool resetTimes;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("two HighManagers in scene");
            Destroy(this.gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
        }

        if (resetTimes)
        {
            for (int i = 0; i < savedTimes; i++)
            {
                PlayerPrefs.SetFloat("time" + i, 0);
            }
        }

        canvas.SetActive(false);

        times = new float[savedTimes];
    }

    private void Start()
    {
        savedTimes = texts.Length;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.U)) Restart();
        time += Time.unscaledDeltaTime;
    }

    public void SaveTime()
    {
        bool isChanged = false;
        for (int i = 0; i < savedTimes; i++)
        {
            if(PlayerPrefs.HasKey("time" + i))
            {
                
                times[i] = PlayerPrefs.GetFloat("time" + i);
            }
        }

        for (int i = 0; i < savedTimes; i++)
        {
            
            if(time < times[i] && !isChanged || times[i] == 0 && !isChanged)
            {
                isChanged = true;
                for (int j = savedTimes - 2; j > i; j--)
                {
                    times[j + 1] = times[j];
                }

                times[i] = time;
            }

            PlayerPrefs.SetFloat ("time" + i, times[i]);
        }
        PlayerPrefs.Save();
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement.instance.SetCanMove(false);
        if (other.gameObject.CompareTag("Player"))
        {
            Time.timeScale = 0;
            OpenCanvas();
        }
    }

    public void OpenCanvas()
    {

        canvas.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SaveTime();
        for (int i = 0; i < savedTimes; i++)
        {
            float savedTime = 0;
            if (PlayerPrefs.HasKey("time" + i))
            {
                savedTime = PlayerPrefs.GetFloat("time" + i.ToString());

                if (savedTime != 0)
                {
                    List<char> secs = (savedTime % 60).ToString("F2").ToList();
                    if (secs.Count == 4)
                    {
                        secs.Insert(0, '0');
                    }
                    string secsStr = "";
                    foreach (char c in secs)
                    {
                        secsStr += c;
                    }
                    texts[i].text = Mathf.Floor(savedTime / 60) + ":" + secsStr;
                }
                else
                {
                    texts[i].text = "";
                }
            }
        }
        
    }

    public void Restart()
    {

        
        PlayerMovement.instance.SetCanMove(true);
        Time.timeScale = 1;
        SceneManager.LoadScene("Level1");
    }
}
