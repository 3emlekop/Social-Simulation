using UnityEngine;
using Entities;
using System;
using Enums;

namespace Mechanics
{
    public class Chore : MonoBehaviour
    {
        [Header("Essentials")]
        [SerializeField] private TaskType type;
        [Header("Gained Stats")]
        [Range(-100, 100), SerializeField] private int gainedHunger = 0;
        [SerializeField] private int gainedBoredom = 0;
        [SerializeField] private int gainedSociality = 0;
        [SerializeField] private int gainedMoney = 0;
        [SerializeField] private float neededTime = 10f;

        public TaskType Type => type;
        public Vector2 Pos => transform.localPosition;

        public void Complete(Character executer, Action completed = null)
        {
            if (executer == null)
            {
                return;
            }

            Timer.Create(transform, () =>
            {
                completed?.Invoke();
            }, Mathf.Clamp(neededTime + UnityEngine.Random.Range(-5f, 5f), 5, 100), false);
        }
    }
}