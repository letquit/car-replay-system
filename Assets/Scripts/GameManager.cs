using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public float totalTime = 60f; // 游戏总时间（秒）
    
    [Header("References")]
    public PrometeoCarController player;
    public ReplayManager replayManager;
    public Text timeText;      // UI文本显示时间
    public Text rewindText;    // 倒放提示UI
    public Text gameOverText;
    
    // Private variables
    private float m_time;
    private bool m_gameEnded = false;
    
    void Start()
    {
        m_time = totalTime;
        
        if (replayManager == null)
            replayManager = ReplayManager.instance;
            
        if (player == null)
            player = FindAnyObjectByType<PrometeoCarController>();
        
        StartGame();
    }
    
    void Update()
    {
        if (m_gameEnded) return;
        
        bool isRewinding = replayManager != null && replayManager.IsRewinding();
        
        if (isRewinding)
        {
            float rewindSpeed = replayManager.GetRewindSpeed();
            m_time += Time.deltaTime * rewindSpeed;
            
            if (m_time > totalTime)
            {
                m_time = totalTime;
                replayManager.StopRewind();
            }
        }
        else
        {
            m_time -= Time.deltaTime;
            
            if (m_time <= 0)
            {
                m_time = 0;
                EndGame();
            }
        }
        
        UpdateTimeText();
        
        UpdateRewindUI(isRewinding);
    }
    
    public void StartGame()
    {
        m_gameEnded = false;
        m_time = totalTime;
    
        if (replayManager != null && replayManager.replayContainer != null)
        {
            replayManager.replayContainer.ClearSnapshots();
        }
    
        if (player != null)
        {
            player.ControlsDisabled = false;
        }
    
        if (replayManager != null)
            replayManager.StartRecording();
        
        Debug.Log("Game Started!");
    }
    
    public void EndGame()
    {
        if (m_gameEnded) return;
    
        m_gameEnded = true;
    
        if (player != null)
        {
            player.ControlsDisabled = true;
        }
    
        if (replayManager != null)
            replayManager.Stop();
    
        if (replayManager != null)
            replayManager.StartPlayback();
    
        gameOverText.gameObject.SetActive(true);
        
        Debug.Log("Game Ended!");
    }
    
    public void RestartGame()
    {
        StartGame();
    }
    
    public void ToggleRewind(bool startRewind)
    {
        if (replayManager == null || m_gameEnded) return;
        
        if (startRewind)
        {
            replayManager.StartRewind();
        }
        else
        {
            replayManager.StopRewind();
        }
    }
    
    void UpdateTimeText()
    {
        if (timeText != null)
        {
            float remainingTime = totalTime - m_time;
            TimeSpan timeSpan = TimeSpan.FromSeconds(remainingTime);
            timeText.text = timeSpan.ToString(@"mm\:ss");
        }
    }
    
    void UpdateRewindUI(bool isRewinding)
    {
        if (rewindText != null)
        {
            if (isRewinding)
            {
                float blink = Mathf.PingPong(Time.time * 4, 1);
                rewindText.text = "⏮ REWIND";
                rewindText.color = new Color(1f, 0.3f, 0.3f, blink);
                rewindText.enabled = true;
            }
            else
            {
                rewindText.text = "";
                rewindText.color = Color.clear;
                rewindText.enabled = false;
            }
        }
    }
    
    public float GetRemainingTime()
    {
        return totalTime - m_time;
    }
}