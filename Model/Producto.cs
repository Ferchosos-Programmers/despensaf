using Microsoft.Maui.Graphics;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic; // ← NECESARIO

namespace despensaf.Model
{
    public class Producto : INotifyPropertyChanged
    {
        private int id;
        private string nombre;
        private string categoria;
        private decimal precio;
        private int cantidad;
        private DateTime fechaCaducidad;

        public int Id
        {
            get => id;
            set => SetProperty(ref id, value);
        }

        public string Nombre
        {
            get => nombre;
            set => SetProperty(ref nombre, value);
        }

        public string Categoria
        {
            get => categoria;
            set => SetProperty(ref categoria, value);
        }

        public decimal Precio
        {
            get => precio;
            set => SetProperty(ref precio, value);
        }

        public int Cantidad
        {
            get => cantidad;
            set => SetProperty(ref cantidad, value);
        }

        public DateTime FechaCaducidad
        {
            get => fechaCaducidad;
            set
            {
                if (SetProperty(ref fechaCaducidad, value))
                {
                    OnPropertyChanged(nameof(EstadoNumero));
                    OnPropertyChanged(nameof(EstadoTexto));
                    OnPropertyChanged(nameof(EstadoColor));
                    OnPropertyChanged(nameof(EstadoSlider));
                }
            }
        }

        public int EstadoNumero
        {
            get
            {
                DateTime hoy = DateTime.Today;

                if (FechaCaducidad.Date < hoy)
                    return 2;

                if ((FechaCaducidad.Date - hoy).TotalDays <= 5)
                    return 1;

                return 0;
            }
        }

        public string EstadoTexto =>
            EstadoNumero switch
            {
                0 => "Recién ingresado",
                1 => "Por vencer",
                2 => "Vencido",
                _ => "Desconocido"
            };

        public Color EstadoColor =>
            EstadoNumero switch
            {
                0 => Colors.Green,
                1 => Colors.Gold,
                2 => Colors.Red,
                _ => Colors.Gray
            };

        public double EstadoSlider => EstadoNumero;

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(storage, value))
                return false;

            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
