using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace ImportarExcel
{    

    public class Plano : INotifyPropertyChanged
    {
        public static readonly List<string> nivelesValidos = new() { "Nivel 1", "Nivel 2", "Nivel 3" };

        public static readonly List<string> cajasValidos = new() { "ZONA 1", "ZONA 2", "General" };
        

        // Propiedades requeridas para evitar CS8618
        public required string NumeroPlano { get; set; }
        public required string NombrePlano { get; set; }

        private string _cajaSeccion = string.Empty;
        public required string CajaSeccion
        {
            get => _cajaSeccion;
            set
            {                

                if (_cajaSeccion != value)
                {
                    if (null == value) _cajaSeccion = "Ninguno"; // Asegura que nunca sea nulo y asigna ninguno
                    else
                    {
                        _cajaSeccion = value;
                        NivelIncorrecto = !nivelesValidos.Contains(_cajaSeccion);
                        OnPropertyChanged(nameof(CajaSeccion));
                        OnPropertyChanged(nameof(CajaIncorrecto));
                    }
                }
            }
        }
        public required string EscalaVista { get; set; }

        private string _nivelVista = string.Empty;
        public string NivelVista
        {
            get => _nivelVista;
            set
            {
                if (_nivelVista != value)
                {
                    _nivelVista = value;
                    NivelIncorrecto = !nivelesValidos.Contains(_nivelVista);
                    OnPropertyChanged(nameof(NivelVista));
                    OnPropertyChanged(nameof(NivelIncorrecto));
                }
            }
        }

        private bool _nivelIncorrecto;
        public bool NivelIncorrecto
        {
            get => _nivelIncorrecto;
            set
            {
                if (_nivelIncorrecto != value)
                {
                    _nivelIncorrecto = value;
                    OnPropertyChanged(nameof(NivelIncorrecto));
                }
            }
        }

        private bool _cajaIncorrecto;
        public bool CajaIncorrecto
        {
            get => _cajaIncorrecto;
            set
            {
                if (_cajaIncorrecto != value)
                {
                    _cajaIncorrecto = value;
                    OnPropertyChanged(nameof(CajaIncorrecto));
                }
            }
        }

        public static List<string> get_NivelesValidos()
        {
            return nivelesValidos;
        }

        public static List<string> get_CajasValidos()
        {
            return cajasValidos;
        }

        // Corrige la nulabilidad del evento
        public event PropertyChangedEventHandler? PropertyChanged;
        // Notifica a la interfaz de usuario que el valor de una propiedad ha cambiado.
        // Esto permite que los controles enlazados (binding) se actualicen automáticamente.
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}
