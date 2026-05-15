using System;
using System.Linq;
using System.Windows;
using ComputerAuditWPF.Data;
using ComputerAuditWPF.Models;

namespace ComputerAuditWPF
{
    public partial class ComputerDialog : Window
    {
        private ApplicationDbContext _context;
        private PC _computer;
        private bool _isEdit;

        public ComputerDialog(ApplicationDbContext context, PC computer = null)
        {
            InitializeComponent();
            _context = context;
            _computer = computer;
            _isEdit = computer != null;

            LoadComboBoxes();

            if (_isEdit)
            {
                LoadComputerData();
                Title = "Редактирование компьютера";
            }
            else
            {
                _computer = new PC();
                Title = "Добавление компьютера";
                cmbStatus.SelectedItem = PCStatus.Active;
            }
        }

        private void LoadComboBoxes()
        {
            // Загрузка статусов
            cmbStatus.ItemsSource = Enum.GetValues(typeof(PCStatus));

            // Загрузка пользователей
            cmbUser.ItemsSource = _context.Users.ToList();

            // Загрузка офисов
            cmbOffice.ItemsSource = _context.Offices.ToList();
        }

        private void LoadComputerData()
        {
            txtInventoryNumber.Text = _computer.InventoryNumber;
            txtComputerName.Text = _computer.ComputerName;
            txtManufacturer.Text = _computer.Manufacturer;
            txtModel.Text = _computer.Model;
            txtProcessor.Text = _computer.Processor;
            txtRamGb.Text = _computer.RamGb?.ToString();
            txtStorageGb.Text = _computer.StorageGb?.ToString();
            txtOsVersion.Text = _computer.OsVersion;
            txtIpAddress.Text = _computer.IpAddress;
            txtMacAddress.Text = _computer.MacAddress;
            cmbStatus.SelectedItem = _computer.Status;

            if (_computer.UserId.HasValue)
                cmbUser.SelectedValue = _computer.UserId.Value;

            if (_computer.OfficeId.HasValue)
                cmbOffice.SelectedValue = _computer.OfficeId.Value;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _computer.InventoryNumber = txtInventoryNumber.Text;
                _computer.ComputerName = txtComputerName.Text;
                _computer.Manufacturer = txtManufacturer.Text;
                _computer.Model = txtModel.Text;
                _computer.Processor = txtProcessor.Text;
                _computer.RamGb = int.TryParse(txtRamGb.Text, out int ram) ? ram : 0;
                _computer.StorageGb = int.TryParse(txtStorageGb.Text, out int storage) ? storage : 0;
                _computer.OsVersion = txtOsVersion.Text;
                _computer.IpAddress = txtIpAddress.Text;
                _computer.MacAddress = txtMacAddress.Text;
                _computer.Status = (PCStatus)cmbStatus.SelectedItem;
                _computer.UserId = cmbUser.SelectedValue as int?;
                _computer.OfficeId = cmbOffice.SelectedValue as int?;
                _computer.LastSeen = DateTime.UtcNow;

                if (!_isEdit)
                {
                    _context.PCs.Add(_computer);
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}