namespace Gyakorlo_12_10
{
    public partial class FrmPocketMoney : Form
    {
        public FrmPocketMoney()
        {
            InitializeComponent();
            btnExit.Click += BtnExit_Click;
            btnAdd.Click += BtnAdd_Click;
            btnNewWeek.Click += BtnNewWeek_Click;
        }

        private void BtnNewWeek_Click(object? sender, EventArgs e)
        {
            lbxExpenses.Items.Clear();
            koltseg = 0;
            maradt = 0;
            txtName.Text = string.Empty;
            nudAmount.Text = string.Empty;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string row = $"[{cmbCategory.Text}] {txtName.Text} - {nudAmount.Value.ToString()}";
            lbxExpenses.Items.Add(row);
            koltseg = (int)nudAmount.Value;
            maradt = (int)nudBudget.Value - koltseg;
            
            lblRemaining.Text = "Maradt:" + maradt + "Ft";
            if (maradt < 0) 
            { 
                lblRemaining.ForeColor = Color.Red;
            }
            lblCount.Text = "Kiadások száma: " + lbxExpenses.Items.Count;
            lblSpent.Text = "Elköltve: " + koltseg + "Ft";

            if (cmbCategory.SelectedItem == null) 
            {
                MessageBox.Show("Hiba! Jeleníts meg egy kategóriát!");
                return;
            }

        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        public int maradt;
        public int koltseg = 0;
    }
}
