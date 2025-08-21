using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EmpCURD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadEmployees();
        }


        private void LoadEmployees()
        {
            using (var db = new Models.AppDbContext())
            {
                var data = db.Employees.ToList();
                dataGridView1.DataSource = data;

                listNames.Items.Clear();
                foreach (var emp in data)
                {
                    listNames.Items.Add(emp.Name);
                }
            }
        }


        private void AddButton_Click(object sender, EventArgs e)
        {
            using (var db = new Models.AppDbContext())
            {
                var emp = new Models.Employee
                {
                    Name = txtName.Text,
                    Jop = txtJob.Text,
                    Salary = double.Parse(txtSalary.Text)
                };

                db.Employees.Add(emp);
                db.SaveChanges();
            }

            LoadEmployees();
        }


        private void UpdateButton_Click(object sender, EventArgs e)
        {
            using (var db = new Models.AppDbContext())
            {
                var emp = db.Employees.FirstOrDefault(x => x.Name == txtName.Text);
                if (emp != null)
                {
                    emp.Jop = txtJob.Text;
                    emp.Salary = double.Parse(txtSalary.Text);
                    db.SaveChanges();
                }
                else
                {
                    MessageBox.Show("Employee not found!");
                }
            }

            LoadEmployees();
        }


        private void DelButton_Click(object sender, EventArgs e)
        {
            using (var db = new Models.AppDbContext())
            {
                var emp = db.Employees.FirstOrDefault(x => x.Name == txtName.Text);
                if (emp != null)
                {
                    db.Employees.Remove(emp);
                    db.SaveChanges();
                }
                else
                {
                    MessageBox.Show("Employee not found!");
                }
            }

            LoadEmployees();
        }


        private void SearchButton_Click(object sender, EventArgs e)
        {
            using (var db = new Models.AppDbContext())
            {
                var data = db.Employees
                             .Where(x => x.Name.Contains(txtSearch.Text))
                             .ToList();
                dataGridView1.DataSource = data;
            }
        }

        private void listNames_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listNames.SelectedItem != null)
            {
                string selectedName = listNames.SelectedItem.ToString();

                using (var db = new Models.AppDbContext())
                {
                    var emp = db.Employees.FirstOrDefault(x => x.Name == selectedName);

                    if (emp != null)
                    {
                        txtName.Text = emp.Name;
                        txtJob.Text = emp.Jop;
                        txtSalary.Text = emp.Salary.ToString();
                    }
                }
            }
        }

    }
}
