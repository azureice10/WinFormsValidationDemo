using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsValidationDemo.Data;
using WinFormsValidationDemo.Helpers;
using WinFormsValidationDemo.Model;

namespace WinFormsValidationDemo
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var request = new LoginRequest
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            };

            // 1. Validasi input login 
            var results = ValidationHelper.Validate(request);
            if (results.Any())
            {
                string message = string.Join("\n", results.Select(r => r.ErrorMessage));
                MessageBox.Show(message, "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Cek ke database 
            using (var db = new AppDbContext())
            {
                var user = db.Users.FirstOrDefault(u =>
                    u.Username == request.Username && u.Password == request.Password);

                if (user == null)
                {
                    MessageBox.Show("Username atau password salah", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show("Login berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using var frm = new Form1();
            frm.ShowDialog();
        }
    }
}
