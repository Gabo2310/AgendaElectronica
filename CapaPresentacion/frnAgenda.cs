using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bunifu.Framework.UI;
using CapaDatos;
using CapaEntidad;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class frnAgenda: Form
    {
        private string IdAgend;
        private bool Editarse = false;

        E_Agenda objEntidad = new E_Agenda();
        N_Agenda objNegocio = new N_Agenda();

        public frnAgenda()
        {
            InitializeComponent();
            this.Size = new Size(910, 560);

        }

        private void cerrarForm_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frnAgenda_Load(object sender, EventArgs e)
        {
            mostrarBuscarTabla("");
            accionesTabla();
        }

        public void mostrarBuscarTabla(string buscar)
        {
            N_Agenda objNegocio = new N_Agenda();
            tablaAgenda.DataSource = objNegocio.ListarAgenda(buscar);
        }

        public void accionesTabla()
        {
            tablaAgenda.Columns[0].Visible = false;
            tablaAgenda.Columns[1].Width = 62;
            tablaAgenda.Columns[2].Width = 78;
            tablaAgenda.Columns[3].Width = 94;
            tablaAgenda.Columns[4].Width = 142;
            tablaAgenda.Columns[5].Width = 122;


            tablaAgenda.ClearSelection();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            mostrarBuscarTabla(txtBuscar.Text);
        }

        private void limpiarCaja()
        {
            Editarse = false;
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtDireccion.Text = "";
            txtTelefono.Text = "";
            txtNombre.Focus();
        }

        //Botones

        //Nuevo
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiarCaja();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (tablaAgenda.SelectedRows.Count > 0)
            {
                Editarse = true;
                IdAgend = tablaAgenda.CurrentRow.Cells[0].Value.ToString();
                txtNombre.Text = tablaAgenda.CurrentRow.Cells[2].Value.ToString();
                txtApellido.Text = tablaAgenda.CurrentRow.Cells[3].Value.ToString();
                txtDireccion.Text = tablaAgenda.CurrentRow.Cells[4].Value.ToString();
                txtTelefono.Text = tablaAgenda.CurrentRow.Cells[5].Value.ToString();
                
                if (tablaAgenda.CurrentRow.Cells[6].Value is DateTime)
                {
                    dtpFechaCita.Value = (DateTime)tablaAgenda.CurrentRow.Cells[6].Value;
                }
            }
            else
            {
                MessageBox.Show("Seleccione la fila a editar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Guardado en general
        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtApellido.Text) ||
            string.IsNullOrWhiteSpace(txtDireccion.Text) ||
            string.IsNullOrWhiteSpace(txtTelefono.Text) ||
            dtpFechaCita.Value == default(DateTime))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // No continúa si hay campos vacíos
            }
            //Guardado al editar
            if (Editarse == true)
            {
                DialogResult resultadoEditar = MessageBox.Show("¿Desea editar este registro?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultadoEditar == DialogResult.Yes)
                {
                    try
                    {
                        objEntidad.ID_Agen = Convert.ToInt32(IdAgend);
                        objEntidad.nombre = txtNombre.Text.ToUpper();
                        objEntidad.apellido = txtApellido.Text.ToUpper();
                        objEntidad.direccion = txtDireccion.Text.ToUpper();
                        objEntidad.telefono = txtTelefono.Text.ToUpper();
                        objEntidad.fechCita = dtpFechaCita.Value;

                        objNegocio.EditandoAgenda(objEntidad);

                        MessageBox.Show("El registro ha sido editado ", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        mostrarBuscarTabla("");
                        limpiarCaja();
                        Editarse = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo editar el registro" + ex);
                    }
                }
                return;

            }

            DialogResult resultadoGuadar = MessageBox.Show("¿Desea guardar este registro?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultadoGuadar == DialogResult.Yes)
            {
                //Insertar para guardar
                if (Editarse == false)
                {
                    try
                    {
                        objEntidad.nombre = txtNombre.Text.ToUpper();
                        objEntidad.apellido = txtApellido.Text.ToUpper();
                        objEntidad.direccion = txtDireccion.Text.ToUpper();
                        objEntidad.telefono = txtTelefono.Text.ToUpper();
                        objEntidad.fechCita = dtpFechaCita.Value;

                        objNegocio.InsertandoAgenda(objEntidad);

                        MessageBox.Show("El registro ha sido guardado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        mostrarBuscarTabla("");
                        limpiarCaja();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se puedo guardar el registro" + ex);
                    }
                }
            }
        }

        //Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (tablaAgenda.SelectedRows.Count > 0)
            {
                DialogResult resultadoGuadar = MessageBox.Show("¿Desea eliminar este registro?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultadoGuadar == DialogResult.Yes)
                {
                    objEntidad.ID_Agen = Convert.ToInt32(tablaAgenda.CurrentRow.Cells[0].Value.ToString());
                    objNegocio.EliminandoAgenda(objEntidad);

                    MessageBox.Show("Se elimino el registro", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    mostrarBuscarTabla("");
                }
            }
            else
            {
                MessageBox.Show("Selecciona la fila a eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}