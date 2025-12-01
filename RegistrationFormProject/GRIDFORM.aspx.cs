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
    public partial class GRIDFORM : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=DILNA\\SQLEXPRESS;Initial Catalog=REGISTRATION_DB;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string query = "select * from reg_table full join login_table on reg_table.id=login_table.s_id";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();

                int i, j, k;
                for (i = 1; i <= 31; i++)
                {
                    DropDownList1.Items.Add(i.ToString());
                }
                for (j = 1; j <= 12; j++)
                {
                    DropDownList2.Items.Add(j.ToString());
                }
                for (k = 1990; k <= 2025; k++)
                {
                    DropDownList3.Items.Add(k.ToString());
                }

            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            string gen = "";
            int re_id = Convert.ToInt32((sender as LinkButton).CommandArgument);
            String qry = "select * from REG_TABLE where id=" + re_id + "";
            SqlCommand cmd = new SqlCommand(qry, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count>0)
            {
                TextBox4.Text = dt.Rows[0][0].ToString();
                TextBox1.Text = dt.Rows[0][1].ToString();
                TextBox2.Text = dt.Rows[0][2].ToString();
                //TextBox3.Text = dt.Rows[0][3].ToString();
                gen = dt.Rows[0][3].ToString();
                if( gen=="male")
                {
                    RadioButton1.Checked = true;
                }
                else
                {
                    RadioButton2.Checked = true;
                }
                string stringToSplit = dt.Rows[0][4].ToString();
                string[] arrayOfString = stringToSplit.Split('/');
                DropDownList1.Text = arrayOfString[0];
                DropDownList2.Text = arrayOfString[1];
                DropDownList3.Text = arrayOfString[2];
                DropDownList4.Text = dt.Rows[0][5].ToString();

            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string gen = "", date1 = "";
            if(RadioButton1.Checked==true)
            {
                gen = "male";

            }
            else
            {
                gen = "female";
            }
            date1 = DropDownList1.Text + "/" + DropDownList2.Text + "/" + DropDownList3.Text;

            string query = "update REG_TABLE set NAME='" + TextBox1.Text + "', EMAIL='" + TextBox2.Text + "',GENDER='" + gen + "', DOB='" + date1 + "', DEPARTMENT='" + DropDownList4.SelectedValue + "' where id='" + TextBox4.Text + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32((sender as LinkButton).CommandArgument);
            SqlCommand cmd = new SqlCommand("DELETE FROM REG_TABLE WHERE ID='" + id + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

        }
    }
}