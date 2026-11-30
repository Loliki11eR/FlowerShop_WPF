using pr10_buket_cvetov_ez.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace pr10_buket_cvetov_ez
{
    /// <summary>
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        public ObservableCollection<ElementKorziny> korzina = new ObservableCollection<ElementKorziny>();

        public CatalogWindow()
        {
            InitializeComponent();
            spisokKorzina.ItemsSource = korzina;

            // загрузка каталога
            using (var db = new db_buket_cvetov_ezContext())
            {
                spisokKatalog.ItemsSource = db.Bouquets.ToList();
            }
        }

        // пересчет общей суммы
        private void PoschitatItogo()
        {
            decimal itogo = korzina.Sum(x => x.Summa);
            itogoText.Text = $"Итого: {itogo} руб.";
        }

        private void Katalog_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (spisokKatalog.SelectedItem is Bouquets buket)
            {
                // добавление в корзину
                var element = korzina.FirstOrDefault(x => x.Buket.Id == buket.Id);
                if (element != null)
                {
                    element.Kolichestvo++;
                }
                else
                {
                    korzina.Add(new ElementKorziny { Buket = buket, Kolichestvo = 1 });
                }
                PoschitatItogo();
            }
        }

        private void Udalit_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is ElementKorziny element)
            {
                // удаление из корзины
                if (element.Kolichestvo > 1)
                    element.Kolichestvo--;
                else
                    korzina.Remove(element);

                PoschitatItogo();
            }
        }

        private void Zakaz_Click(object sender, RoutedEventArgs e)
        {
            if (korzina.Count == 0)
            {
                MessageBox.Show("Корзина пуста");
                return;
            }

            // переход к оформлению заказа
            var oknoZakaza = new OrderWindow(korzina.ToList());
            if (oknoZakaza.ShowDialog() == true)
            {
                korzina.Clear();
                PoschitatItogo();
            }
        }
    }
}
