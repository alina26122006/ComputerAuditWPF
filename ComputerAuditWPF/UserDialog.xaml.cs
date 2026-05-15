using System;
using System.Windows;
using ComputerAuditWPF.Data;
using ComputerAuditWPF.Models;

namespace ComputerAuditWPF
{
    public partial class UserDialog : Window
    {
        private ApplicationDbContext _context;
        private User _user;
        private bool _isEdit;

        public UserDialog(ApplicationDbContext context, User user = null)
        {
            InitializeComponent();
            _context = context;
            _user = user;
            _isEdit = user != null;

            if (_isEdit)
            {
                LoadUserData();
                Title = "Редактирование пользователя";
            }
            else
            {
                _user = new User();
                Title = "Добавление пользователя";
            }
        }

        private void LoadUserData()
        {
            txtLogin.Text = _user.Login;
            txtName.Text = _user.Name;
            txtEmail.Text = _user.Email;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(txtLogin.Text))
                {
                    MessageBox.Show("Введите логин!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите имя пользователя!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _user.Login = txtLogin.Text.Trim();
                _user.Name = txtName.Text.Trim();
                _user.Email = txtEmail.Text.Trim();

                if (!_isEdit)
                {
                    _context.Users.Add(_user);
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