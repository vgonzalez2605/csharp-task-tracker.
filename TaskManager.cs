using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperTraining
{
    internal class TaskManager
    {
        private List<TaskItem> _tasks = new List<TaskItem>();


        public void AddTask(string title)
        {
            TaskItem task = new TaskItem(title);
            _tasks.Add(task);
        }

        public IReadOnlyList<TaskItem> GetTasks()
        {
           return _tasks.AsReadOnly();
        }

        public void CompleteTask(int number)
        {
            
            if (number < 1 || number > _tasks.Count)
            {
                return;
            }
            else
            {
                _tasks[number-1].MarkComplete();
            }
        }

    }
}
