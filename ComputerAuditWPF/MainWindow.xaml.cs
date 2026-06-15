using ComputerAuditWPF.Data;
using ComputerAuditWPF.Models;
using ComputerAuditWPF.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ComputerAuditWPF
{
    public partial class MainWindow : Window
    {
        private ApplicationDbContext _context;
        private string _connectionString;
        private ExportService _exportService;

        public MainWindow()
        {
            InitializeComponent();
            _exportService = new ExportService();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Загружаем строку подключения из appsettings.json
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                _connectionString = configuration.GetConnectionString("DefaultConnection");
                _context = new ApplicationDbContext(_connectionString);

                // Проверяем подключение
                _context.Database.CanConnect();

                LoadAllData();
                LoadComputersForHistory(); // Загружаем компьютеры для выпадающего списка в истории
                SetStatus("Подключение к БД успешно", true);
            }
            catch (Exception ex)
            {
                SetStatus($"Ошибка подключения: {ex.Message}", false);
                MessageBox.Show($"Не удалось подключиться к базе данных!\n\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAllData()
        {
            LoadComputers();
            LoadUsers();
            LoadOffices();
            LoadEvents();
        }

        private void LoadComputers()
        {
            try
            {
                var computers = _context.PCs
                    .Include(p => p.User)
                    .Include(p => p.Office)
                    .OrderBy(p => p.IdPc)
                    .ToList();

                dgComputers.ItemsSource = computers;
                SetStatus($"Загружено компьютеров: {computers.Count}", true);
            }
            catch (Exception ex)
            {
                SetStatus($"Ошибка загрузки компьютеров: {ex.Message}", false);
            }
        }

        private void LoadComputersForHistory()
        {
            try
            {
                var computers = _context.PCs
                    .OrderBy(p => p.ComputerName)
                    .ToList();

                cmbSelectComputer.ItemsSource = computers;
                cmbSelectComputer.DisplayMemberPath = "ComputerName";
                cmbSelectComputer.SelectedValuePath = "IdPc";
            }
            catch (Exception ex)
            {
                SetStatus($"Ошибка загрузки списка компьютеров: {ex.Message}", false);
            }
        }

        private void LoadUsers()
        {
            try
            {
                var users = _context.Users
                    .OrderBy(u => u.IdUser)
                    .ToList();

                dgUsers.ItemsSource = users;
            }
            catch (Exception ex)
            {
                SetStatus($"Ошибка загрузки пользователей: {ex.Message}", false);
            }
        }

        private void LoadOffices()
        {
            try
            {
                var offices = _context.Offices
                    .OrderBy(o => o.OfficeId)
                    .ToList();

                dgOffices.ItemsSource = offices;
            }
            catch (Exception ex)
            {
                SetStatus($"Ошибка загрузки офисов: {ex.Message}", false);
            }
        }

        private void LoadEvents()
        {
            try
            {
                var events = _context.EventLogs
                    .Include(e => e.PC)
                    .OrderByDescending(e => e.CreatedAt)
                    .Take(100)
                    .ToList();

                dgEvents.ItemsSource = events;
            }
            catch (Exception ex)
            {
                SetStatus($"Ошибка загрузки событий: {ex.Message}", false);
            }
        }

        // Загрузка истории отчетов для выбранного компьютера
        private void LoadHistoryForComputer(int pcId)
        {
            try
            {
                var reports = _context.PCReports
                    .Where(r => r.PcId == pcId)
                    .OrderByDescending(r => r.ReportedAt)
                    .Select(r => new
                    {
                        r.Id,
                        r.ReportedAt,
                        r.ReportStatus
                    })
                    .ToList();

                dgHistory.ItemsSource = reports;
                SetStatus($"Загружено отчетов: {reports.Count}", true);
            }
            catch (Exception ex)
            {
                SetStatus($"Ошибка загрузки истории: {ex.Message}", false);
                dgHistory.ItemsSource = null;
            }
        }

        private void SetStatus(string message, bool isSuccess)
        {
            lblStatus.Text = message;
            lblStatus.Foreground = isSuccess ?
                System.Windows.Media.Brushes.Green :
                System.Windows.Media.Brushes.Red;
        }

        // Поиск
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = txtSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadComputers();
                return;
            }

            var filteredComputers = _context.PCs
                .Include(p => p.User)
                .Include(p => p.Office)
                .Where(p => p.ComputerName.ToLower().Contains(searchText) ||
                           p.InventoryNumber.ToLower().Contains(searchText))
                .ToList();

            dgComputers.ItemsSource = filteredComputers;
        }

        // Обработчик выбора компьютера в истории
        private void CmbSelectComputer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSelectComputer.SelectedValue != null && cmbSelectComputer.SelectedValue is int pcId)
            {
                LoadHistoryForComputer(pcId);
            }
            else
            {
                dgHistory.ItemsSource = null;
            }
        }

        // Обработчик кнопки загрузки истории
        private void BtnLoadHistory_Click(object sender, RoutedEventArgs e)
        {
            if (cmbSelectComputer.SelectedValue != null && cmbSelectComputer.SelectedValue is int pcId)
            {
                LoadHistoryForComputer(pcId);
            }
            else
            {
                MessageBox.Show("Выберите компьютер из списка", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // CRUD операции для компьютеров
        private void BtnAddComputer_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ComputerDialog(_context);
            if (dialog.ShowDialog() == true)
            {
                LoadComputers();
                LoadComputersForHistory(); // Обновляем список для истории
                SetStatus("Компьютер добавлен", true);
            }
        }

        private void BtnEditComputer_Click(object sender, RoutedEventArgs e)
        {
            if (dgComputers.SelectedItem is PC selectedComputer)
            {
                var dialog = new ComputerDialog(_context, selectedComputer);
                if (dialog.ShowDialog() == true)
                {
                    LoadComputers();
                    LoadComputersForHistory(); // Обновляем список для истории
                    SetStatus("Компьютер обновлен", true);
                }
            }
            else
            {
                MessageBox.Show("Выберите компьютер для редактирования", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteComputer_Click(object sender, RoutedEventArgs e)
        {
            if (dgComputers.SelectedItem is PC selectedComputer)
            {
                var result = MessageBox.Show($"Удалить компьютер {selectedComputer.ComputerName}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.PCs.Remove(selectedComputer);
                        _context.SaveChanges();
                        LoadComputers();
                        LoadComputersForHistory(); // Обновляем список для истории
                        SetStatus("Компьютер удален", true);
                    }
                    catch (Exception ex)
                    {
                        SetStatus($"Ошибка удаления: {ex.Message}", false);
                        MessageBox.Show($"Не удалось удалить компьютер: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите компьютер для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefreshComputers_Click(object sender, RoutedEventArgs e)
        {
            LoadComputers();
        }

        // CRUD операции для пользователей
        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new UserDialog(_context);
            if (dialog.ShowDialog() == true)
            {
                LoadUsers();
                SetStatus("Пользователь добавлен", true);
            }
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                var dialog = new UserDialog(_context, selectedUser);
                if (dialog.ShowDialog() == true)
                {
                    LoadUsers();
                    SetStatus("Пользователь обновлен", true);
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                var result = MessageBox.Show($"Удалить пользователя {selectedUser.Name}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.Users.Remove(selectedUser);
                        _context.SaveChanges();
                        LoadUsers();
                        SetStatus("Пользователь удален", true);
                    }
                    catch (Exception ex)
                    {
                        SetStatus($"Ошибка удаления: {ex.Message}", false);
                        MessageBox.Show($"Не удалось удалить пользователя: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefreshUsers_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        // CRUD операции для офисов
        private void BtnAddOffice_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OfficeDialog(_context);
            if (dialog.ShowDialog() == true)
            {
                LoadOffices();
                SetStatus("Офис добавлен", true);
            }
        }

        private void BtnEditOffice_Click(object sender, RoutedEventArgs e)
        {
            if (dgOffices.SelectedItem is Office selectedOffice)
            {
                var dialog = new OfficeDialog(_context, selectedOffice);
                if (dialog.ShowDialog() == true)
                {
                    LoadOffices();
                    SetStatus("Офис обновлен", true);
                }
            }
            else
            {
                MessageBox.Show("Выберите офис для редактирования", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteOffice_Click(object sender, RoutedEventArgs e)
        {
            if (dgOffices.SelectedItem is Office selectedOffice)
            {
                var result = MessageBox.Show($"Удалить офис {selectedOffice.Number}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.Offices.Remove(selectedOffice);
                        _context.SaveChanges();
                        LoadOffices();
                        SetStatus("Офис удален", true);
                    }
                    catch (Exception ex)
                    {
                        SetStatus($"Ошибка удаления: {ex.Message}", false);
                        MessageBox.Show($"Не удалось удалить офис: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите офис для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRefreshOffices_Click(object sender, RoutedEventArgs e)
        {
            LoadOffices();
        }

        // Кнопка показа детальной информации о компьютере
        private void BtnShowDetails_Click(object sender, RoutedEventArgs e)
        {
            if (dgComputers.SelectedItem is PC selectedComputer)
            {
                // Ищем последний отчет для этого ПК
                var lastReport = _context.PCReports
                    .Where(r => r.PcId == selectedComputer.IdPc)
                    .OrderByDescending(r => r.ReportedAt)
                    .FirstOrDefault();

                if (lastReport != null && !string.IsNullOrEmpty(lastReport.RawData))
                {
                    var detailsWindow = new ComputerDetailsWindow(lastReport.RawData, selectedComputer.ComputerName);
                    detailsWindow.Owner = this;
                    detailsWindow.ShowDialog();
                }
                else
                {
                    MessageBox.Show($"Для компьютера {selectedComputer.ComputerName} нет сохраненных отчетов.",
                        "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите компьютер для просмотра деталей", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        

        private void BtnExportComputersExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var computers = _context.PCs
                    .Include(p => p.User)
                    .Include(p => p.Office)
                    .ToList();

                if (computers.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _exportService.ExportComputersToExcel(computers, "Компьютеры");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}