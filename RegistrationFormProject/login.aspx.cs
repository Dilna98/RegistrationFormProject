using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RegistrationFormProject
{
    public partial class login : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=DILNA\\SQLEXPRESS;Initial Catalog=REGISTRATION_DB;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                //Label1.Visible = false;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string query ="select * from LOGIN_TABLE where EMAIL='" + TextBox1.Text+"' and PASSWORD='" + TextBox2.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                Response.Redirect("HOME.aspx");
            }
            else
            {
                Label1.Visible = true;
                Label1.Text = "invalid username and password";
            }


        }
    }
}