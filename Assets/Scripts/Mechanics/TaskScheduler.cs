using System.Collections.Generic;
using Entities;

namespace Mechanics
{
    public class TaskScheduler
    {
        private Queue<Task> taskQueue = new();
        private Character character;
        private bool isExecuting;

        public bool IsExecuting => isExecuting;

        public TaskScheduler(Character character)
        {
            this.character = character;
        }

        public void AddTask(Task task)
        {
            taskQueue.Enqueue(task);
            if (!isExecuting)
            {
                ExecuteNextTask();
            }
        }

        private void ExecuteNextTask()
        {
            if (taskQueue.Count == 0)
            {
                isExecuting = false;
                return;
            }

            isExecuting = true;
            Task nextTask = taskQueue.Dequeue();
            nextTask.Complete(character, ExecuteNextTask);
        }

        public void ClearTasks()
        {
            taskQueue.Clear();
            isExecuting = false;
        }
    }
}
