
using Ejercicio_14_WPF;
using HolaMundoWPF;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Ejercicio_14_WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Db.Inicializar();

            CargarPrendas();
        }

        private void CargarPrendas()
        {
            lstPrendas.ItemsSource = PrendaDb.ObtenerTodos();
        }

        private string ObtenerSeleccion(ComboBox combo)
        {
            if (combo.SelectedItem == null)
            {
                return "";
            }

            ComboBoxItem item = (ComboBoxItem)combo.SelectedItem;

            return item.Content.ToString();
        }

        private void SeleccionarCombo(ComboBox combo, string valor)
        {
            combo.SelectedIndex = -1;

            foreach (ComboBoxItem item in combo.Items)
            {
                if (item.Content.ToString() == valor)
                {
                    combo.SelectedItem = item;
                    break;
                }
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Introduce el nombre de la prenda.");
                txtNombre.Focus();
                return;
            }

            if (cmbTipo.SelectedItem == null)
            {
                MessageBox.Show("Selecciona el tipo de prenda.");
                return;
            }

            Prenda prenda = new Prenda
            {
                Nombre = txtNombre.Text.Trim(),
                TipoPrenda = ObtenerSeleccion(cmbTipo),
                Color = txtColor.Text.Trim(),
                Temporada = ObtenerSeleccion(cmbTemporada),
                Estilo = ObtenerSeleccion(cmbEstilo),
                Descripcion = txtDescripcion.Text.Trim(),
                Icono = ObtenerSeleccion(cmbIcono)
            };

            if (lstPrendas.SelectedItem != null)
            {
                Prenda seleccionada = (Prenda)lstPrendas.SelectedItem;

                prenda.Id = seleccionada.Id;

                PrendaDb.Actualizar(prenda);

                MessageBox.Show("Prenda modificada correctamente.");
            }
            else
            {
                PrendaDb.Insertar(prenda);

                MessageBox.Show("Prenda añadida correctamente.");
            }

            CargarPrendas();

            LimpiarFormulario();
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (lstPrendas.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una prenda.");
                return;
            }

            Prenda seleccionada = (Prenda)lstPrendas.SelectedItem;

            MessageBoxResult resultado = MessageBox.Show(
                "¿Seguro que quieres eliminar esta prenda?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                PrendaDb.Eliminar(seleccionada.Id);

                MessageBox.Show("Prenda eliminada correctamente.");

                CargarPrendas();

                LimpiarFormulario();
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            lstPrendas.SelectedItem = null;

            txtNombre.Clear();
            txtColor.Clear();
            txtDescripcion.Clear();

            cmbTipo.SelectedIndex = -1;
            cmbTemporada.SelectedIndex = -1;
            cmbEstilo.SelectedIndex = -1;
            cmbIcono.SelectedIndex = -1;

            btnGuardar.Content = "Añadir prenda";
            btnEliminar.IsEnabled = false;
        }

        private void lstPrendas_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (lstPrendas.SelectedItem == null)
            {
                return;
            }

            Prenda seleccionada = (Prenda)lstPrendas.SelectedItem;

            txtNombre.Text = seleccionada.Nombre;
            txtColor.Text = seleccionada.Color;
            txtDescripcion.Text = seleccionada.Descripcion;

            SeleccionarCombo(cmbTipo, seleccionada.TipoPrenda);
            SeleccionarCombo(cmbTemporada, seleccionada.Temporada);
            SeleccionarCombo(cmbEstilo, seleccionada.Estilo);
            SeleccionarCombo(cmbIcono, seleccionada.Icono);

            btnGuardar.Content = "Guardar cambios";
            btnEliminar.IsEnabled = true;
        }
    }
}
