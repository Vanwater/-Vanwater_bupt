using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using API_Lib;

namespace demo2
{

    public partial class Form2 : Form
    {

        string reply, figure;
        public Form2()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            figure_text.Text = "思考中哦~";
            button2.Visible = false;
            button1.Enabled = false;
            API aPI = new API();
            if (is_.Checked)
            {
                figure = "给我推荐一个数学家，只返回人名,涉猎要广泛,一定要有创造性,他的各项数值可能为以下，以0为最小值,5为最大值,内向 感觉 思考 判断分别为" + v1.Text + "," + v2.Text + "," + v3.Text + "," + v4.Text + ",只返回这个人的名字，且返回中文,不要推荐这些人" + reply;

            }
            else
            {
                figure = "给我推荐一个数学家，只返回人名，涉猎要广泛,一定要有创造性,他的各项数值可能为以下，以0为最小值,5为最大值,内向 感觉 思考 判断分别为" + v1.Text + "," + v2.Text + "," + v3.Text + "," + v4.Text + ",只返回这个人的名字，且返回中文";

            }
            string ret = await aPI.CallDeepSeekAPI(figure, "user", false, 256, 0.999f, 1.2f);
            reply += ret + " ";
            figure_text.Text = ret;
            button2.Visible = true;
            button1.Enabled = true;
            button1.Text = "换一个！";
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            API aPI = new API();
            var a = await aPI.SetPro("你是一个数学博物馆的老师，你要为同学们推荐数学家，但同学们才高八斗，所以你要推荐各种各样的数学家，你不会推荐先前推荐过的数学家,只回答人名!!!切记切记");
        }

        private void OutGoing_Scroll(object sender, EventArgs e)
        {
            v1.Text = OutGoing.Value.ToString();
        }

        private void Feeling_Scroll(object sender, EventArgs e)
        {
            v2.Text = Feeling.Value.ToString();
        }

        private void Thinking_Scroll(object sender, EventArgs e)
        {
            v3.Text = Thinking.Value.ToString();
        }

        private void Judgement_Scroll(object sender, EventArgs e)
        {
            v4.Text = Judgement.Value.ToString();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            figure_text.Text = "";
            if (checkBox1.Checked)
            {
                button1.Visible = false;
                cursor.Visible = true;
                richTextBox1.Visible = true;
            }
            else
            {
                button1.Visible = true;
                cursor.Visible = false;
                richTextBox1.Visible = false;
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            button2.Visible = true;
            figure_text.Text = richTextBox1.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Mail mail = new Mail();
            mail.Sendmail("???","???");
        }
    }
}
