using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace MauiApp4
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // inicializado para evitar warnings
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}