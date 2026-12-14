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
    }
}
