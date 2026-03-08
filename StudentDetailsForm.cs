using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day7_WF
{
    public partial class StudentDetailsForm : Form
    {

        private Student _student;

        public StudentDetailsForm(Student student)
        {
            InitializeComponent();
            _student = student;
        }

        private void StudentDetailsForm_Load(object sender, EventArgs e)
        {
            if (_student != null)
            {
                lblId.Text = _student.Id.ToString();
                lblName.Text = _student.Name;
                lblDepartment.Text = _student.Department;
                lblGender.Text = _student.Gender;
            }
        }
    }

}
