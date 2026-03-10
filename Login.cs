namespace WinFormsApp1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "SELECT COUNT(*) FROM student_list where username = @usernameValue and password=@passwordValue";
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@usernameValue", username );
                cmd.Parameters.AddWithValue("@passwordValue", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 0)
                {
                    MessageBox.Show("Wrong username or password");
                }

                else 
                {
                    MessageBox.Show("Login Successfully!");
                    new dashboard().Show();
                    this.Hide();
                }
            }
            catch 
            {
                MessageBox.Show("Something went wrong;");
            }
            finally
            {
                db.Close();
            }
        } 
    }
}
