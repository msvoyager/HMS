using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HMS
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void loginBtn_Click(object sender, EventArgs e)
        {

            if (txtpassword.Text != string.Empty && txtusername.Text != string.Empty)
            {
                //setup connection to database(change the connection string)
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-RF3VHJ2;Initial Catalog=HMS-DB;Integrated Security=True;TrustServerCertificate=True");
                con.Open(); //open the connection to the database
                string query = "SELECT COUNT(*) FROM users WHERE [user]=@username AND [password]=@password";

                SqlCommand cmd = new SqlCommand(query, con);

                //passing parameters to sql query
                cmd.Parameters.AddWithValue("@username", txtusername.Text);
                cmd.Parameters.AddWithValue("@password", txtpassword.Text);

                //"select count(*) from users where [user]='admin' AND [password]='111'"
                //check if the user exists in database

                var scalar = cmd.ExecuteScalar(); //use  because 
                int count = (scalar == null || scalar == DBNull.Value) ? 0 : Convert.ToInt32(scalar);





                if (count > 0)
                {    
                    /*
                        Admin
                        Receptionist
                        Facility Manager
                        Accountant
                     */
                    if (txtusername.Text == "Admin")
                    {
                        // Open admin dashboard
                        AdminDashboard adminDashboard = new AdminDashboard();
                        adminDashboard.Show();
                        this.Hide();
                    }
                    else if (txtusername.Text == "Accountant")
                    {
                        // Open user dashboard
                        AccountantDashboard userDashboard = new AccountantDashboard();
                        userDashboard.Show();
                        this.Hide();
                    }
                    else if (txtusername.Text == "Receptionist")
                    {
                        // Open user dashboard
                        ReceptionistDashboard userDashboard = new ReceptionistDashboard();
                        userDashboard.Show();
                        this.Hide();
                    }
                    else if (txtusername.Text == "Facility Manager")
                    {
                        // Open user dashboard
                        FacilityManagerDashboard userDashboard = new FacilityManagerDashboard();
                        userDashboard.Show();
                        this.Hide();

                    }
                    else
                    {
                        MessageBox.Show("Role not recognized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                    con.Close();


                    //when we finish the tasks with the database, we close the connection
             }
             else
             {
                MessageBox.Show("Please enter value in all field.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
             }

            
            
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
