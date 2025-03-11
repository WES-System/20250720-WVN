namespace Tiering
{
    partial class setting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(setting));
            this.label1 = new System.Windows.Forms.Label();
            this.IP = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Port = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.data2 = new System.Windows.Forms.TextBox();
            this.data1 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dz2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dz1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.end3 = new System.Windows.Forms.TextBox();
            this.start4 = new System.Windows.Forms.TextBox();
            this.end1 = new System.Windows.Forms.TextBox();
            this.start2 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.endOOB = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.end2 = new System.Windows.Forms.TextBox();
            this.start5 = new System.Windows.Forms.TextBox();
            this.start3 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.start1 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.model2 = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.model = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.save = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.oobmodel = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(28, 27);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "UR的IP";
            // 
            // IP
            // 
            this.IP.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.IP.Location = new System.Drawing.Point(92, 25);
            this.IP.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.IP.Name = "IP";
            this.IP.Size = new System.Drawing.Size(117, 29);
            this.IP.TabIndex = 1;
            this.IP.TextChanged += new System.EventHandler(this.IP_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Port);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.IP);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox1.Location = new System.Drawing.Point(19, 9);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(543, 63);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "与UR的modbus连接";
            // 
            // Port
            // 
            this.Port.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Port.Location = new System.Drawing.Point(400, 25);
            this.Port.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Port.Name = "Port";
            this.Port.Size = new System.Drawing.Size(117, 29);
            this.Port.TabIndex = 1;
            this.Port.TextChanged += new System.EventHandler(this.Port_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(318, 28);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "UR的Port";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.data2);
            this.groupBox2.Controls.Add(this.data1);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.dz2);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.dz1);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox2.Location = new System.Drawing.Point(19, 75);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(543, 93);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "modbus数据设置";
            // 
            // data2
            // 
            this.data2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.data2.Location = new System.Drawing.Point(400, 56);
            this.data2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.data2.Name = "data2";
            this.data2.Size = new System.Drawing.Size(117, 29);
            this.data2.TabIndex = 1;
            this.data2.TextChanged += new System.EventHandler(this.data2_TextChanged);
            // 
            // data1
            // 
            this.data1.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.data1.Location = new System.Drawing.Point(400, 19);
            this.data1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.data1.Name = "data1";
            this.data1.Size = new System.Drawing.Size(117, 29);
            this.data1.TabIndex = 1;
            this.data1.TextChanged += new System.EventHandler(this.data1_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(302, 60);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "modbus值";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(303, 23);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "modbus值";
            // 
            // dz2
            // 
            this.dz2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dz2.Location = new System.Drawing.Point(139, 56);
            this.dz2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dz2.Name = "dz2";
            this.dz2.Size = new System.Drawing.Size(117, 29);
            this.dz2.TabIndex = 1;
            this.dz2.TextChanged += new System.EventHandler(this.dz2_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(18, 58);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "modbus地址";
            // 
            // dz1
            // 
            this.dz1.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.dz1.Location = new System.Drawing.Point(139, 19);
            this.dz1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dz1.Name = "dz1";
            this.dz1.Size = new System.Drawing.Size(117, 29);
            this.dz1.TabIndex = 1;
            this.dz1.TextChanged += new System.EventHandler(this.dz1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(18, 23);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "modbus地址";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.oobmodel);
            this.groupBox3.Controls.Add(this.label17);
            this.groupBox3.Controls.Add(this.end3);
            this.groupBox3.Controls.Add(this.start4);
            this.groupBox3.Controls.Add(this.end1);
            this.groupBox3.Controls.Add(this.start2);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.endOOB);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.end2);
            this.groupBox3.Controls.Add(this.start5);
            this.groupBox3.Controls.Add(this.start3);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.start1);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.model2);
            this.groupBox3.Controls.Add(this.label22);
            this.groupBox3.Controls.Add(this.model);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox3.Location = new System.Drawing.Point(19, 171);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Size = new System.Drawing.Size(543, 242);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "AGV相关配置";
            // 
            // end3
            // 
            this.end3.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.end3.Location = new System.Drawing.Point(405, 154);
            this.end3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.end3.Name = "end3";
            this.end3.Size = new System.Drawing.Size(117, 26);
            this.end3.TabIndex = 1;
            this.end3.TextChanged += new System.EventHandler(this.end3_TextChanged);
            // 
            // start4
            // 
            this.start4.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.start4.Location = new System.Drawing.Point(405, 86);
            this.start4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.start4.Name = "start4";
            this.start4.Size = new System.Drawing.Size(117, 26);
            this.start4.TabIndex = 1;
            this.start4.TextChanged += new System.EventHandler(this.start4_TextChanged);
            // 
            // end1
            // 
            this.end1.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.end1.Location = new System.Drawing.Point(405, 120);
            this.end1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.end1.Name = "end1";
            this.end1.Size = new System.Drawing.Size(117, 26);
            this.end1.TabIndex = 1;
            this.end1.TextChanged += new System.EventHandler(this.end1_TextChanged);
            // 
            // start2
            // 
            this.start2.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.start2.Location = new System.Drawing.Point(405, 52);
            this.start2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.start2.Name = "start2";
            this.start2.Size = new System.Drawing.Size(117, 26);
            this.start2.TabIndex = 1;
            this.start2.TextChanged += new System.EventHandler(this.start2_TextChanged);
            // 
            // label15
            // 
            this.label15.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label15.Location = new System.Drawing.Point(292, 155);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(97, 18);
            this.label15.TabIndex = 0;
            this.label15.Text = "8J架位的地码";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // endOOB
            // 
            this.endOOB.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.endOOB.Location = new System.Drawing.Point(145, 191);
            this.endOOB.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.endOOB.Name = "endOOB";
            this.endOOB.Size = new System.Drawing.Size(117, 26);
            this.endOOB.TabIndex = 1;
            this.endOOB.TextChanged += new System.EventHandler(this.endOOB_TextChanged);
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label11.Location = new System.Drawing.Point(292, 86);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(97, 18);
            this.label11.TabIndex = 0;
            this.label11.Text = "4号货架的地码";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // end2
            // 
            this.end2.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.end2.Location = new System.Drawing.Point(145, 154);
            this.end2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.end2.Name = "end2";
            this.end2.Size = new System.Drawing.Size(117, 26);
            this.end2.TabIndex = 1;
            this.end2.TextChanged += new System.EventHandler(this.end2_TextChanged);
            // 
            // start5
            // 
            this.start5.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.start5.Location = new System.Drawing.Point(145, 120);
            this.start5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.start5.Name = "start5";
            this.start5.Size = new System.Drawing.Size(117, 26);
            this.start5.TabIndex = 1;
            this.start5.TextChanged += new System.EventHandler(this.start5_TextChanged);
            // 
            // start3
            // 
            this.start3.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.start3.Location = new System.Drawing.Point(145, 86);
            this.start3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.start3.Name = "start3";
            this.start3.Size = new System.Drawing.Size(117, 26);
            this.start3.TabIndex = 1;
            this.start3.TextChanged += new System.EventHandler(this.start3_TextChanged);
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label14.Location = new System.Drawing.Point(292, 121);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(97, 18);
            this.label14.TabIndex = 0;
            this.label14.Text = "5679架位的地码";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label16.Location = new System.Drawing.Point(16, 195);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(107, 18);
            this.label16.TabIndex = 0;
            this.label16.Text = "OOB的地码";
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label12.Location = new System.Drawing.Point(16, 124);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(107, 18);
            this.label12.TabIndex = 0;
            this.label12.Text = "5号货架的地码";
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label13.Location = new System.Drawing.Point(16, 158);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(107, 18);
            this.label13.TabIndex = 0;
            this.label13.Text = "8K架位的地码";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(292, 53);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 18);
            this.label7.TabIndex = 0;
            this.label7.Text = "2号货架的地码";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label8.Location = new System.Drawing.Point(16, 90);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(107, 18);
            this.label8.TabIndex = 0;
            this.label8.Text = "3号货架的地码";
            // 
            // start1
            // 
            this.start1.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.start1.Location = new System.Drawing.Point(145, 52);
            this.start1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.start1.Name = "start1";
            this.start1.Size = new System.Drawing.Size(117, 26);
            this.start1.TabIndex = 1;
            this.start1.TextChanged += new System.EventHandler(this.start1_TextChanged);
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label9.Location = new System.Drawing.Point(16, 56);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(107, 18);
            this.label9.TabIndex = 0;
            this.label9.Text = "1号货架的地码";
            // 
            // model2
            // 
            this.model2.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.model2.Location = new System.Drawing.Point(405, 19);
            this.model2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.model2.Name = "model2";
            this.model2.Size = new System.Drawing.Size(117, 26);
            this.model2.TabIndex = 1;
            this.model2.TextChanged += new System.EventHandler(this.model_TextChanged);
            // 
            // label22
            // 
            this.label22.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label22.Location = new System.Drawing.Point(292, 20);
            this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(97, 18);
            this.label22.TabIndex = 0;
            this.label22.Text = "补车任务模板2";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // model
            // 
            this.model.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.model.Location = new System.Drawing.Point(145, 19);
            this.model.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.model.Name = "model";
            this.model.Size = new System.Drawing.Size(117, 26);
            this.model.TabIndex = 1;
            this.model.TextChanged += new System.EventHandler(this.model_TextChanged);
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.Location = new System.Drawing.Point(16, 23);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(107, 18);
            this.label10.TabIndex = 0;
            this.label10.Text = "发车任务模板1";
            // 
            // save
            // 
            this.save.FlatAppearance.BorderSize = 0;
            this.save.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.save.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.save.Location = new System.Drawing.Point(414, 438);
            this.save.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(119, 34);
            this.save.TabIndex = 6;
            this.save.Text = "保存";
            this.save.UseVisualStyleBackColor = true;
            this.save.Click += new System.EventHandler(this.save_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button1.Location = new System.Drawing.Point(40, 438);
            this.button1.Margin = new System.Windows.Forms.Padding(1);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(119, 34);
            this.button1.TabIndex = 7;
            this.button1.Text = "架位分类信息";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(227, 438);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(119, 34);
            this.button2.TabIndex = 8;
            this.button2.Text = "更改密码";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label17
            // 
            this.label17.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label17.Location = new System.Drawing.Point(292, 195);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(97, 18);
            this.label17.TabIndex = 2;
            this.label17.Text = "OOB任务模板";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // oobmodel
            // 
            this.oobmodel.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.oobmodel.Location = new System.Drawing.Point(405, 191);
            this.oobmodel.Margin = new System.Windows.Forms.Padding(2);
            this.oobmodel.Name = "oobmodel";
            this.oobmodel.Size = new System.Drawing.Size(117, 26);
            this.oobmodel.TabIndex = 3;
            this.oobmodel.TextChanged += new System.EventHandler(this.oobmodel_TextChanged);
            // 
            // setting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(618, 504);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.save);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "setting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "参数设置";
            this.Load += new System.EventHandler(this.setting_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox IP;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox Port;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox data1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox dz1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox data2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox dz2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox start1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox model;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox start4;
        private System.Windows.Forms.TextBox start2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox start5;
        private System.Windows.Forms.TextBox start3;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox end3;
        private System.Windows.Forms.TextBox end1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox end2;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button save;
        private System.Windows.Forms.TextBox endOOB;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox model2;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox oobmodel;
        private System.Windows.Forms.Label label17;
    }
}