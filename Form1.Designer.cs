namespace Gyakorlo_12_10
{
    partial class FrmPocketMoney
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            nudBudget = new NumericUpDown();
            nudAmount = new NumericUpDown();
            txtName = new TextBox();
            cmbCategory = new ComboBox();
            btnAdd = new Button();
            lbxExpenses = new ListBox();
            lblCount = new Label();
            lblSpent = new Label();
            lblRemaining = new Label();
            lblFood = new Label();
            btnNewWeek = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)nudBudget).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAmount).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "Heti keret (Ft):";
            // 
            // label2
            // 
            label2.Location = new Point(12, 48);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 1;
            label2.Text = "Megnevezés:";
            // 
            // label3
            // 
            label3.Location = new Point(12, 84);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 2;
            label3.Text = "Összeg (Ft):";
            // 
            // label4
            // 
            label4.Location = new Point(12, 117);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 3;
            label4.Text = "Kategória:";
            // 
            // nudBudget
            // 
            nudBudget.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            nudBudget.Location = new Point(105, 7);
            nudBudget.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudBudget.Name = "nudBudget";
            nudBudget.Size = new Size(104, 23);
            nudBudget.TabIndex = 4;
            nudBudget.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // nudAmount
            // 
            nudAmount.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nudAmount.Location = new Point(105, 82);
            nudAmount.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            nudAmount.Name = "nudAmount";
            nudAmount.Size = new Size(104, 23);
            nudAmount.TabIndex = 5;
            nudAmount.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // txtName
            // 
            txtName.Location = new Point(105, 45);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Mire költöttél?";
            txtName.Size = new Size(224, 23);
            txtName.TabIndex = 6;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "étel", "közlekedés", "szórakozás", "egyéb" });
            cmbCategory.Location = new Point(105, 117);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(128, 23);
            cmbCategory.TabIndex = 7;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(266, 84);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(92, 56);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Rögzítés";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lbxExpenses
            // 
            lbxExpenses.Font = new Font("Segoe UI", 9F);
            lbxExpenses.FormattingEnabled = true;
            lbxExpenses.Location = new Point(42, 162);
            lbxExpenses.Name = "lbxExpenses";
            lbxExpenses.Size = new Size(298, 139);
            lbxExpenses.TabIndex = 9;
            // 
            // lblCount
            // 
            lblCount.BackColor = Color.LightCyan;
            lblCount.Location = new Point(12, 330);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(132, 23);
            lblCount.TabIndex = 10;
            lblCount.Text = "Kiadások száma: 0";
            // 
            // lblSpent
            // 
            lblSpent.BackColor = Color.LightCyan;
            lblSpent.Location = new Point(226, 330);
            lblSpent.Name = "lblSpent";
            lblSpent.Size = new Size(132, 23);
            lblSpent.TabIndex = 11;
            lblSpent.Text = "Elköltve: 0 Ft";
            // 
            // lblRemaining
            // 
            lblRemaining.BackColor = Color.LightCyan;
            lblRemaining.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRemaining.Location = new Point(12, 363);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(132, 23);
            lblRemaining.TabIndex = 12;
            lblRemaining.Text = "Maradt: 5000 Ft";
            // 
            // lblFood
            // 
            lblFood.BackColor = Color.LightCyan;
            lblFood.Font = new Font("Segoe UI", 9F);
            lblFood.Location = new Point(226, 363);
            lblFood.Name = "lblFood";
            lblFood.Size = new Size(132, 23);
            lblFood.TabIndex = 13;
            lblFood.Text = "Ebből étel: 0 Ft";
            // 
            // btnNewWeek
            // 
            btnNewWeek.Location = new Point(42, 401);
            btnNewWeek.Name = "btnNewWeek";
            btnNewWeek.Size = new Size(116, 37);
            btnNewWeek.TabIndex = 14;
            btnNewWeek.Text = "Új hét";
            btnNewWeek.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(213, 401);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(116, 37);
            btnExit.TabIndex = 15;
            btnExit.Text = "Kilépés";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // FrmPocketMoney
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(397, 450);
            Controls.Add(btnExit);
            Controls.Add(btnNewWeek);
            Controls.Add(lblFood);
            Controls.Add(lblRemaining);
            Controls.Add(lblSpent);
            Controls.Add(lblCount);
            Controls.Add(lbxExpenses);
            Controls.Add(btnAdd);
            Controls.Add(cmbCategory);
            Controls.Add(txtName);
            Controls.Add(nudAmount);
            Controls.Add(nudBudget);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPocketMoney";
            Text = "Zsebpénz-napló";
            ((System.ComponentModel.ISupportInitialize)nudBudget).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private NumericUpDown nudBudget;
        private NumericUpDown nudAmount;
        private TextBox txtName;
        private ComboBox cmbCategory;
        private Button btnAdd;
        private ListBox lbxExpenses;
        private Label lblCount;
        private Label lblSpent;
        private Label lblRemaining;
        private Label lblFood;
        private Button btnNewWeek;
        private Button btnExit;
    }
}
