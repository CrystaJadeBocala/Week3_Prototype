using System.Xml.Linq;

namespace FormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnAdd.Click += btnAdd_Click;
            btnRemove.Click += btnRemove_Click;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a valid name before adding.", "Input Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "Status: Error - Name cannot be blank.";
                txtName.Focus();
                return;
            }

            foreach (var item in lstQueue.Items)
            {
                if (string.Equals(item.ToString(), name, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"\"{name}\" is already in the queue.", "Duplicate Entry",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = $"Status: \"{name}\" is already queued.";
                    txtName.SelectAll();
                    txtName.Focus();
                    return;
                }
            }

            lstQueue.Items.Add(name);
            lblStatus.Text = $"Status: Added \"{name}\" to queue (Total: {lstQueue.Items.Count}).";
            txtName.Clear();
            txtName.Focus();
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            if (lstQueue.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a name from the queue first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "Status: Select an item to remove.";
                return;
            }

            string selectedName = lstQueue.SelectedItem!.ToString()!;

            DialogResult confirm = MessageBox.Show(
                $"Remove \"{selectedName}\" from the queue?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);
                lblStatus.Text = $"Status: Removed \"{selectedName}\" (Remaining: {lstQueue.Items.Count}).";
            }
            else
            {
                lblStatus.Text = "Status: Removal cancelled.";
            }
        }

        // Kept empty so Form1.Designer.cs references compile cleanly
        private void label1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
    }
}