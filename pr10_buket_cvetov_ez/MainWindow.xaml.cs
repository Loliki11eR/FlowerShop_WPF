using pr10_buket_cvetov_ez.Models;
using System.Linq;
using System.Windows;

namespace pr10_buket_cvetov_ez
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // общая функция входа в главное окно
        private void OtkrytGlavnoe(Users polzovatel)
        {
            App.tekushiyUser = polzovatel;
            new CatalogWindow().Show();
            Close();
        }

        private void Vhod_Click(object sender, RoutedEventArgs e)
        {
            // если поля не заполнены
            if (vhodLogin.Text == "" || vhodParol.Password == "")
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            try
            {
                using (var db = new db_buket_cvetov_ezContext())
                {
                    // проверка логина и пароля
                    var polzovatel = db.Users.FirstOrDefault(u => u.Login == vhodLogin.Text && u.Password == vhodParol.Password);
                    if (polzovatel != null)
                    {
                        OtkrytGlavnoe(polzovatel);
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль");
                    }
                }
            }
            catch
            {
                // если база недоступна или произошла ошибка
                MessageBox.Show("Ошибка подключения к базе данных");
            }
        }


        private void Reg_Click(object sender, RoutedEventArgs e)
        {
            // проверка логина и пароля
            if (string.IsNullOrWhiteSpace(regLogin.Text) || string.IsNullOrWhiteSpace(regParol.Password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            // общая проверка фио, телефона и адреса
            if (!App.ProveritDannye(regFio.Text, regTelefon.Text, regAdres.Text, false))
                return;

            try
            {
                using (var db = new db_buket_cvetov_ezContext())
                {
                    // проверка занятости логина
                    if (db.Users.FirstOrDefault(u => u.Login == regLogin.Text) != null)
                    {
                        MessageBox.Show("Логин уже занят");
                        return;
                    }

                    // сохранение нового пользователя
                    var noviyUser = new Users
                    {
                        Name = regFio.Text,
                        Login = regLogin.Text,
                        Password = regParol.Password,
                        Phone = regTelefon.Text,
                        Address = regAdres.Text
                    };

                    db.Users.Add(noviyUser);
                    db.SaveChanges();

                    OtkrytGlavnoe(noviyUser);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при сохранении в базу данных");
            }
        }

    }
}
