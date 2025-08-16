using ExcelDataReader;
using Microsoft.Win32;
using SpreadsheetLight;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ImportarExcel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        
        public ObservableCollection<string> NivelesValidos { get; set; }
        public ObservableCollection<Plano> Planos { get; set; } = new();
        

        // Lista para almacenar todos los planos importados
        public List<Plano> todosLosPlanos = new List<Plano>();

        public MainWindow()
        {
            InitializeComponent();

            NivelesValidos = new ObservableCollection<string>(Plano.nivelesValidos);


            this.DataContext = this;
        }

        

        private void ChkMostrarPrimeraFila_Checked(object sender, RoutedEventArgs e)
        {
            MostrarPlanos();
        }

        private void ChkMostrarPrimeraFila_Unchecked(object sender, RoutedEventArgs e)
        {
            MostrarPlanos();
        }

        

        // Método para manejar el evento Click del botón "Importar Excel"  
        public void BtnImportarExcel_Click(object sender, RoutedEventArgs e)
        {
            // Limpiar la lista de planos antes de importar nuevos datos
            todosLosPlanos.Clear();
            // Crear una instancia de OpenFileDialog para seleccionar el archivo de Excel
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Excel File |*.xls;*.xlsx;*.xlsm";
            openFileDialog.Title = "Seleccionar archivo de Excel";


            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    SLDocument s1 = new SLDocument(openFileDialog.FileName);

                    int iRow = 1;

                    List<Plano> planos = new List<Plano>();

                    while (!string.IsNullOrEmpty(s1.GetCellValueAsString(iRow, 1)))
                    {

                        string nivel = s1.GetCellValueAsString(iRow, 3)?.Trim() ?? string.Empty;

                        Plano plano = new Plano
                        {
                            NumeroPlano = s1.GetCellValueAsString(iRow, 1),
                            NombrePlano = s1.GetCellValueAsString(iRow, 2),
                            NivelVista = nivel,
                            CajaSeccion = s1.GetCellValueAsString(iRow, 4),
                            EscalaVista = s1.GetCellValueAsString(iRow, 5),
                            NivelIncorrecto = !Plano.nivelesValidos.Contains(nivel)

                        };
                        // Validar el nivel de vista

                        todosLosPlanos.Add(plano);
                        iRow++;
                    }
                    // Mostrar todos los planos en el DataGrid

                    MostrarPlanos();

                    
                }
                catch (IOException)
                {
                    MessageBox.Show("El archivo está abierto en otro programa. Por favor, ciérrelo e intente de nuevo.", "Archivo en uso", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al importar el archivo: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            
        }

        private void MostrarPlanos()
        {
            if (dgPlanos == null)
                return;

            Planos.Clear();
            var lista = chkMostrarPrimeraFila.IsChecked == true ? todosLosPlanos : todosLosPlanos.Skip(1).ToList();
            foreach (var plano in lista)
                Planos.Add(plano);

            txtCantidadPlanos.Text = $"Cantidad de Planos: {Planos.Count}";
        }

       


    }
}