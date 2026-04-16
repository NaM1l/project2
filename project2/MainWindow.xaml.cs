
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using project2.Models;
using TaskStatus = project2.Models.TaskStatus;

namespace project2.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly string _filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
            "tasks_project2.json");
        public ObservableCollection<TaskItem> AllTasks { get; set; } = new();
        [ObservableProperty]
        private ObservableCollection<TaskItem> _displayedTasks = new();
        [ObservableProperty]
        private string _inputTitle = "";
        [ObservableProperty]
        private string _inputDesc = "";
        [ObservableProperty]
        private TaskStatus _inputStatus = TaskStatus.NewTask;
        [ObservableProperty]
        private Priority _inputPriority = Priority.Medium;
        [ObservableProperty]
        private string _searchText = "";
        [ObservableProperty]
        private TaskStatus? _filterStatus = null;
        [ObservableProperty]
        private string _sortBy = "Date";

        public MainViewModel()
        {
            LoadFromFile();
            ApplyFilters();
        }
        private void LoadFromFile()
        {
            if (File.Exists(_filePath))
            {
                try 
                {
                    var json = File.ReadAllText(_filePath);
                    var list = JsonSerializer.Deserialize<List<TaskItem>>(json);
                    if (list != null)
                    {
                        AllTasks.Clear();
                        foreach (var t in list) AllTasks.Add(t);
                    }
                }
                catch (Exception)
                {
                    AllTasks.Clear();
                }
            }
        }
        private void SaveToFile()
        {
            try 
            {
                var json = JsonSerializer.Serialize(AllTasks.ToList(), new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }
        [RelayCommand]
        private void AddTask()
        {
            if (string.IsNullOrWhiteSpace(InputTitle)) 
            {
                System.Windows.MessageBox.Show("Введите название задачи!");
                return;
            }
            var newTask = new TaskItem
            {
                Id = AllTasks.Any() ? AllTasks.Max(t => t.Id) + 1 : 1,
                Title = InputTitle,
                Description = InputDesc,
                Status = InputStatus,
                Priority = InputPriority,
                CreatedDate = DateTime.Now
            };
            AllTasks.Add(newTask);
            SaveToFile();
            InputTitle = "";
            InputDesc = "";
            ApplyFilters();
        }
        [RelayCommand]
        private void DeleteTask(TaskItem task)
        {
            if (task != null && AllTasks.Contains(task))
            {
                AllTasks.Remove(task);
                SaveToFile();
                ApplyFilters();
            }
        }
        partial void OnSearchTextChanged(string value) => ApplyFilters();
        partial void OnFilterStatusChanged(TaskStatus? value) => ApplyFilters();
        partial void OnSortByChanged(string value) => ApplyFilters();
        private void ApplyFilters()
        {
            IEnumerable<TaskItem> query = AllTasks;
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(t => t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }
            if (FilterStatus.HasValue)
            {
                query = query.Where(t => t.Status == FilterStatus.Value);
            }
            if (SortBy == "Title")
                query = query.OrderBy(t => t.Title);
            else
                query = query.OrderByDescending(t => t.CreatedDate);
            DisplayedTasks.Clear();
            foreach (var item in query)
            {
                DisplayedTasks.Add(item);
            }
        }
    }
}