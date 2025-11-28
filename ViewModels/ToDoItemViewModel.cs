using CommunityToolkit.Mvvm.ComponentModel;
using SimpleToDoList.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleToDoList.ViewModels
{
    public partial class ToDoItemViewModel : ViewModelBase
    {
        [ObservableProperty]
        private bool _isChecked;
        [ObservableProperty]
        private TimeSpan? _ttime;
        [ObservableProperty]
        private string? _content;
        public ToDoItemViewModel()
        {
            //empty
        }
        public ToDoItemViewModel(ToDoItem item)
        {
            _isChecked = item.IsChecked;
            _ttime = item.Ttime;
            _content = item.Content;
        }

        public ToDoItem GetToDoItem()
        {
            return new ToDoItem()
            {
                IsChecked = IsChecked,
                Ttime = Ttime,
                Content = Content
            };
        }
    }
}
