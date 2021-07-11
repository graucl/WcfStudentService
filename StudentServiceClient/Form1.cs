using StudentServiceClient.ServiceReferenceStudent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentServiceClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ServiceReferenceStudent.Service1Client client = new ServiceReferenceStudent.Service1Client();

            CompositeType composite = new CompositeType();
            composite.StudentId = Convert.ToInt32(txtStudentId.Text);
            composite.Name = txtName.Text;
            composite.Surname = txtSurname.Text;
            composite.Birthday = dateTimeBirthday.Value;
            composite.Age = Convert.ToInt32(txtAge.Text);

            var result = client.AddStudent(composite);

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
