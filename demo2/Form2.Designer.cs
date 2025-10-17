namespace demo2
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            OutGoing = new TrackBar();
            Feeling = new TrackBar();
            Thinking = new TrackBar();
            button1 = new Button();
            Judgement = new TrackBar();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            v1 = new Label();
            v2 = new Label();
            v3 = new Label();
            v4 = new Label();
            is_ = new CheckBox();
            checkBox1 = new CheckBox();
            richTextBox1 = new RichTextBox();
            cursor = new PictureBox();
            button2 = new Button();
            figure_text = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)OutGoing).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Feeling).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Thinking).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Judgement).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cursor).BeginInit();
            SuspendLayout();
            // 
            // OutGoing
            // 
            OutGoing.LargeChange = 1;
            OutGoing.Location = new Point(147, 12);
            OutGoing.Maximum = 5;
            OutGoing.Name = "OutGoing";
            OutGoing.Size = new Size(248, 56);
            OutGoing.TabIndex = 0;
            OutGoing.TickFrequency = 20;
            OutGoing.Scroll += OutGoing_Scroll;
            // 
            // Feeling
            // 
            Feeling.LargeChange = 1;
            Feeling.Location = new Point(147, 92);
            Feeling.Maximum = 5;
            Feeling.Name = "Feeling";
            Feeling.Size = new Size(248, 56);
            Feeling.TabIndex = 1;
            Feeling.TickFrequency = 20;
            Feeling.Scroll += Feeling_Scroll;
            // 
            // Thinking
            // 
            Thinking.LargeChange = 1;
            Thinking.Location = new Point(147, 178);
            Thinking.Maximum = 5;
            Thinking.Name = "Thinking";
            Thinking.Size = new Size(248, 56);
            Thinking.TabIndex = 2;
            Thinking.TickFrequency = 20;
            Thinking.Scroll += Thinking_Scroll;
            // 
            // button1
            // 
            button1.Location = new Point(21, 364);
            button1.Name = "button1";
            button1.Size = new Size(254, 74);
            button1.TabIndex = 3;
            button1.Text = "获取一名数学家";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Judgement
            // 
            Judgement.LargeChange = 1;
            Judgement.Location = new Point(147, 265);
            Judgement.Maximum = 5;
            Judgement.Name = "Judgement";
            Judgement.Size = new Size(248, 56);
            Judgement.TabIndex = 4;
            Judgement.TickFrequency = 20;
            Judgement.Scroll += Judgement_Scroll;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(88, 12);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 5;
            label1.Text = "外向";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(88, 98);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 6;
            label2.Text = "感觉";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(88, 207);
            label3.Name = "label3";
            label3.Size = new Size(39, 20);
            label3.TabIndex = 7;
            label3.Text = "思考";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(88, 301);
            label4.Name = "label4";
            label4.Size = new Size(39, 20);
            label4.TabIndex = 8;
            label4.Text = "判断";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(401, 12);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 9;
            label5.Text = "内向";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(401, 98);
            label6.Name = "label6";
            label6.Size = new Size(39, 20);
            label6.TabIndex = 10;
            label6.Text = "直觉";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(401, 207);
            label7.Name = "label7";
            label7.Size = new Size(39, 20);
            label7.TabIndex = 11;
            label7.Text = "情感";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(397, 301);
            label8.Name = "label8";
            label8.Size = new Size(43, 20);
            label8.TabIndex = 12;
            label8.Text = " 知觉";
            // 
            // v1
            // 
            v1.AutoSize = true;
            v1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            v1.Location = new Point(224, 48);
            v1.Name = "v1";
            v1.Size = new Size(24, 27);
            v1.TabIndex = 13;
            v1.Text = "0";
            // 
            // v2
            // 
            v2.AutoSize = true;
            v2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            v2.Location = new Point(224, 128);
            v2.Name = "v2";
            v2.Size = new Size(24, 27);
            v2.TabIndex = 14;
            v2.Text = "0";
            // 
            // v3
            // 
            v3.AutoSize = true;
            v3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            v3.Location = new Point(224, 214);
            v3.Name = "v3";
            v3.Size = new Size(24, 27);
            v3.TabIndex = 15;
            v3.Text = "0";
            // 
            // v4
            // 
            v4.AutoSize = true;
            v4.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            v4.Location = new Point(224, 301);
            v4.Name = "v4";
            v4.Size = new Size(24, 27);
            v4.TabIndex = 16;
            v4.Text = "0";
            // 
            // is_
            // 
            is_.AutoSize = true;
            is_.Checked = true;
            is_.CheckState = CheckState.Checked;
            is_.Location = new Point(504, 11);
            is_.Name = "is_";
            is_.Size = new Size(181, 24);
            is_.TabIndex = 18;
            is_.Text = "给我推荐不重样的啦！";
            is_.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(504, 52);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(196, 24);
            checkBox1.TabIndex = 19;
            checkBox1.Text = "我要自己掌握我的人生！";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // richTextBox1
            // 
            richTextBox1.BorderStyle = BorderStyle.FixedSingle;
            richTextBox1.Location = new Point(21, 5);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(473, 323);
            richTextBox1.TabIndex = 20;
            richTextBox1.Text = "";
            richTextBox1.Visible = false;
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // cursor
            // 
            cursor.Image = (Image)resources.GetObject("cursor.Image");
            cursor.Location = new Point(21, 200);
            cursor.Name = "cursor";
            cursor.Size = new Size(120, 128);
            cursor.TabIndex = 21;
            cursor.TabStop = false;
            cursor.Visible = false;
            // 
            // button2
            // 
            button2.Location = new Point(426, 364);
            button2.Name = "button2";
            button2.Size = new Size(254, 74);
            button2.TabIndex = 22;
            button2.Text = "回溯人生吧！！！";
            button2.UseVisualStyleBackColor = true;
            button2.Visible = false;
            button2.Click += button2_Click;
            // 
            // figure_text
            // 
            figure_text.BorderStyle = BorderStyle.None;
            figure_text.Font = new Font("Microsoft YaHei UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 134);
            figure_text.Location = new Point(504, 107);
            figure_text.Name = "figure_text";
            figure_text.ReadOnly = true;
            figure_text.Size = new Size(176, 214);
            figure_text.TabIndex = 23;
            figure_text.Text = "";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(692, 450);
            Controls.Add(figure_text);
            Controls.Add(button2);
            Controls.Add(cursor);
            Controls.Add(richTextBox1);
            Controls.Add(checkBox1);
            Controls.Add(is_);
            Controls.Add(v4);
            Controls.Add(v3);
            Controls.Add(v2);
            Controls.Add(v1);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Judgement);
            Controls.Add(button1);
            Controls.Add(Thinking);
            Controls.Add(Feeling);
            Controls.Add(OutGoing);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Form2";
            Text = "第二个窗口呀";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)OutGoing).EndInit();
            ((System.ComponentModel.ISupportInitialize)Feeling).EndInit();
            ((System.ComponentModel.ISupportInitialize)Thinking).EndInit();
            ((System.ComponentModel.ISupportInitialize)Judgement).EndInit();
            ((System.ComponentModel.ISupportInitialize)cursor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TrackBar OutGoing;
        private TrackBar Feeling;
        private TrackBar Thinking;
        private Button button1;
        private TrackBar Judgement;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label v1;
        private Label v2;
        private Label v3;
        private Label v4;
        private CheckBox is_;
        private CheckBox checkBox1;
        private RichTextBox richTextBox1;
        private PictureBox cursor;
        private Button button2;
        private RichTextBox figure_text;
    }
}