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
    public partial class StudentListForm : Form
    {
        public StudentListForm()
        {
            InitializeComponent();
        }
        private void StudentListForm_Load(object sender, EventArgs e)
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = StudentRepository.Students;
        }
        private void btn_back_Click(object sender, EventArgs e)
        {
            Form main2 = Application.OpenForms["MainForm"];

            if (main2 != null)
            {
                main2.Show();
            }

            this.Close();
        }


        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student first.");
                return;
            }

            Student selected = dgvStudents.CurrentRow.DataBoundItem as Student;

            if (selected == null) return;

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete {selected.Name}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                StudentRepository.Students.Remove(selected);

                dgvStudents.DataSource = null;
                dgvStudents.DataSource = StudentRepository.Students;
            }
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
                return;

            Student selected = dgvStudents.CurrentRow.DataBoundItem as Student;

            if (selected == null)
                return;

            StudentDetailsForm details = new StudentDetailsForm(selected);
            details.Show();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = text_search.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = StudentRepository.Students;
                return;
            }

            var result = StudentRepository.Students
                .Where(s => s.Name.ToLower().Contains(searchText.ToLower()))
                .ToList();

            dgvStudents.DataSource = null;
            dgvStudents.DataSource = result;
        }
    }
}
