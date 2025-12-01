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
    public partial class file_upload : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=REGISTRATION_DB;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if(! IsPostBack)
            {
                string query = "select * from reg_table";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DropDownList1.DataSource = dt;
                DropDownList1.DataTextField = "name";
                DropDownList1.DataValueField = "id";
                DropDownList1.DataBind();
                  
            }
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if(FileUpload1.HasFile)
            {
                FileUpload1.SaveAs(Server.MapPath("~/upimage/" + FileUpload1.FileName));
                Label3.Text = FileUpload1.FileName;
                SqlCommand cmd = new SqlCommand("insert into file_upload (ID,Filename) values(" +DropDownList1.SelectedValue+ ",'" + Label3.Text + "')", con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();


            }
            else
            {
                Label3.Text = "no file uploaded";
            }
        }
    }
}