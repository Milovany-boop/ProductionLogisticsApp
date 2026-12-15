using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using ProductionLogisticsApp.Model;  
namespace ProductionLogisticsApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? ""));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var hash = Hash(PasswordBox.Password);

            try
            {
                using (var db = new ProductionLogisticsDBEntities())
                {
                    var user = db.Set<User>().FirstOrDefault(u =>
                        u.Login == login && u.PasswordHash == hash && u.IsActive);

                    if (user == null)
                    {
                        ErrorText.Text = "Неверный логин или пароль";
                        return;
                    }

                    Session.UserID = user.UserID;
                    Session.FullName = user.FullName;
                    Session.Role = db.Database.SqlQuery<string>(
                        "SELECT TOP 1 r.RoleName " +
                        "FROM dbo.UserRole ur " +
                        "INNER JOIN dbo.Role r ON r.RoleID = ur.RoleID " +
                        "WHERE ur.UserID = @p0",
                        user.UserID).FirstOrDefault();

                    new MainWindow().Show();
                    Close();
                }
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка БД: " + ex.Message;
            }
        }
    }
}