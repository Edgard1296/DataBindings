
using System.ComponentModel;

namespace DataBindings.ObjetoDeDatos.Models
{
    public class Contador : INotifyPropertyChanged
    {
        private int _conteo;

        public int Conteo
        {
            get => _conteo;
            set
            {
                if (value != _conteo)
                {
                    _conteo = value;
                    OnPropertyChanged(nameof(Conteo));
                }
            }
        }
        public Contador(int conteoInicial = 0) 
        { 
            Conteo = conteoInicial;
        }

        public void Contar()
        {
            Conteo++;
        }

        public void Reiniciar()
        {
            Conteo = 0;
        }

        private void OnPropertyChanged(string propertyName)
        {
            //if (PropertyChanged != null)
            //{
            //    PropertyChanged(
            //        this, 
            //        new PropertyChangedEventArgs(propertyName));
            //}
            PropertyChanged?, Invoke(
                this
                new PropertyChangedEvenArgs(propertyName)
                );
        }

            
    }
}
