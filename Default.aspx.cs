using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace Compiler
{
    public partial class Default : System.Web.UI.Page
    {
       

            SqlConnection conn;
            protected void Page_Load(object sender, EventArgs e)
            {
                string cnf = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
                conn = new SqlConnection(cnf);
                conn.Open();
            }

            protected void btnBeginExam_Click(object sender, EventArgs e)
            {
                string email = txtEmail.Text.Trim();
                if (!IsValidEmail(email))
                {
                    lblErrorMessage.Text = "Please enter a valid email address.";
                    lblErrorMessage.Visible = true;
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string q = "select * from UserPoints where Email='" + email + "'";
                SqlCommand cmd = new SqlCommand(q, conn);
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.HasRows)
                {
                    Response.Write("<script>alert('Already Attempted');</script>");
                }
                else
                {
                    HttpCookie emailCookie = new HttpCookie("UserEmail");
                    emailCookie.Value = email;
                    emailCookie.Expires = DateTime.Now.AddHours(1);
                    Response.Cookies.Add(emailCookie);

                    Response.Redirect("Compiler.aspx");
                }
            }
            private bool IsValidEmail(string email)
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(email);
                    return addr.Address == email;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
