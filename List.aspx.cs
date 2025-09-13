using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Compiler
{
    public partial class List : System.Web.UI.Page
    {
        SqlConnection conn;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridView();
            }
        }

        protected void BindGridView()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

            using (conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM UserPoints";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
                else
                {
                    // Display a message if there is no data
                    // e.g., GridView1.Visible = false;
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string searchQuery = TextBox1.Text.Trim(); // Assuming TextBox1 is your TextBox for search query

            // Check if the search query is valid (i.e., more than one character)
            if (!string.IsNullOrEmpty(searchQuery) && searchQuery.Length > 1)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;

                using (conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM UserPoints WHERE Email LIKE '%' + @searchQuery + '%'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@searchQuery", searchQuery);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                    else
                    {
                        lblMessage.Text = "No matching records found.";
                        // Optionally clear the GridView
                        GridView1.DataSource = null;
                        GridView1.DataBind();
                    }
                }
            }
            else
            {
                lblMessage.Text = "Please enter a search query with more than one character.";

            }
        }
    }
}