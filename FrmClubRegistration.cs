using System;
using System.Windows.Forms;

namespace ClubRegistration
{
    public partial class FrmClubRegistration : Form
    {
        // Table 3
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();

            // Continue numbering from the last saved ID
            count = clubRegistrationQuery.GetMaxID();

            RefreshListOfClubMembers();
        }

        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;
        }

        // Increments by one (1) in each transaction
        public int RegistrationID()
        {
            count++;
            return count;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(txtStudentID.Text.Trim(), out StudentId))
            {
                MessageBox.Show("Please enter a valid Student ID (numbers only).", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentID.Focus();
                return;
            }

            if (!int.TryParse(txtAge.Text.Trim(), out Age))
            {
                MessageBox.Show("Please enter a valid Age (numbers only).", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }

            FirstName = txtFirstName.Text.Trim();
            MiddleName = txtMiddleName.Text.Trim();
            LastName = txtLastName.Text.Trim();
            Gender = cbGender.Text;
            Program = cbProgram.Text;

            if (FirstName == "" || MiddleName == "" || LastName == "" || Gender == "" || Program == "")
            {
                MessageBox.Show("Please fill in all the fields.", "Incomplete Form",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ID = RegistrationID();

            if (clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program))
            {
                MessageBox.Show("Student registered successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                RefreshListOfClubMembers();
            }
            else
            {
                count--; // registration failed, give the number back
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (FrmUpdateMember updateForm = new FrmUpdateMember())
            {
                updateForm.ShowDialog(this);
            }

            // Show the confirmed updates in the DataGridView
            RefreshListOfClubMembers();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        private void ClearFields()
        {
            txtStudentID.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtAge.Clear();
            cbGender.SelectedIndex = -1;
            cbProgram.SelectedIndex = -1;
            txtStudentID.Focus();
        }
    }
}
