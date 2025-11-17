namespace CALCULATE
{
    partial class Calculate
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
            txtvalue1 = new TextBox();
            txtOutput = new TextBox();
            txtvalue2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            btndivide = new Button();
            btnsum = new Button();
            btnsub = new Button();
            btnmod = new Button();
            btn9 = new Button();
            btn8 = new Button();
            button7 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn3 = new Button();
            btndot = new Button();
            btn0 = new Button();
            btnequal = new Button();
            btnc = new Button();
            btnNegate = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtvalue1
            // 
            txtvalue1.Font = new Font("Stencil", 11.25F, FontStyle.Bold);
            txtvalue1.Location = new Point(95, 90);
            txtvalue1.Multiline = true;
            txtvalue1.Name = "txtvalue1";
            txtvalue1.Size = new Size(211, 22);
            txtvalue1.TabIndex = 0;
            txtvalue1.TextAlign = HorizontalAlignment.Center;
            // 
            // txtOutput
            // 
            txtOutput.Font = new Font("Stencil", 11.25F, FontStyle.Bold);
            txtOutput.Location = new Point(95, 176);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(211, 22);
            txtOutput.TabIndex = 1;
            txtOutput.TextAlign = HorizontalAlignment.Center;
            // 
            // txtvalue2
            // 
            txtvalue2.Font = new Font("Stencil", 11.25F, FontStyle.Bold);
            txtvalue2.Location = new Point(95, 133);
            txtvalue2.Multiline = true;
            txtvalue2.Name = "txtvalue2";
            txtvalue2.Size = new Size(211, 22);
            txtvalue2.TabIndex = 2;
            txtvalue2.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(19, 90);
            label1.Name = "label1";
            label1.Size = new Size(62, 22);
            label1.TabIndex = 3;
            label1.Text = "value1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(19, 133);
            label2.Name = "label2";
            label2.Size = new Size(62, 22);
            label2.TabIndex = 4;
            label2.Text = "value2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(19, 176);
            label3.Name = "label3";
            label3.Size = new Size(66, 22);
            label3.TabIndex = 5;
            label3.Text = "output";
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(68, 220);
            button1.Name = "button1";
            button1.Size = new Size(31, 32);
            button1.TabIndex = 6;
            button1.Text = "*";
            button1.UseVisualStyleBackColor = false;
            button1.Click += Operator_Click;
            // 
            // btndivide
            // 
            btndivide.BackColor = Color.White;
            btndivide.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndivide.Location = new Point(255, 225);
            btndivide.Name = "btndivide";
            btndivide.Size = new Size(31, 27);
            btndivide.TabIndex = 7;
            btndivide.Text = "/";
            btndivide.UseVisualStyleBackColor = false;
            btndivide.Click += Operator_Click;
            // 
            // btnsum
            // 
            btnsum.BackColor = Color.White;
            btnsum.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsum.Location = new Point(115, 221);
            btnsum.Name = "btnsum";
            btnsum.Size = new Size(31, 30);
            btnsum.TabIndex = 8;
            btnsum.Text = "+";
            btnsum.UseVisualStyleBackColor = false;
            btnsum.Click += Operator_Click;
            // 
            // btnsub
            // 
            btnsub.BackColor = Color.White;
            btnsub.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsub.Location = new Point(161, 223);
            btnsub.Name = "btnsub";
            btnsub.Size = new Size(31, 29);
            btnsub.TabIndex = 9;
            btnsub.Text = "-";
            btnsub.UseVisualStyleBackColor = false;
            btnsub.Click += Operator_Click;
            // 
            // btnmod
            // 
            btnmod.BackColor = Color.White;
            btnmod.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnmod.Location = new Point(205, 223);
            btnmod.Name = "btnmod";
            btnmod.Size = new Size(31, 28);
            btnmod.TabIndex = 10;
            btnmod.Text = "%";
            btnmod.UseVisualStyleBackColor = false;
            btnmod.Click += Operator_Click;
            // 
            // btn9
            // 
            btn9.BackColor = Color.White;
            btn9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn9.Location = new Point(177, 356);
            btn9.Name = "btn9";
            btn9.Size = new Size(39, 44);
            btn9.TabIndex = 14;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += btnNumber_Click;
            // 
            // btn8
            // 
            btn8.BackColor = Color.White;
            btn8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn8.Location = new Point(132, 358);
            btn8.Name = "btn8";
            btn8.Size = new Size(39, 42);
            btn8.TabIndex = 15;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += btnNumber_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.White;
            button7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.Location = new Point(87, 356);
            button7.Name = "button7";
            button7.Size = new Size(39, 44);
            button7.TabIndex = 16;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = false;
            button7.Click += btnNumber_Click;
            // 
            // btn2
            // 
            btn2.BackColor = Color.White;
            btn2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn2.Location = new Point(132, 267);
            btn2.Name = "btn2";
            btn2.Size = new Size(39, 36);
            btn2.TabIndex = 17;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += btnNumber_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.White;
            btn1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.Location = new Point(87, 267);
            btn1.Name = "btn1";
            btn1.Size = new Size(39, 39);
            btn1.TabIndex = 18;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += btnNumber_Click;
            // 
            // btn4
            // 
            btn4.BackColor = Color.White;
            btn4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn4.Location = new Point(87, 310);
            btn4.Name = "btn4";
            btn4.Size = new Size(39, 42);
            btn4.TabIndex = 19;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += btnNumber_Click;
            // 
            // btn5
            // 
            btn5.BackColor = Color.White;
            btn5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn5.Location = new Point(132, 312);
            btn5.Name = "btn5";
            btn5.Size = new Size(39, 40);
            btn5.TabIndex = 20;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += btnNumber_Click;
            // 
            // btn6
            // 
            btn6.BackColor = Color.White;
            btn6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn6.Location = new Point(177, 311);
            btn6.Name = "btn6";
            btn6.Size = new Size(39, 41);
            btn6.TabIndex = 21;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += btnNumber_Click;
            // 
            // btn3
            // 
            btn3.BackColor = Color.White;
            btn3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn3.Location = new Point(177, 267);
            btn3.Name = "btn3";
            btn3.Size = new Size(39, 40);
            btn3.TabIndex = 22;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += btnNumber_Click;
            // 
            // btndot
            // 
            btndot.BackColor = Color.White;
            btndot.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndot.Location = new Point(87, 404);
            btndot.Name = "btndot";
            btndot.Size = new Size(39, 44);
            btndot.TabIndex = 23;
            btndot.Text = ".";
            btndot.UseVisualStyleBackColor = false;
            btndot.Click += btndot_Click;
            // 
            // btn0
            // 
            btn0.BackColor = Color.White;
            btn0.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn0.Location = new Point(132, 404);
            btn0.Name = "btn0";
            btn0.Size = new Size(39, 44);
            btn0.TabIndex = 24;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += btnNumber_Click;
            // 
            // btnequal
            // 
            btnequal.BackColor = Color.White;
            btnequal.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnequal.Location = new Point(222, 404);
            btnequal.Name = "btnequal";
            btnequal.Size = new Size(39, 43);
            btnequal.TabIndex = 25;
            btnequal.Text = "=";
            btnequal.UseVisualStyleBackColor = false;
            btnequal.Click += btnequal_Click;
            // 
            // btnc
            // 
            btnc.BackColor = Color.White;
            btnc.Font = new Font("Stencil", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnc.Location = new Point(222, 268);
            btnc.Name = "btnc";
            btnc.Size = new Size(39, 132);
            btnc.TabIndex = 26;
            btnc.Text = "clear";
            btnc.UseVisualStyleBackColor = false;
            btnc.Click += btnc_Click;
            // 
            // btnNegate
            // 
            btnNegate.BackColor = Color.White;
            btnNegate.Font = new Font("Stencil", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNegate.Location = new Point(177, 406);
            btnNegate.Name = "btnNegate";
            btnNegate.Size = new Size(39, 43);
            btnNegate.TabIndex = 27;
            btnNegate.Text = "+/-";
            btnNegate.UseVisualStyleBackColor = false;
            btnNegate.Click += btnNegate_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Elephant", 23.9999962F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Gray;
            label4.Location = new Point(19, 23);
            label4.Name = "label4";
            label4.Size = new Size(298, 41);
            label4.TabIndex = 28;
            label4.Text = "CALCULATOT";
            // 
            // Calculate
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(342, 464);
            Controls.Add(label4);
            Controls.Add(btnNegate);
            Controls.Add(btnc);
            Controls.Add(btnequal);
            Controls.Add(btn0);
            Controls.Add(btndot);
            Controls.Add(btn3);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(button7);
            Controls.Add(btn8);
            Controls.Add(btn9);
            Controls.Add(btnmod);
            Controls.Add(btnsub);
            Controls.Add(btnsum);
            Controls.Add(btndivide);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtvalue2);
            Controls.Add(txtOutput);
            Controls.Add(txtvalue1);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Calculate";
            Text = "Calculate";
            Load += calculate_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtvalue1;
        private TextBox txtOutput;
        private TextBox txtvalue2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private Button btndivide;
        private Button btnsum;
        private Button btnsub;
        private Button btnmod;
        private Button btn9;
        private Button btn8;
        private Button button7;
        private Button btn2;
        private Button btn1;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn3;
        private Button btndot;
        private Button btn0;
        private Button btnequal;
        private Button btnc;
        private Button btnNegate;
        private Label label4;
    }
}