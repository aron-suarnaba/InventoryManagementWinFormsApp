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
    public partial class UserForm: Form
    {
        public UserForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void dgvUser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        public void LoadData()
        {
            using (SqlConnection conn = new SqlConnection("Data Source=ARONKYLE;Initial Catalog=InventoryManagementSystem;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False"))
            {
                string query = "SELECT UserID, Username, FirstName, LastName, PasswordHash, Role FROM Users; ";

                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvUser.AutoGenerateColumns = false;
                    dgvUser.DataSource = dt;

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex}", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void dgvUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string columnName = dgvUser.Columns[e.ColumnIndex].Name;

            if (columnName == "EditColumn")
            {
                UserModuleForm userModule = new UserModuleForm();

                // Use Column Names instead of Numbers (0, 1, 2...)
                // This prevents crashes if you move columns around in the designer
                userModule.UserId = Convert.ToInt32(dgvUser.Rows[e.RowIndex].Cells["id"].Value);
                userModule.usernameTextBox.Text = dgvUser.Rows[e.RowIndex].Cells["Username"].Value.ToString();
                userModule.firstNameTextBox.Text = dgvUser.Rows[e.RowIndex].Cells["FirstName"].Value.ToString();
                userModule.lastNameTextBox.Text = dgvUser.Rows[e.RowIndex].Cells["LastName"].Value.ToString();
                userModule.roleTextBox.Text = dgvUser.Rows[e.RowIndex].Cells["Role"].Value.ToString();

                userModule.UserModuleSaveButton.Enabled = false;
                userModule.UserModuleUpdateButton.Enabled = true;

                userModule.ShowDialog();
                LoadData(); // Refresh the grid after the edit window closes
            }
            else if (columnName == "DeleteColumn")
            {
                if (MessageBox.Show("Confirm to delete this record?", "Delete Confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection("..."))
                    {
                        try
                        {
                            // It is safer to delete by ID than by Username
                            string query = "DELETE FROM Users WHERE UserID = @id";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", dgvUser.Rows[e.RowIndex].Cells["UserID"].Value);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("User has been successfully deleted!");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error: {ex.Message}");
                        }
                    }
                    LoadData();
                }
            }
        }
    }
}
