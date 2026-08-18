using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.CompilerServices;
using System.ComponentModel;

namespace Questify.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string title { get; set; } = String.Empty;
        public DateTime DueDate { get; set; } = DateTime.Now;
        public DateTime DueTime { get; set; } = DateTime.Now;
        public bool IsDone { get; set; }

    }
}
