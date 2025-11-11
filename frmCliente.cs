using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoCrudVarejo
{
    public partial class frmCliente : Form
    {
        public frmCliente()
        {
            InitializeComponent();
        }

        private void frmCliente_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        string TABELA = "tblCliente";
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();

            string inserir;

            if(!string.IsNullOrEmpty(txtNome.Text))
            {
                cliente.SetNome(txtNome.Text);
                cliente.SetTelefone(txtTelefone.Text);
                cliente.SetSexo(cmbSexo.Text);

                inserir = $"INSERT INTO {TABELA} VALUES(NULL, '{cliente.GetNome()}', '{cliente.GetTelefone()}', '{cliente.GetSexo()}'";
            }

        }
    }
}
