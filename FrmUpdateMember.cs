using System;
using System.Windows.Forms;

namespace ClubRegistration
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;

        public FrmUpdateMember()
        {
            InitializeComponent();
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();

            // The form must select the student ID first
            cbStudentID.DataSource = clubRegistrationQuery.GetStudentIDs();
            cbStudentID.SelectedIndex = cbStudentID.Items.Count > 0 ? 0 : -1;
        }

        // Once a student ID is selected, display all the information in each field
        private void cbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStudentID.SelectedIndex < 0 || !long.TryParse(cbStudentID.Text, out long studentId))
                return;

            if (clubRegistrationQuery.GetStudent(studentId))
            {
                txtLastName.Text = clubRegistrationQuery._LastName;
                txtFirstName.Text = clubRegistrationQuery._FirstName;
                txtMiddleName.Text = clubRegistrationQuery._MiddleName;
                txtAge.Text = clubRegistrationQuery._Age.ToString();
                cbGender.Text = clubRegistrationQuery._Gender;
                cbProgram.Text = clubRegistrationQuery._Program;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(cbStudentID.Text, out long studentId))
            {
                MessageBox.Show("Please select a Student ID first.", "No Student Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAge.Text.Trim(), out int age))
            {
                MessageBox.Show("Please enter a valid Age (numbers only).", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }

            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string middleName = txtMiddleName.Text.Trim();
            string gender = cbGender.Text;
            string program = cbProgram.Text;

            if (lastName == "" || firstName == "" || middleName == "" || gender == "" || program == "")
            {
                MessageBox.Show("Please fill in all the fields.", "Incomplete Form",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clubRegistrationQuery.UpdateStudent(studentId, firstName, middleName, lastName, age, gender, program))
            {
                MessageBox.Show("Member updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
