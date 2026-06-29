using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;
using PMAC.ULT;

public partial class Controls_ucChangePassword : System.Web.UI.UserControl
{
    UserBL _userBL = new UserBL();
    StringUT _stringUT = new StringUT();

    protected void Page_Load(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = false;
    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        if (HttpContext.Current.User.Identity.IsAuthenticated)
        {
            string username = HttpContext.Current.User.Identity.Name;
            var user = _userBL.GetUser(username);
            var dbUser = user;
            string oldPassword = _stringUT.HashMD5(_stringUT.HashMD5(txtOldPassword.Text) + user.Salt);
            if (!string.Equals(oldPassword, user.Password))
            {
                ntf.Text = "Nhập sai mật khẩu cũ.";
                txtOldPassword.Focus();
                return;
            }
            string salt = _stringUT.CreateSalt(8);
            string password = _stringUT.HashMD5(_stringUT.HashMD5(txtNewPassword.Text) + salt);
            user.Salt = salt;
            user.Password = password;
            _userBL.UpdateUser(user, dbUser);
            ntf.Text = "Đã đổi mật khẩu.";
        }
    }
}