using System.Xml.Linq;
using static COMP1115FinalTriumbariCosimo.frmWeapon;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace COMP1115FinalTriumbariCosimo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblAccessCode_Click(object sender, EventArgs e)
        {

        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            // Checks if the access code is correct
            if (txtEnter.Text == "Finals2026")
            {
                // Opens the Weapons form
                frmWeapon WeaponForm = new frmWeapon();
                WeaponForm.Show();
                // Hides Form1
                this.Hide();
            }
            else
            {
                // Displays an error message if the code is incorrect
                MessageBox.Show("Invalid access code!");
            }
        }

        private void txtEnter_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Step 5 triggering weapons save from form 1
            
        }
    }
}
