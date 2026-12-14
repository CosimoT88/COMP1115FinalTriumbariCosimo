namespace COMP1115FinalTriumbariCosimo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblEnterAcessCode = new Label();
            lblAccessCode = new Label();
            txtEnter = new TextBox();
            btnEnter = new Button();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblEnterAcessCode
            // 
            lblEnterAcessCode.AutoSize = true;
            lblEnterAcessCode.Location = new Point(205, 150);
            lblEnterAcessCode.Name = "lblEnterAcessCode";
            lblEnterAcessCode.Size = new Size(158, 20);
            lblEnterAcessCode.TabIndex = 0;
            lblEnterAcessCode.Text = "Enter you access code ";
            // 
            // lblAccessCode
            // 
            lblAccessCode.AutoSize = true;
            lblAccessCode.Location = new Point(491, 150);
            lblAccessCode.Name = "lblAccessCode";
            lblAccessCode.Size = new Size(88, 20);
            lblAccessCode.TabIndex = 1;
            lblAccessCode.Text = "AccessCode";
            lblAccessCode.Click += lblAccessCode_Click;
            // 
            // txtEnter
            // 
            txtEnter.Location = new Point(477, 221);
            txtEnter.Name = "txtEnter";
            txtEnter.Size = new Size(125, 27);
            txtEnter.TabIndex = 2;
            txtEnter.TextChanged += txtEnter_TextChanged;
            // 
            // btnEnter
            // 
            btnEnter.Location = new Point(222, 221);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(94, 29);
            btnEnter.TabIndex = 3;
            btnEnter.Text = "Enter";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Click += btnEnter_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(467, 306);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(165, 88);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSave);
            Controls.Add(btnEnter);
            Controls.Add(txtEnter);
            Controls.Add(lblAccessCode);
            Controls.Add(lblEnterAcessCode);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEnterAcessCode;
        private Label lblAccessCode;
        private TextBox txtEnter;
        private Button btnEnter;
        private Button btnSave;
    }
}
