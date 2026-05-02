using Data;
using UnityEngine;
using Mechanics;

namespace Entities
{
    public abstract class Character : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] protected CharacterPreview characterUI;
        [SerializeField] protected CharacterAgent characterAgent;

        [Header("Properties")]
        [Range(0, 2), SerializeField] protected int spriteSetId = 0;
        [Range(1, 100), SerializeField] protected int minAge = 0;
        [Range(1, 100), SerializeField] protected int maxAge = 100;
        [Range(50, 150), SerializeField] protected int maxHunger = 100;
        [Range(10, 500), SerializeField] protected int maxBoredom = 100;
        [Range(10, 500), SerializeField] protected int maxSociality = 100;
        [Range(1, 100), SerializeField] protected int introversion = 50;
        [Range(1, 100), SerializeField] protected int rationality = 50;
        [SerializeField] protected int startMoney = 1000;

        protected CharacterData data;

        public TaskScheduler TaskScheduler { get; private set; }
        public int MaxSociality => maxSociality;
        public virtual CharacterData Data
        {
            get
            {
                if (data == null)
                {
                    data = new()
                    {
                        Age = Random.Range(minAge, maxAge),
                        Surname = StaticCharacterData.Instance.RandomSurname,
                        Hunger = maxHunger,
                        Boredom = maxBoredom,
                        Sociality = maxSociality,
                        Money = startMoney,
                        Introversion = introversion,
                        Rationality = rationality,
                    };
                }
                return data;
            }
        }
        public CharacterPreview Interface => characterUI;
        public CharacterAgent Agent => characterAgent;

        protected void Start()
        {
            TaskScheduler = new(this);
            UpdateInterfaces();
            LogConsole.Instance.AddCharacterLine(Data.Name, "Created in this world!");
        }

        public void UpdateInterfaces()
        {
            characterUI.Apply(Data);
            characterAgent.Apply(Data);
        }

        protected void OnValidate()
        {
            if (minAge > maxAge)
            {
                maxAge = minAge;
            }
        }

        public void DecreaseStats()
        {
            Data.Hunger -= 0.1f;
            Data.Sociality -= 5f / introversion;
            Data.Boredom -= 0.1f;
        }

        public void UpdateTasks()
        {
            if (TaskScheduler.IsExecuting)
            {
                return;
            }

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

            /*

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
