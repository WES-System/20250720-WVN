using HslCommunication.ModBus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using Tiering.View;
using XW.Framework.LoginSystem.Views;

namespace Tiering
{
    public partial class setting : Form
    {
        public setting()
        {
            InitializeComponent();
        }

        List<TieringXMLmodel> list = Tiering_Frm.readXML();
        private static ModbusTcpNet busTcpClient = null;

        private void setting_Load(object sender, EventArgs e)
        {
            #region 将读取到的数据显示到界面文本框
            IP.Text = list[0].URip;
            Port.Text = list[0].URport;
            dz1.Text = list[0].txtdz1;
            data1.Text = list[0].txtdata1;
            dz2.Text = list[0].txtdz2;
            data2.Text = list[0].txtdata2;
            model.Text = list[0].AGVmodel;
            start1.Text = list[0].code1agv;
            start2.Text = list[0].code2agv;
            start3.Text = list[0].code3agv;
            start4.Text = list[0].code4agv;
            start5.Text = list[0].code5agv;
            end1.Text = list[0].end567;
            end2.Text = list[0].end8;
            end3.Text = list[0].end9;
            endOOB.Text = list[0].endOOB;
            oobmodel.Text = list[0].AGVOOBmodel;
            //kstart1.Text = list[0].KStart1;
            //kstart2.Text = list[0].KStart2;
            //kstart3.Text = list[0].KStart3;
            //kstart4.Text = list[0].KStart4;
            //kstart5.Text = list[0].KStart5;
            model2.Text = list[0].AGVmodel2;
            #endregion
        }

        #region 文本框里的值改变后赋值给List<TieringXMLmodel>对象
        private void IP_TextChanged(object sender, EventArgs e)
        {
            list[0].URip = IP.Text;
        }
        private void Port_TextChanged(object sender, EventArgs e)
        {
            list[0].URport = Port.Text;
        }
        private void dz1_TextChanged(object sender, EventArgs e)
        {
            list[0].txtdz1 = dz1.Text;
        }
        private void data1_TextChanged(object sender, EventArgs e)
        {
            list[0].txtdata1 = data1.Text;
        }
        private void dz2_TextChanged(object sender, EventArgs e)
        {
            list[0].txtdz2 = dz2.Text;
        }
        private void data2_TextChanged(object sender, EventArgs e)
        {
            list[0].txtdata2 = data2.Text;
        }
        private void model_TextChanged(object sender, EventArgs e)
        {
            list[0].AGVmodel = model.Text;
        }
        private void start1_TextChanged(object sender, EventArgs e)
        {
            list[0].code1agv = start1.Text;
        }
        private void start2_TextChanged(object sender, EventArgs e)
        {
            list[0].code2agv = start2.Text;
        }
        private void start3_TextChanged(object sender, EventArgs e)
        {
            list[0].code3agv = start3.Text;
        }

        private void start4_TextChanged(object sender, EventArgs e)
        {
            list[0].code4agv = start4.Text;
        }

        private void start5_TextChanged(object sender, EventArgs e)
        {
            list[0].code5agv = start5.Text;
        }

        private void end1_TextChanged(object sender, EventArgs e)
        {
            list[0].end567 = end1.Text;
        }

        private void end2_TextChanged(object sender, EventArgs e)
        {
            list[0].end8 = end2.Text;
        }

        private void end3_TextChanged(object sender, EventArgs e)
        {
            list[0].end9 = end3.Text;
        }

        private void endOOB_TextChanged(object sender, EventArgs e)
        {
            list[0].endOOB = endOOB.Text;
        }

        private void oobmodel_TextChanged(object sender, EventArgs e)
        {
            list[0].AGVOOBmodel = oobmodel.Text;
        }

        #endregion

        private void save_Click(object sender, EventArgs e)
        {
            save_re();
            Tiering_Frm.writeXML(list);
            Tiering_Frm.LOGGER();
            this.Close();
        }

        public void save_re()
        {
            Tiering_Frm.txtIP = IP.Text;
            Tiering_Frm.txtPort = Port.Text;
            Tiering_Frm.txtdz1 = dz1.Text;
            Tiering_Frm.txtdata1 = data1.Text;
            Tiering_Frm.txtdz2 = dz2.Text;
            Tiering_Frm.txtdata2 = data2.Text;
            Tiering_Frm.model = model.Text;
            Tiering_Frm.start1 = start1.Text;
            Tiering_Frm.start2 = start2.Text;
            Tiering_Frm.start3 = start3.Text;
            Tiering_Frm.start4 = start4.Text;
            Tiering_Frm.start5 = start5.Text;
            Tiering_Frm.end1 = end1.Text;
            Tiering_Frm.end2 = end2.Text;
            Tiering_Frm.end3 = end3.Text;
            Tiering_Frm.endOOB = endOOB.Text;
            //Tiering_Frm.kstart1 = kstart1.Text;
            //Tiering_Frm.kstart2 = kstart2.Text;
            //Tiering_Frm.kstart3 = kstart3.Text;
            //Tiering_Frm.kstart4 = kstart4.Text;
            //Tiering_Frm.kstart5 = kstart5.Text;
            Tiering_Frm.oobmodel = oobmodel.Text;
            Tiering_Frm.model2 = model2.Text;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            TV local = TV.TVLocationGet();//创建一个架位配置窗体
            local.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PasswordForm loginForm = new PasswordForm();
            //Login_Form login = new Login_Form();
            // DialogResult result = login.ShowDialog();
            loginForm.ShowDialog();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        
    }
}
