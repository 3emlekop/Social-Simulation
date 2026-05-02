using System;
using Unity.VisualScripting;
using UnityEngine;

public sealed class Timer
{
    private Action action;
    private float time;
    public bool IsRunning { get; private set; } = false;
    private bool isLooped = false;
    private float startTime;
    private byte iterations = 1;
    private bool destroyOnEnd = false;
    private Action endAction;
    private TimerBehaviour timerBehaviour;

    private class TimerBehaviour : MonoBehaviour
    {
        public Action onUpdate;
        private void FixedUpdate()
        {
            if (onUpdate != null)
            {
                onUpdate();
            }
        }
    }

    #region Timer Constructors
    private Timer(Action action, float time, byte iterations, TimerBehaviour timerBehaviour, Action endAction)
    {
        if (action != null)
            this.action = action;
        if (time >= 0)
        {
            this.time = time;
            startTime = time;
        }
        IsRunning = true;
        isLooped = false;
        this.iterations = iterations;
        this.timerBehaviour = timerBehaviour;
        this.endAction = endAction;
    }

    private Timer(Action action, float time, bool isLooped, TimerBehaviour timerBehaviour)
    {
        if (action != null)
            this.action = action;
        if (time >= 0)
        {
            this.time = time;
            startTime = time;
        }
        IsRunning = true;
        this.isLooped = isLooped;
        destroyOnEnd = !isLooped;
        iterations = 1;
        this.timerBehaviour = timerBehaviour;
        endAction = null;
    }
    #endregion

    #region Timer Create Overloads
    public static Timer Create(Transform transform, Action action, float time, byte iterations, Action endAction = null)
    {
        var timerBehaviour = transform.AddComponent<TimerBehaviour>();
        Timer timer = new Timer(action, time, iterations, timerBehaviour, endAction);
        timerBehaviour.onUpdate = timer.Tick;

        return timer;
    }

    public static Timer Create(Transform transform, Action action, float time, bool isLooped)
    {
        var timerBehaviour = transform.AddComponent<TimerBehaviour>();
        Timer timer = new Timer(action, time, isLooped, timerBehaviour);
        timerBehaviour.onUpdate = timer.Tick;

        return timer;
    }
    #endregion

    public void Tick()
    {
        if (!IsRunning)
            return;

        time -= Time.fixedDeltaTime;
        if (time < 0)
        {
            if (iterations < 1)
            {
                if (destroyOnEnd)
                    DestroySelf();
                else
                    Disable();

                endAction?.Invoke();
                return;
            }

            action();
            time = startTime;

            if (isLooped)
                return;
            else
                iterations--;
        }
    }

    public void Enable()
    {
        if (action != null) { IsRunning = true; time = startTime; }
    }

    public void Disable()
    {
        if (action != null) { IsRunning = false; }
    }

    private void DestroySelf()
    {
        if (timerBehaviour != null)
            UnityEngine.Object.Destroy(timerBehaviour);
        Disable();
    }

    public void SetIterations(byte count)
    {
        iterations = count;
    }

    public void SetCooldown(float cooldown)
    {
        time = cooldown;
        startTime = cooldown;
    }

    public void SetCooldown(double cooldown)
    {
        time = (float)cooldown;
        startTime = time;
    }
}
