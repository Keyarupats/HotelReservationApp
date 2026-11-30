using HotelReservation.BusinessLogic.Controller;
using Model;
using UI;
using UI.Dialogs.LogIn;

namespace HotelReservation
{
    public partial class LoginForm : Form
    {
        private readonly UserController _userController;

        public LoginForm()
        {
            InitializeComponent();
            _userController = new UserController();
        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Username")
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.Black;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = "Username";
                txtUsername.ForeColor = Color.Gray;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Password")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.Black;
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.Text = "Password";
                txtPassword.ForeColor = Color.Gray;
                txtPassword.UseSystemPasswordChar = false;
            }
        }

        private void LoginPageForm_Load(object sender, EventArgs e)
        {
            lblErrorMessage.Visible = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text == "Username" ? "" : txtUsername.Text.Trim();
            string password = txtPassword.Text == "Password" ? "" : txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblErrorMessage.Text = "Please enter username and password.";
                lblErrorMessage.Visible = true;
                return;
            }

            UserModel? user = _userController.Authenticate(username, password);
            if (user != null)
            {
                lblErrorMessage.Visible = false;
                LandingPageForm landingPage = new LandingPageForm();
                landingPage.Show();
                this.Hide();
            }
            else
            {
                lblErrorMessage.Text = "Invalid username or password.";
                lblErrorMessage.Visible = true;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            using (ExitConfirmDialog confirmDialog = new ExitConfirmDialog())
            {
                DialogResult result = confirmDialog.ShowDialog(this);

                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "Username";
            txtUsername.ForeColor = Color.Gray;
            txtUsername.UseSystemPasswordChar = false;

            txtPassword.Text = "Password";
            txtPassword.ForeColor = Color.Gray;
            txtPassword.UseSystemPasswordChar = false;

            lblErrorMessage.Visible = false;
        }

        private void txtPassword_MouseHover(object sender, EventArgs e)
        {
        }
    }
}
