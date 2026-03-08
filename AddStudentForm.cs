
namespace Day7_WF
{
    public partial class AddStudentForm : Form
    {
        public AddStudentForm()
        {
            InitializeComponent();
        }

        private void AddStudentForm_Load(object sender, EventArgs e)
        {

            cmDepartment.Items.Add("IT");
            cmDepartment.Items.Add("HR");
            cmDepartment.Items.Add("CS");


            if (cmDepartment.Items.Count > 0)
                cmDepartment.SelectedIndex = 0;
        }

        private void btnName_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textId.Text) ||
       string.IsNullOrEmpty(textName.Text))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            Student student = new Student();
            student.Id = int.Parse(textId.Text);
            student.Name = textName.Text;
            student.Department = cmDepartment.Text;
            student.Gender = rdMale.Checked ? "Male" : "Female";

            StudentRepository.Students.Add(student);

            MessageBox.Show("Student Added Successfully");
            MainForm main = new MainForm();
            main.Show();
            this.Hide();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm main=new MainForm();
            main.Show();
            this.Hide();
        }
    }
}
