using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using MyTodoApp.Models;
using Windows.Storage;
using Windows.UI.Xaml;

namespace MyTodoApp.Services
{
    public static class StorageService
    {
        private const string DataFileName = "todos.json";
        private const string ThemeKey = "AppTheme";

        public static async Task SaveItemsAsync(List<TodoItem> items)
        {
            var file = await ApplicationData.Current.LocalFolder.CreateFileAsync(
                DataFileName,
                CreationCollisionOption.ReplaceExisting);

            var json = JsonSerializer.Serialize(items, TodoJsonContext.Default.ListTodoItem);
            await FileIO.WriteTextAsync(file, json);
        }

        public static async Task<List<TodoItem>> LoadItemsAsync()
        {
            try
            {
                var file = await ApplicationData.Current.LocalFolder.GetFileAsync(DataFileName);
                var json = await FileIO.ReadTextAsync(file);
                return JsonSerializer.Deserialize(json, TodoJsonContext.Default.ListTodoItem)
                    ?? new List<TodoItem>();
            }
            catch (FileNotFoundException)
            {
                return new List<TodoItem>();
            }
        }

        public static void SaveTheme(ElementTheme theme)
        {
            ApplicationData.Current.LocalSettings.Values[ThemeKey] = theme.ToString();
        }

        public static ElementTheme LoadTheme()
        {
            if (ApplicationData.Current.LocalSettings.Values.TryGetValue(ThemeKey, out var value)
                && value is string themeName
                && Enum.TryParse<ElementTheme>(themeName, out var theme))
            {
                return theme;
            }
            return ElementTheme.Default;
        }
    }
}
