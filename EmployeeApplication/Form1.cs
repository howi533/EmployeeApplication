using EmployeeNamespace;

namespace EmployeeApplication
{
    public partial class Form1 : Form
    {
        List<Employee> employees = new List<Employee>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 4;
            dataGridView1.Columns[0].Name = "Employee ID";
            dataGridView1.Columns[1].Name = "First Name";
            dataGridView1.Columns[2].Name = "Last Name";
            dataGridView1.Columns[3].Name = "Position";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(
            textBox1.Text,
            txtFirstName.Text,
            textBox3.Text,
            textBox4.Text
);

            employees.Add(emp);
            dataGridView1.Rows.Add(
            emp.EmployeeId,
            emp.FirstName,
            emp.LastName,
            emp.Position
            );


            textBox1.Clear();
            txtFirstName.Clear();
            textBox3.Clear();
            textBox4.Clear();

        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

