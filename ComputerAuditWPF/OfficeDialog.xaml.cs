using System;
using System.Windows;
using ComputerAuditWPF.Data;
using ComputerAuditWPF.Models;

namespace ComputerAuditWPF
{
    public partial class OfficeDialog : Window
    {
        private ApplicationDbContext _context;
        private Office _office;
        private bool _isEdit;

        public OfficeDialog(ApplicationDbContext context, Office office = null)
        {
            InitializeComponent();
            _context = context;
            _office = office;
            _isEdit = office != null;

            if (_isEdit)
            {
                LoadOfficeData();
                Title = "Редактирование офиса";
            }
            else
            {
                _office = new Office();
                Title = "Добавление офиса";
            }
        }

        private void LoadOfficeData()
        {
            txtNumber.Text = _office.Number;
            txtAddress.Text = _office.Address;
            txtFloor.Text = _office.Floor;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtNumber.Text))
                {
                    MessageBox.Show("Введите номер офиса!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _office.Number = txtNumber.Text.Trim();
                _office.Address = txtAddress.Text.Trim();
                _office.Floor = txtFloor.Text.Trim();

                if (!_isEdit)
                {
                    _context.Offices.Add(_office);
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