using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WcfStudentService.Common.Models;

namespace WcfStudentService.Presentation.WinSite
{
    public partial class frmStudent : Form
    {
        public frmStudent()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            WebReference.IStudentService client = new WebReference.StudentServiceClient();

            Student student = new Student();
            student.StudentId = Convert.ToInt32(txtStudentId.Text);
            student.Name = txtName.Text;
            student.Surname = txtSurname.Text;
            student.Birthday = dateTimeBirthday.Value;

            var result = client.AddStudent(student);

            if (result > 0)
            {
                MessageBox.Show("Student added successfully!");
            }
            else
            {
                MessageBox.Show("Error: add student has failed");
            }
        }
    }
}
