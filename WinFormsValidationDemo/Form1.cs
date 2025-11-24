using WinFormsValidationDemo.Data;
using WinFormsValidationDemo.Helpers;
using WinFormsValidationDemo.Model;

namespace WinFormsValidationDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var request = new RegisterRequest
            {
                Username = txtUsername.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text,
                ConfirmPassword = txtConfirmPassword.Text,
                FullName = txtFullName.Text.Trim()
            };

            if (int.TryParse(txtAge.Text, out int age))
            {
                request.Age = age;
            }

            // 1. Validasi Data Annotations 
            var results = ValidationHelper.Validate(request);
            if (results.Any())
            {
                string message = string.Join("\n", results.Select(r =>r.ErrorMessage));
                MessageBox.Show(message, "Validasi Gagal",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                bool exists = db.Users.Any(u => u.Username ==request.Username || u.Email == request.Email);
                if (exists)
                {
                    MessageBox.Show("Username atau email sudah digunakan","Registrasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    Password = request.Password, 
                    FullName = request.FullName,
                    Age = request.Age,
                    CreatedAt = DateTime.Now
                };

                db.Users.Add(user);
                db.SaveChanges();
            }

            MessageBox.Show("Registrasi berhasil!", "Sukses",MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
    
}
