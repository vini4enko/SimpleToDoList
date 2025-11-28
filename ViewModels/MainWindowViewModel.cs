using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SimpleToDoList.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public ObservableCollection<ToDoItemViewModel> ToDoItems { get; set; } = new ObservableCollection<ToDoItemViewModel>();

        /// <summary>
        /// Принимает или устанавливает содержание для добавляемых элементов.
        /// Если это свойство не пустое, команда AddItemCommand будет доступна автоматически
        /// </summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddItemCommand))] //Этот атрибут будет делать недействительной команду каждый раз при изменении свойства
        private string? _newItemContent;
        [ObservableProperty]
        private TimeSpan? _newTimeContent;

        //public TimeSpan? TimeContent {get; set}

        const string fileName = "ToDoList.xml";

        /// Возвращает NewItemContent, если новый элемент может быть добавлен.
        /// Необходимо, чтобы новый элемент был текстои
        private bool CanAddItem()
        {
            return !string.IsNullOrWhiteSpace(NewItemContent);
        }

        ///Добавляет элемент в список
        [RelayCommand(CanExecute = nameof(CanAddItem))]
        public void AddItem()
        {
            string tt;
            ToDoItems.Add(new ToDoItemViewModel()
            {
                //Content = TimeContent.ToString() + " | " + NewItemContent,
                Ttime = NewTimeContent,
                Content = NewItemContent
            });
            NewItemContent = null;
            NewTimeContent = null;
        }

        ///Удаляет данный элемент из списка
        [RelayCommand]
        public void RemoveItem(ToDoItemViewModel item)
        {
            ToDoItems.Remove(item);
        }

        [RelayCommand]
        public async Task Save()
        {
            try
            {
                // Создаем список для сериализации (ObservableCollection плохо сериализуется)
                var itemsList = ToDoItems.ToList();

                XmlSerializer xml = new XmlSerializer(typeof(List<ToDoItemViewModel>));
                using (Stream fStream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    xml.Serialize(fStream, itemsList);
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Внимание!", "Ошибка сохранения!\nТип: " + ex.GetType() + "\nСообщение: " + ex.Message, ButtonEnum.Ok);
                await box.ShowAsync();
            }
        }

        [RelayCommand]
        public async Task Restore()
        {
            try
            {
                if (!File.Exists(fileName))
                {
                    var box = MessageBoxManager.GetMessageBoxStandard("Внимание!", "Файл не найден!", ButtonEnum.Ok);
                    await box.ShowAsync();
                    return;
                }

                XmlSerializer xml = new XmlSerializer(typeof(List<ToDoItemViewModel>));
                using Stream fStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                var itemsList = (List<ToDoItemViewModel>)xml.Deserialize(fStream);

                // Очищаем и добавляем элементы с уведомлением об изменении
                Clear();
                foreach (var item in itemsList)
                {
                    ToDoItems.Add(item);
                }
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Внимание!", "Ошибка чтения!\nТип: " + ex.GetType() + "\nСообщение: " + ex.Message, ButtonEnum.Ok);
                await box.ShowAsync();
            }
        }

        [RelayCommand]
        public void Clear() { ToDoItems.Clear(); }
    }
}

