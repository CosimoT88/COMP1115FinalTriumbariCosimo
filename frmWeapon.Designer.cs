namespace COMP1115FinalTriumbariCosimo
{
    partial class frmWeapon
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
            label1 = new Label();
            label2 = new Label();
            lblDamage = new Label();
            txtName = new TextBox();
            txtType = new TextBox();
            txtDamage = new TextBox();
            label3 = new Label();
            btnSave = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 30F);
            label1.Location = new Point(136, 154);
            label1.Name = "label1";
            label1.Size = new Size(174, 67);
            label1.TabIndex = 0;
            label1.Text = "Name ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 30F);
            label2.Location = new Point(136, 237);
            label2.Name = "label2";
            label2.Size = new Size(131, 67);
            label2.TabIndex = 1;
            label2.Text = "Type";
            // 
            // lblDamage
            // 
            lblDamage.AutoSize = true;
            lblDamage.Font = new Font("Segoe UI", 30F);
            lblDamage.Location = new Point(136, 344);
            lblDamage.Name = "lblDamage";
            lblDamage.Size = new Size(187, 67);
            lblDamage.TabIndex = 2;
            lblDamage.Text = "Damge";
            lblDamage.Click += label3_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(316, 189);
            txtName.Name = "txtName";
            txtName.Size = new Size(233, 27);
            txtName.TabIndex = 3;
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // txtType
            // 
            txtType.Location = new Point(316, 277);
            txtType.Name = "txtType";
            txtType.Size = new Size(233, 27);
            txtType.TabIndex = 4;
            txtType.TextChanged += textBox1_TextChanged_1;
            // 
            // txtDamage
            // 
            txtDamage.Location = new Point(329, 365);
            txtDamage.Name = "txtDamage";
            txtDamage.Size = new Size(220, 27);
            txtDamage.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 40F);
            label3.Location = new Point(122, 37);
            label3.Name = "label3";
            label3.Size = new Size(604, 89);
            label3.TabIndex = 6;
            label3.Text = "Save your weapons";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(611, 323);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(165, 88);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // frmWeapon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSave);
            Controls.Add(label3);
            Controls.Add(txtDamage);
            Controls.Add(txtType);
            Controls.Add(txtName);
            Controls.Add(lblDamage);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmWeapon";
            Text = "frmWeapon";
            Load += frmWeapon_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblDamage;
        private TextBox txtName;
        private TextBox txtType;
        private TextBox txtDamage;
        private Label label3;
        private Button btnSave;
    }
}