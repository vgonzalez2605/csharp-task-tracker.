using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperTraining
{
    internal class TaskItem
    {
        public string Title;

        public TaskItem(string title)
        {
            Title = title;
        }




        public bool IsCompleted { get; private set; }

        public void MarkComplete()
        {
            IsCompleted = true;
        }
    }
}
