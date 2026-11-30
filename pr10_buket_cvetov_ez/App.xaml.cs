using pr10_buket_cvetov_ez.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;

namespace pr10_buket_cvetov_ez
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Users tekushiyUser;

        // общая проверка фио, телефона и адреса
        public static bool ProveritDannye(string fio, string telefon, string adres, bool netKvartiry)
        {
            if (string.IsNullOrWhiteSpace(fio))
            {
                MessageBox.Show("Введите ФИО");
                return false;
            }

            // проверка телефона по шаблону
            if (!Regex.IsMatch(telefon ?? "", @"^\+7 \d{3} \d{3}-\d{2}-\d{2}$"))
            {
                MessageBox.Show("Телефон должен быть по шаблону: +7 XXX XXX-XX-XX");
                return false;
            }

            // выбор шаблона адреса
            string shablon = netKvartiry
                ? @"^ул\.\s*[А-Яа-яЁё0-9\s\.-]+,\s*д\.\s*\d+[А-Яа-я]?$"
                : @"^ул\.\s*[А-Яа-яЁё0-9\s\.-]+,\s*д\.\s*\d+[А-Яа-я]?,\s*кв\.\s*\d+$";

            // проверка адреса по шаблону
            if (!Regex.IsMatch(adres ?? "", shablon))
            {
                MessageBox.Show("Адрес должен быть по шаблону: ул. [улица], д. [дом], кв. [квартира]");
                return false;
            }

            return true;
        }
    }
}
