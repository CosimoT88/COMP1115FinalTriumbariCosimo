using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace COMP1115FinalTriumbariCosimo
{
    public partial class frmWeapon : Form
    {
        public frmWeapon()
        {
            InitializeComponent();
        }

        private void frmWeapon_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
        public class Weapon
        {
            // Properties from the weapon class
            public string Name { get; set; }
            public string Type { get; set; }
            public int Damage { get; set; }

            // Constructor that allows to handle the 3 parameters
            public Weapon(string name, string type, int damage)
            {
                Name = name;
                Type = type;
                Damage = damage;
            }

            // Save method
            public void Save()
            {
                string weaponInfo = Name + "," + Type + "," + Damage;

                File.AppendAllText("weapons.txt", weaponInfo + Environment.NewLine);
                //Expanding on the save method for 

            }


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Step 1: Validate the 3 inputs
            if (txtName.Text == "" || txtType.Text == "" || txtDamage.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {

                //Note I am going to commit this but I could not get  it to work 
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
