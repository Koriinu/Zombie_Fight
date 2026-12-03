using UnityEngine;

public class SimpleTimer
{
    public float Duration;
    public float Elapsed;
    public bool IsFinished = false;

    public SimpleTimer(float duration)
    {
        Duration = duration;
        Elapsed = 0f;
        IsFinished = false;
    }

    public void Tick(float deltaTime)
    {
        // Increase the elapsed time by the delta time.
        Elapsed = Elapsed + deltaTime;

        // Check if the timer has reached its duration.
        if(Elapsed >= Duration)
        {
            Elapsed = Duration;
            IsFinished = true;
        }
    }

    public void Reset()
    {
        Elapsed = 0f;
        IsFinished = false;
    }
}
