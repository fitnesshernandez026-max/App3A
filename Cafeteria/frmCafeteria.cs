using Calificaciones.Cafeteria;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace App3A.Cafeteria
{
    public partial class frmCafeteria : Form
    {
        private List<Bebida> bebidas;

        public frmCafeteria()
        {
            InitializeComponent();
            bebidas = new List<Bebida>();

           
            cmbTamano.Items.Add("Chico");
            cmbTamano.Items.Add("Mediano");
            cmbTamano.Items.Add("Grande");

            cmbTipoAlcohol.Items.Add("Cerveza");
            cmbTipoAlcohol.Items.Add("Vino");
            cmbTipoAlcohol.Items.Add("Destilado");
            cmbTipoAlcohol.Items.Add("Coctel");
            cmbTipoAlcohol.Items.Add("Otro");

            
            lblPorcentajeAlcohol.Visible = false;  
            txtPorcentajeAlcohol.Visible = false;  
            txtporcentajeAlcohol.Visible = false;        
            cmbTipoAlcohol.Visible = false;        
        }

        
        private void rdbCaliente_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCaliente.Checked)
            {
                lblExtra.Text = "Temperatura";


                lblPorcentajeAlcohol.Visible = false;
                txtPorcentajeAlcohol.Visible = false;
                txtporcentajeAlcohol.Visible = false;
                cmbTipoAlcohol.Visible = false;
            }
        }

        
        private void rdbFrio_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbFrio.Checked)
            {
                lblExtra.Text = "Hielos";

                lblPorcentajeAlcohol.Visible = false;
                txtPorcentajeAlcohol.Visible = false;
                txtporcentajeAlcohol.Visible = false;
                cmbTipoAlcohol.Visible = false;
            }
        }

        /
        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox.Checked)
            {
                lblExtra.Text = "% Alcohol";

                
                lblPorcentajeAlcohol.Visible = true;
                txtPorcentajeAlcohol.Visible = true;
                txtporcentajeAlcohol.Visible = true;
                cmbTipoAlcohol.Visible = true;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            
                string nombre = txtNombre.Text.Trim();
                string tamano = cmbTamano.Text.Trim();
                float precio = float.Parse(txtPrecio.Text.Trim());
                int datoExtra = int.Parse(txtExtra.Text.Trim());


                if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(tamano))
                {
                    MessageBox.Show("Llena todos los campos obligatorios");
                    return;
                }

                Bebida nuevaBebida = null;
                string textoLista = "";

                
                if (rdbCaliente.Checked)
                {
                    nuevaBebida = new BebidaCaliente(nombre, tamano, precio, datoExtra);
                    textoLista = ((BebidaCaliente)nuevaBebida).Mensaje();
                }
                else if (rdbFrio.Checked)
                {
                    nuevaBebida = new BebidaFria(nombre, tamano, precio, datoExtra);
                    textoLista = ((BebidaFria)nuevaBebida).Mensaje();
                }
                else if (CheckBox.Checked)
                {
                    
                    int porcentaje = int.Parse(txtPorcentajeAlcohol.Text.Trim());
                    string tipo = cmbTipoAlcohol.Text;

                    if (string.IsNullOrEmpty(tipo))
                    {
                        MessageBox.Show("Selecciona el Tipo de Alcohol");
                        return;
                    }


                    nuevaBebida = new BebidaAlcoholica(nombre, tamano, precio, porcentaje, tipo);
                    textoLista = ((BebidaAlcoholica)nuevaBebida).Mensaje();
                }
                else
                {
                    MessageBox.Show("Selecciona un tipo de bebida");
                    return;
                }


                bebidas.Add(nuevaBebida);
                lsbBebidas.Items.Add(textoLista);
                lblContador.Text = bebidas.Count + " Bebidas Registradas";

                LimpiarCampos();
            }
            catch
            {
                MessageBox.Show("Error: Ingresa valores numéricos válidos");
            }
        }


        private void lsbBebidas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsbBebidas.SelectedIndex >= 0)
            {
                lblDescripcion.Text = bebidas[lsbBebidas.SelectedIndex].Preparar();
            }
        }

        
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtExtra.Clear();
            txtPorcentajeAlcohol.Clear();
            cmbTamano.SelectedIndex = -1;
            cmbTipoAlcohol.SelectedIndex = -1;
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void groupBox3_Enter(object sender, EventArgs e) { }
        private void rdbBebidaAlcoholica_CheckedChanged(object sender, EventArgs e) { }

        private void gbDatosBebida_Enter(object sender, EventArgs e)
        {

        }

        private void frmCafeteria_Load(object sender, EventArgs e)
        {

        }

        private void rdbCalientes_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gbRegistradas_Enter(object sender, EventArgs e)
        {

        }
    }
}