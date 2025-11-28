using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleToDoList.Models
{
    [Serializable]
    public class ToDoItem
    {
        public bool IsChecked {  get; set; }
        public TimeSpan? Ttime {  get; set; }
        public string? Content { get; set; }
    }
}
