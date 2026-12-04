using System.Collections.Generic;
using UnityEngine.UI;
using Unity.Mathematics;
using UnityEngine;
using DG.Tweening;

public class InputCalibrationComponent : MonoBehaviour
{
    const double BEAT_INTERVAL  = 0.5;
    const int COUNT = 20;

    double firstBeatTime;
    double lastBeatTime = -1;
    double timer;
    int scheduledCount;
    bool isFinished;
    List<double> player_input = new List<double>();
    [SerializeField] Text text;

    void OnEnable()
    {
        isFinished = false;
        text.text = "Press Space to the beat";
        player_input.Clear();
        scheduledCount = 0;
        lastBeatTime = -1;
        firstBeatTime = AudioSettings.dspTime;
        timer = firstBeatTime + BEAT_INTERVAL;
        AudioManager.i.StopSong();
        AudioManager.i.Metronome.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if(isFinished) return;
        if(scheduledCount >= COUNT)
        {
            isFinished = true;
            Finish();
            return;
        }
        if(AudioSettings.dspTime >= timer - 0.1) 
        {
            AudioManager.i.Metronome.PlayScheduled(timer);
            timer += BEAT_INTERVAL;
        }
        if(Input.GetKeyDown(KeyCode.Space)) RecordInput();
    }
    void RecordInput()
    {
        double inputTime = AudioSettings.dspTime;
        double elapsed = inputTime - firstBeatTime;
        double nearestBeat = math.round(elapsed / BEAT_INTERVAL) * BEAT_INTERVAL;
        if(lastBeatTime == -1) lastBeatTime = nearestBeat;
        else if(lastBeatTime == nearestBeat) return;
        lastBeatTime = nearestBeat;
        ++scheduledCount;
        double result = elapsed - nearestBeat;
        player_input.Add(result);
    }
    void Finish()
    {
        player_input.Sort();
        GameManager.i.InputCalibration = COUNT % 2 == 0 ? (player_input[(COUNT / 2) - 1] + player_input[COUNT / 2]) / 2 : player_input[COUNT / 2];
        text.text = (GameManager.i.InputCalibration * 1000).ToString("F0") + "ms";
        DOVirtual.DelayedCall(2, () =>
        {
            UIManager.i.Options.SetActive(true);
            gameObject.SetActive(false);
        });
    }
    void OnDisable()
    {
        text.text = "Press Space to the beat";
        AudioManager.i.Metronome.Stop();
        AudioManager.i.SetBGM();
    }
}