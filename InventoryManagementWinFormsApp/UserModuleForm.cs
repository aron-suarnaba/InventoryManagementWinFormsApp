using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementWinFormsApp
{
    public partial class UserModuleForm : Form
    {
        public int UserId { get; set; }
        
        public UserModuleForm()
        {
            InitializeComponent();
        }

        private void label7_Click_1(object sender, EventArgs e)
        {
            this.Dispose(); // Or this.Close() for a Form
        }

        private void UserModuleSaveButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (passwordTextBox.Text.Trim() != confirmPasswordTextBox.Text.Trim())
                {
                    MessageBox.Show("The password does not match!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(usernameTextBox.Text) || string.IsNullOrWhiteSpace(passwordTextBox.Text))
                {
                    MessageBox.Show("Username and Password are required!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Do you confirm to save this user? ", "Save Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    using (SqlConnection conn = new SqlConnection("Data Source=ARONKYLE;Initial Catalog=InventoryManagementSystem;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False"))
                    {
                        string query = "INSERT INTO Users(Username, FirstName, LastName, PasswordHash, Role) VALUES(@Username, @FirstName, @LastName, @PasswordHash, @Role); ";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {   
                            cmd.Parameters.AddWithValue("@Username", usernameTextBox.Text.Trim());
                            cmd.Parameters.AddWithValue("@FirstName", firstNameTextBox.Text.Trim());
                            cmd.Parameters.AddWithValue("@LastName", lastNameTextBox.Text.Trim());
                            cmd.Parameters.AddWithValue("@PasswordHash", passwordTextBox.Text.Trim());
                            cmd.Parameters.AddWithValue("@Role", roleTextBox.Text.Trim());
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("User has been saved!", "User Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearText();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UserModuleClearButton_Click_1(object sender, EventArgs e)
        {
            // Copy your Clear logic here
        }

        public void ClearText()
        {
            usernameTextBox.Clear();
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            passwordTextBox.Clear();
            confirmPasswordTextBox.Clear();
            roleTextBox.Clear();
        }

        private void UserModule_Load(object sender, EventArgs e)
        {
            // Logic for when the form loads
        }

        private void UserModuleForm_Load(object sender, EventArgs e)
        {

        }

        private void UserModuleUpdateButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("...your connection string..."))
                {
                    string query = "UPDATE Users SET Username=@user, FirstName=@firstName, LastName=@lastName, PasswordHash=@password, Role=@role WHERE UserID=@id; ";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@user", usernameTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@firstName", firstNameTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@lastName", lastNameTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", passwordTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@role", roleTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", UserId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Successfully Updated the User!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close(); // This sends the user back to the Grid automatically
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
