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
            // Step 1: Validate the 3 inputs
            if (txtName.Text == "" || txtType.Text == "" || txtDamage.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                // Step 2: Create a new Weapon object
                Weapon weapons = new Weapon();

                // Step 3: Populate the 3 properties
                weapons.Name = txtName.Text;
                weapons.Type = txtType.Text;
                weapons.Damage = Convert.ToInt32(txtDamage.Text);

                // Step 4: Call the Save method
                weapons.Save();

                // Step 5: Show confirmation
                MessageBox.Show("Weapon saved successfully!");

                // Step 6: Clear the inputs
                txtName.Clear();
                txtType.Clear();
                txtDamage.Clear();
            }
            catch (Exception ex)
            {
                // Handle errors
                MessageBox.Show("Error saving weapon: " + ex.Message);
            }
        }
    }
}
