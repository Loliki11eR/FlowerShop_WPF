using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr10_buket_cvetov_ez.Models
{
    public partial class Bouquets
    {
        // путь к картинке
        public string ImagePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", Img);
    }

    public class ElementKorziny : INotifyPropertyChanged
    {
        public Bouquets Buket { get; set; }

        private int kolichestvo;
        public int Kolichestvo
        {
            get => kolichestvo;
            set
            {
                kolichestvo = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Kolichestvo"));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Summa"));
            }
        }

        public decimal Summa => Buket.Price * Kolichestvo;

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
