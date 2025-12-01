using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;


namespace RegistrationFormProject
{
    public partial class REGISTRATIONFORM : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=DILNA\\SQLEXPRESS;Initial Catalog=REGISTRATION_DB;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                int i, j, k;
                for(i=1;i<31;i++)
                {
                    DropDownList1.Items.Add(i.ToString());
                }
                for(j=1;j<12;j++)
                {
                    DropDownList2.Items.Add(j.ToString());
                }
                for(k=1990;k<2025;k++)
                {
                    DropDownList3.Items.Add(k.ToString());
                }
            }


        }

        protected void TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string gen = "", date1 = "" + "";
            if(RadioButton1.Checked==true)
            {
                gen = "Male";
            }
            else
            {
                gen = "Female";
            }
            date1 = DropDownList1.Text + "/" + DropDownList2.Text + "/" + DropDownList3.Text;
            string query="insert into reg_table values('"+TextBox1.Text+"','"+TextBox2.Text+"','"+gen+"','"+date1+"','"+DropDownList4.Text+"')";
            SqlCommand cmd = new SqlCommand(query, con);
            string query1 = "insert into login_table values('" + TextBox2.Text + "','" + TextBox3.Text + "','staff',(select max(id) from reg_table))";
            SqlCommand cmd1 = new SqlCommand(query1,con);
            con.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            con.Close();

            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            DropDownList1.SelectedValue = "-1";
            DropDownList2.SelectedValue = "-1";
            DropDownList3.SelectedValue = "-1";
            DropDownList4.SelectedValue = "-1";
            DropDownList4.SelectedValue = "-1";
        }

        protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}