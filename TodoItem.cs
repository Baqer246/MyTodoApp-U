using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace MyTodoApp.Models
{
    public class TodoItem : INotifyPropertyChanged
    {
        private string _id = Guid.NewGuid().ToString("N");
        private string _title = string.Empty;
        private bool _isDone;
        private string _priority = "متوسطة";
        private DateTimeOffset _createdAt = DateTimeOffset.Now;

        public string Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public bool IsDone
        {
            get => _isDone;
            set { _isDone = value; OnPropertyChanged(); }
        }

        public string Priority
        {
            get => _priority;
            set { _priority = value; OnPropertyChanged(); }
        }

        public DateTimeOffset CreatedAt
        {
            get => _createdAt;
            set { _createdAt = value; OnPropertyChanged(); }
        }

        public string CreatedAtText => CreatedAt.ToString("yyyy/MM/dd HH:mm");

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    // سياق JSON مولّد وقت الترجمة لدعم Native AOT بالكامل
    [JsonSerializable(typeof(List<TodoItem>))]
    public partial class TodoJsonContext : JsonSerializerContext
    {
    }
}
