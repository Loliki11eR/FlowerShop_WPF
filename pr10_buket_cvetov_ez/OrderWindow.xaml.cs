using pr10_buket_cvetov_ez.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace pr10_buket_cvetov_ez
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        private List<ElementKorziny> tovary;
        public OrderWindow(List<ElementKorziny> spisokKorziny)
        {
            InitializeComponent();
            tovary = spisokKorziny;

            // подстановка данных пользователя
            if (App.tekushiyUser != null)
            {
                poleFio.Text = App.tekushiyUser.Name;
                poleTelefon.Text = App.tekushiyUser.Phone?.Replace("7 (", "+7 ").Replace(")", "");
                poleAdres.Text = App.tekushiyUser.Address?.Replace("дом ", "д. ").Replace("квартира ", "кв. ");
            }
        }

             private void Sohranit_Click(object sender, RoutedEventArgs e)
        {
            // проверка телефона
            if (!Regex.IsMatch(poleTelefon.Text, @"^\+7 \d{3} \d{3}-\d{2}-\d{2}$"))
            {
                MessageBox.Show("Телефон должен соответствовать шаблону: +7 XXX XXX-XX-XX");
                return;
            }

            // выбор шаблона адреса
            string shablon = flagNetKvartiry.IsChecked == true
                ? @"^ул\.\s*[А-Яа-яЁё0-9\s\.-]+,\s*д\.\s*\d+[А-Яа-я]?$"
                : @"^ул\.\s*[А-Яа-яЁё0-9\s\.-]+,\s*д\.\s*\d+[А-Яа-я]?,\s*кв\.\s*\d+$";

            // проверка адреса
            if (!Regex.IsMatch(poleAdres.Text, shablon))
            {
                MessageBox.Show("Адрес не соответствует шаблону");
                return;
            }

            using (var db = new db_buket_cvetov_ezContext())
            {
                // запись заказа в базу
                var zakaz = new Orders
                {
                    User = App.tekushiyUser.Id,
                    DeliveryTime = poleVremya.Text,
                    DeliveryAddress = poleAdres.Text,
                    Cost = tovary.Sum(x => x.Summa)
                };

                db.Orders.Add(zakaz);
                db.SaveChanges();

                // запись букетов в состав заказа
                foreach (var element in tovary)
                {
                    for (int i = 0; i < element.Kolichestvo; i++)
                    {
                        db.OrderItems.Add(new OrderItems
                        {
                            Order = zakaz.Id,
                            Bouquet = element.Buket.Id
                        });
                    }
                }
                db.SaveChanges();
            }

            MessageBox.Show("Заказ оформлен");
            DialogResult = true;
            Close();
        }
    }
}