using System;
using System.Windows.Forms;
using StudentNamespace;

namespace StudentInfoApplication
{
    public partial class frmStudentInfo : Form
    {
        public frmStudentInfo()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Create student object
            StudentInfo student = new StudentInfo(
                txtStudentID.Text,
                txtFirstName.Text,
                txtLastName.Text
            );

            // Add to listboxes
            lstStudentID.Items.Add(student.StudentId);
            lstFirstName.Items.Add(student.FirstName);
            lstLastName.Items.Add(student.LastName);

            // Clear inputs
            txtStudentID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
        }

      
        

        }
    }
