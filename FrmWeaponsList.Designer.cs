namespace COMP1115FinalTriumbariCosimo
{
    partial class FrmWeaponsList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listView1 = new ListView();
            ColumnName = new ColumnHeader();
            ColumnType = new ColumnHeader();
            ColumnDamage = new ColumnHeader();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { ColumnName, ColumnType, ColumnDamage });
            listView1.Location = new Point(235, 12);
            listView1.Name = "listView1";
            listView1.Size = new Size(308, 311);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // ColumnName
            // 
            ColumnName.Text = "Name";
            ColumnName.Width = 70;
            // 
            // ColumnType
            // 
            ColumnType.Text = "Type";
            ColumnType.TextAlign = HorizontalAlignment.Center;
            ColumnType.Width = 110;
            // 
            // ColumnDamage
            // 
            ColumnDamage.Text = "Damage";
            ColumnDamage.TextAlign = HorizontalAlignment.Right;
            ColumnDamage.Width = 100;
            // 
            // FrmWeaponsList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listView1);
            Name = "FrmWeaponsList";
            Text = "FrmWeaponsList";
            ResumeLayout(false);
        }

        #endregion

        private ListView listView1;
        private ColumnHeader ColumnName;
        private ColumnHeader ColumnType;
        private ColumnHeader ColumnDamage;
    }
}