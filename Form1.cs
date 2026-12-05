
using System;
using System.Linq;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Add student
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            // Check if the input is blank
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Please enter a student name.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                lblStatus.Text = "Status: Student name is required.";
                txtName.Focus();
                return;
            }

            // Check if the input is valid
            if (!name.Any(char.IsLetter) ||
                name.Any(c => !char.IsLetter(c) &&
                c != ' ' && c != '-' && c != '\'' && c != '.'))
            {
                MessageBox.Show(
                    "Please enter a valid student name.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                lblStatus.Text = "Status: Invalid student name.";
                txtName.Focus();
                return;
            }

            // Add student to the queue
            lstQueue.Items.Add(name);

            // Update student counter
            lblCount.Text = lstQueue.Items.Count == 1
                ? "1 student"
                : lstQueue.Items.Count + " students";

            // Display success message
            lblStatus.Text = "Status: Student successfully added.";

            // Clear the input field
            txtName.Clear();
            txtName.Focus();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
        }

        // Remove selected student
        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Check if a student is selected
            if (lstQueue.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a student to remove.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                lblStatus.Text = "Status: No student selected.";
                return;
            }

            // Get selected student
            string name = lstQueue.SelectedItem.ToString()!;

            // Ask for confirmation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove " + name + "?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                // Remove selected student
                lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);

                // Update student counter
                lblCount.Text = lstQueue.Items.Count == 1
                    ? "1 student"
                    : lstQueue.Items.Count + " students";

                // Display success message
                lblStatus.Text = "Status: Student successfully removed.";
            }
            else
            {
                // Cancel removal
                lblStatus.Text = "Status: Removal canceled.";
            }
        }
    }
}
