using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ariza.MenuPrincipal;

namespace Ariza.CalculoInsumos
{
    public partial class FrmCalculoInsumos : Form
    {
        public FrmCalculoInsumos()
        {
            InitializeComponent();
        }

        private void btnMenuPrincipal_Click(object sender, EventArgs e)
        {
            // Si se abrió como ventana de diálogo.
            if (Modal)
            {
                Close();
                return;
            }

            // Buscar el menú principal existente.
            FrmMenuPrincipal menu = Application.OpenForms
                .OfType<FrmMenuPrincipal>()
                .FirstOrDefault();

            if (menu != null)
            {
                menu.Show();
                menu.Activate();
            }
            else
            {
                menu = new FrmMenuPrincipal();
                menu.Show();
            }

            // Cerrar el módulo de cálculo de insumos.
            Close();
        }
    }
}