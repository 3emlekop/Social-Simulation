using System;
using Entities;
using UnityEngine.Events;

public abstract class Task
{
    public UnityEvent OnEnded { get; private set; } = new();

    public abstract void Complete(Character executer, Action completed);
}
