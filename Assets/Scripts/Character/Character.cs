using Data;
using UnityEngine;
using Mechanics;

namespace Entities
{
    public abstract class Character : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] protected CharacterPreview preview;
        [SerializeField] protected CharacterAgent agent;

        public TaskScheduler TaskScheduler { get; private set; }
        public CharacterPreview Preview => preview;
        public CharacterAgent Agent => agent;
        public CharacterData Data { get; private set; }
        public uint ID { get; private set; } = 0;

        protected void Start()
        {
            TaskScheduler = new(this);
            UpdateInterfaces();
            LogConsole.Instance.AddCharacterLine(gameObject.name, "Created in this world!");
        }

        public void Init(CharacterData data)
        {
            Data = data;
        }

        public void UpdateInterfaces()
        {
            // preview.Apply(Data);
            // agent.Apply(Data);
        }

        public void UpdateTasks()
        {
            if (TaskScheduler.IsExecuting)
            {
                return;
            }

            /*
            if (Data.Hunger < 30)
            {
                //TaskScheduler.AddTask(new FindFood());
            }

            if (Data.Boredom < 30)
            {
                //TaskScheduler.AddTask(new Entertain());
            }

            if (Data.Sociality < 30)
            {
                //TaskScheduler.AddTask(new FindSociality());
            }


            if(Random.Range(0, 100) < 30)
            {
                TaskScheduler.AddTask(new Relax());
            }
            else if(Random.Range(0, 100) < 30)
            {
                TaskScheduler.AddTask(new Talk());
            }
            */
        }
    }
}
