using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using log4net;
using log4net.Layout;
using log4net.Core;
using log4net.Appender;
using TcpServer;
using System.Configuration;
using Models;
using LitJson;
using DBModels;
using HslCommunication.ModBus;
using HslCommunication;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.IO;
using Tiering.View;
using Tiering.Helper;
using AGVDispachingServer;
using HttpServer;
using Communication;
using XW.Framework.LoginSystem.Views;
using System.Diagnostics;
using System.Collections.Concurrent;
using Sunny.UI;

namespace Tiering
{
    public partial class Tiering_Frm : UIForm
    {
        System.Timers.Timer DelayTimer1 { get; set; } //设置计时器，防止短时间内重复触发
        System.Timers.Timer DelayTimer2 { get; set; }
        System.Timers.Timer DelayTimer3 { get; set; }
        System.Timers.Timer DelayTimer4 { get; set; }
        System.Timers.Timer DelayTimer5 { get; set; }

        #region 设置变量
        public const string pwd = "gONOhWjwLGCON3rrgxPhhA==";       //权限密码为“wistronweihu”


        //modbus系列变量
        public static string txtdz1 = "0";          //modbus地址
        public static string txtdz2 = "0";          //modbus地址
        public static string txtdata1 = "0";        //往modbus地址里要发送的数据
        public static string txtdata2 = "0";        //往modbus地址里要发送的数据
        public static string txtIP = "0";           //连接的modbus的IP
        public static string txtPort = "0";         //连接modbus的端口

        public static string txtvalue = "null";         //发送手臂寄存器值，1表示入库机台靠前的3个位置，5表示oob机台用靠前的3个位置

        public static string TVLocation1 = "null";         //写入架位信息
        public static string TVLocation2 = "null;";         //写入架位信息
        public static string TVLocation3 = "null";         //写入架位信息
        public static string TVLocation4 = "null";         //写入架位信息
        public static string TVLocation5 = "null";         //写入架位信息


        //private Tiering.zycWeb.WebService wb = new Tiering.zycWeb.WebService();
        private ServiceReference.WebServiceSoapClient soapClient = new ServiceReference.WebServiceSoapClient();
        //bool变量控制“控制AGV”“虚拟变量”“使用外箱检测结果”的是与否
        /// <summary>
        /// bool变量控制是否接收外箱值的影响
        /// </summary>
        public static bool isUserOutBoxInspectResult = false;                      //
        /// <summary>
        /// bool变量控制是否使用模拟数据
        /// </summary>
        public static bool isRobotTest = false;
        /// <summary>
        /// bool变量控制是否使用AGV发车
        /// </summary>
        public static bool isUseAGV = true;
        //AGV系列变量
        public static string statecode = "null";              //记录上一趟满车停止的位置所对应的空车起始位置，

        public static string model = "null";                      //任务模板1    自动发车
        public static string model2 = "null";                      //任务模板2   自动补货架
        public static string oobmodel = "null";                      //任务模板3   OOB自动发车

        public static string AA6 = "E01CPRK";         //手动发车前缀        手动发车
        public static string AA7 = "E01CPRK1";         //手动补空货架前缀    手动补货架
        public static string C01 = "C01";         //OOB发车前缀
        public static string OOBType = "E01OOB3";         //OOB


        public static string start1 = "null";                      //1号台车地码
        public static string end1 = "null";                        //567架位满车任务终点
        public static string start2 = "null";                      //2号台车地码
        public static string end2 = "null";                        //8架位满车任务终点

        public static string start3 = "null";                      //3号台车地码
        public static string end3 = "null";                        //9架位满车任务终点

        public static string start4 = "null";                      //4号台车地码
        public static string endOOB = "null";                        //OOB架位满车任务终点
                                                                     //5号台车地码
        public static string start5 = "null";
        ///<summary>
        /// 567架位空车任务起点
        ///</summary>
        public static string kstart1 = "DW1";
        public static string kstart2 = "DW1";                       //8架位空车任务起点
        public static string kstart3 = "null";                        //9架位空车任务起点
        public static string kstart4 = "DW1";                      //OOB架位空车任务起点
        public static string kstart5 = "DW1";                      //stoin架位空车任务起点



        //public static int OKCount = 0;                    //计数器，记录ok的数量
        //public static int NGCount = 0;                    //计数器，记录NG的数量
        //public static int Count5679 = 0;                    //计数器，记录567架位的数量
        //public static int Count08K = 0;                    //计数器，记录08架位的数量
        //public static int Count08J = 0;                    //计数器，记录09架位的数量
        //public static int CountOOB = 0;                    //计数器，记录OOB架位的数量

        public static string ContinueTaskCode;                        //临时存储任务编号

        //监听状态
        private bool IsEnable = false;
        private static ILog _logger = LogManager.GetLogger("Tiering_Frm");
        private static ILog A_logger = LogManager.GetLogger("agvstate");//单独显示agv状态日志
        private TcpIpServer _mServer;
        private TcpIpServer _robotServer;
        private TcpIpServer _mServer1;
        private int _port;
        private IDictionary<string, LocalEndclient> _localEndclients;
        private IDictionary<string, LocalEndclient> _robotEndclients;
        private IDictionary<string, LocalEndclient> _localEndclients1;
        private Configuration _cfa = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        private static IDictionary<string, AGVTaskStatus> _agvTaskStatus = new Dictionary<string, AGVTaskStatus>();
        //读取配置的架位信息
        string _local1 = ConfigurationManager.AppSettings["TVLocation1"];
        string _local2 = ConfigurationManager.AppSettings["TVLocation2"];
        string _local3 = ConfigurationManager.AppSettings["TVLocation3"];
        string _local4 = ConfigurationManager.AppSettings["TVLocation4"];
        string _local5 = ConfigurationManager.AppSettings["TVLocation5"];


        //初始化类
        private static ModbusTcpNet busTcpClient = null;
        private List<string> SerialNumbers = new List<string>();
        private List<string> OutBoxSerialNumbers = new List<string>();
        //private List<string> OutBoxSerialNumbers = new List<string>();
        /// <summary>
        /// 称重贴标条码队列集合
        /// </summary>
        //private Queue<string> produceSN = new Queue<string>();
        /// <summary>
        /// 码垛可用条码
        /// </summary>
        //private Queue<string> usableCodes = new Queue<string>();
        /// <summary>
        /// 外箱队列集合
        /// </summary>
        //private Queue<string> outBoxInspectResults = new Queue<string>();
        //private List<string> outBoxInspectResults = new List<string>();

        #endregion

        public Tiering_Frm()
        {
            InitializeComponent();
            _logger.Info("打开软件！");
        }
        SocketTcpClient SocketCom { get; set; }
        private void SocketClientInit()
        {
            //实例化传参
            SocketCom = new SocketTcpClient("10.60.209.53", Convert.ToInt32(8188));//服务器ip10.60.209.53 
            //SocketCom = new SocketTcpClient("10.60.140.120", Convert.ToInt32(8188));//本机ip 10.60.140.120
            //订阅Socket通讯链接状态事件
            SocketCom.ConnectedEvent += SocketCom_ConnectedEvent;
            //订阅Socket通讯接收状态事件：
            SocketCom.ReceiveEvent += SocketCom_ReceiveEvent;
            SocketCom.LoggerEvent += (arg1, arg2) => { _logger.Info(arg2); };
            SocketCom.ErrorEvent += (arg1, arg2) => { _logger.Info(arg2); };
        }
        private void SocketCom_ConnectedEvent(SocketTcpClient arg1, SocketTcpClient.ConnectedEventArgs arg2)
        {
            _logger.Info($"中转服务器连接成功");
        }

        private void SocketCom_ReceiveEvent(SocketTcpClient arg1, SocketTcpClient.ReceiveEventArgs arg2)
        {

            kstart1 = arg1.CutOutStr(arg2.Message, "#", "#");//  接收信息 减去首尾字符   
            _logger.Info($"接收到地码起点" + kstart1);
            if (string.IsNullOrEmpty(kstart1))//字符串为空，或者不为地码信息无效字符
            {
                _logger?.Error($"传入格式为空，{kstart1 }非地码信息！");
                kstart1 = "DW1";
                return;
            }

            kstart2 = kstart1;
            kstart3 = kstart1;

        }


        private void Tiering_Frm_Load(object sender, EventArgs e)
        {
            #region 创建计时器
            //创建计时器，5分钟之内不能创建重复的任务 //每次延时180s后，停止计时等下一次触发
            DelayTimer1 = new System.Timers.Timer
            {
                Interval = 240000,
            };
            DelayTimer1.Elapsed += (x, xx) =>
            {
                DelayTimer1.Stop();
            };
            //创建计时器，5分钟之内不能创建重复的任务//每次延时180s后，停止计时等下一次触发
            DelayTimer2 = new System.Timers.Timer
            {
                Interval = 240000,
            };

            DelayTimer2.Elapsed += (x, xx) =>
            {
                DelayTimer2.Stop();
            };
            //创建计时器，5分钟之内不能创建重复的任务//每次延时300s后，停止计时等下一次触发
            DelayTimer3 = new System.Timers.Timer
            {
                Interval = 240000,
            };
            DelayTimer3.Elapsed += (x, xx) => { DelayTimer3.Stop(); };
            //创建计时器，5分钟之内不能创建重复的任务//每次延时300s后，停止计时等下一次触发
            DelayTimer4 = new System.Timers.Timer
            {
                Interval = 240000,
            };
            DelayTimer4.Elapsed += (x, xx) =>
            {
                DelayTimer4.Stop();
            };
            //创建计时器，5分钟之内不能创建重复的任务//每次延时300s后，停止计时等下一次触发
            DelayTimer5 = new System.Timers.Timer
            {
                Interval = 240000,
            };
            DelayTimer5.Elapsed += (x, xx) => { DelayTimer5.Stop(); };
            #endregion
            LogInit();                      //日志输出界面初始化
            _logger.Info("开始初始化");
            //SocketClientInit();
            TCP_CommunicationInit();     // 条码 TCP服务初始化
            RobotTCP_CommunicationInit();//UR TCP服务初始化
            TCP1_CommunicationInit();               //与UR和外箱检测机的TCP通讯
            #region 读取配置文件
            List<TieringXMLmodel> list = readXML();
            txtIP = list[0].URip;
            txtPort = list[0].URport;
            txtdz1 = list[0].txtdz1;
            txtdata1 = list[0].txtdata1;
            txtdz2 = list[0].txtdz2;
            txtdata2 = list[0].txtdata2;
            model = list[0].AGVmodel;
            start1 = list[0].code1agv;
            start2 = list[0].code2agv;
            start3 = list[0].code3agv;
            start4 = list[0].code4agv;
            start5 = list[0].code5agv;
            end1 = list[0].end567;
            end2 = list[0].end8;
            end3 = list[0].end9;
            endOOB = list[0].endOOB;
            kstart1 = list[0].KStart1;
            kstart2 = list[0].KStart2;
            kstart3 = list[0].KStart3;
            kstart4 = list[0].KStart4;
            kstart5 = list[0].KStart5;
            model2 = list[0].AGVmodel2;
            txtvalue = list[0].Txtvalue;
            oobmodel = list[0].AGVOOBmodel;
            //新增
            AA6 = IniHelper.INIGetStringValue(Global.gApplicationDirectory, Global.AGV, "TaskType1", "AA6");
            AA7 = IniHelper.INIGetStringValue(Global.gApplicationDirectory, Global.AGV, "TaskType2", "AA7");
            OOBType = IniHelper.INIGetStringValue(Global.gApplicationDirectory, Global.AGV, "OOBType", "E01OOB3");

            Global.TYPE = IniHelper.INIGetStringValue(Global.gApplicationDirectory, Global.AGV, "TYPE", "SITE");
            Global.ThreadTime = int.Parse(IniHelper.INIGetStringValue(Global.gApplicationDirectory, Global.Section, "RunTime", "1000"));
            //buttontxtchange();
            try
            {
                connect_modbus();
                Task.Run(() => { 
                    soapClient.Open(); 
                    soapClient.CheckRoute("SA00024CSAN0B5515002", "SN"); 
                    FUNC_WHLCSRACK("SA00024CSAN0B5515002"); });
            }
            catch (Exception ex)
            {
                _logger.Error("窗体加载访问CheckRoute异常，请检查网络或者联系MIS" + ex.Message);
            }



            #endregion

            UpdateFormUI();
        }

        private void buttontxtchange()
        {
            if (txtvalue == "1")
            {
                //button1.Text = "1号oob";
                button3.Text = "3号oob";
                button18.Text = "入库机台优先";
                button18.BackColor = Color.Green;
                button2.Text = "2号发车";
                button4.Text = "4号发车";
                button5.Text = "5号发车";
            }
            else if (txtvalue == "5")
            {
                button1.Text = "1号发车";
                button3.Text = "3号发车";

                button18.Text = "oob机台优先";

                button18.BackColor = Color.GreenYellow;
                button2.Text = "2号oob";
                button4.Text = "4号oob";
                button5.Text = "5号oob";
            }
        }

        /// <summary>
        /// SN显示
        /// </summary>
        private void UpdateFormUI()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    Thread.Sleep(Global.ThreadTime);
                    UpdateSerialNumbers();
                }
            });
        }

        private void UpdateSerialNumbers()
        {
            try
            {
                if (listBox_Codes.Items.Count > 0)
                {
                    listBox_Codes.BeginInvoke(new MethodInvoker(delegate { listBox_Codes.Items.Clear(); }));
                }
                if (SerialNumbers.Count > 0)
                {
                    foreach (var item in SerialNumbers)
                    {
                        listBox_Codes.BeginInvoke(new MethodInvoker(delegate { listBox_Codes.Items.Add(item); }));
                    }
                }

                if (listBox_OutBoxResult.Items.Count > 0)
                {
                    listBox_OutBoxResult.BeginInvoke(new MethodInvoker(delegate { listBox_OutBoxResult.Items.Clear(); }));
                }
                if (OutBoxSerialNumbers.Count > 0)
                {
                    foreach (var item in OutBoxSerialNumbers)
                    {
                        listBox_OutBoxResult.BeginInvoke(new MethodInvoker(delegate { listBox_OutBoxResult.Items.Add(item); }));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("SN更新错误：" + ex.Message);
            }

        }

        private void RobotTCP_CommunicationInit()
        {
            _robotEndclients = new Dictionary<string, LocalEndclient>();
            string SeverPortstr = "8888";
            bool Parseflag = int.TryParse(SeverPortstr, out _port);
            if (Parseflag != true)
            {
                _logger.Error("配置ServerPort数据出错，请检查！");
            }
            _robotServer = new TcpIpServer(_port, Encoding.Default);
            _robotServer.ConnectEventHandler += _robotServer_ConnectEventHandler;
            _robotServer.DisconnectEventHandler += _robotServer_DisconnectEventHandler;
            _robotServer.ReceiveEventHandler += _robotServer_ReceiveEventHandler;
            _logger.Info($"端口{_port}开始监听。");
        }

        private void _robotServer_ReceiveEventHandler(TcpIpServer Mserver, LocalEndclient _robotClient)
        {
            try
            {
                string MsgFromClient = _robotClient.ReceiveMsg;

                _logger.Info($"8888端口接收到{_robotClient.IP}信息：{MsgFromClient}");

                if (GlobalRes.IsJson(MsgFromClient))
                {
                    _logger.Error($"{_robotClient.IP}传入信息格式错误");
                    return;
                }
                if (string.IsNullOrEmpty(MsgFromClient))
                {
                    _logger.Error($"{_robotClient.IP}传入格式错误，{MsgFromClient}不能为空！");
                    return;
                }
                if (MsgFromClient.Length > 4 && MsgFromClient.Contains("star"))
                {
                    _logger.Error($"传入通讯格式错误：{MsgFromClient}！");
                    MsgFromClient = "star";
                }
                switch (MsgFromClient)
                {
                    #region 发车指令
                    case "11":
                        //string[] pushCode11 = new string[]
                        //{
                        //    start1,
                        //    end1,
                        //};
                        List<TaskLocation> pushCode11 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start1 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                        };
                        statecode = kstart1;
                        CreateTask(start1 + "AU1", model, pushCode11, 1, "567");
                        _mServer1.SendString("Go #1 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发1号车");

                        break;
                    case "12":
                        //string[] pushCode12 = new string[]
                        //{
                        //    start1,
                        //    end2,
                        //};
                        List<TaskLocation> pushCode12 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start1 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end2 }
                        };
                        CreateTask(start1 + "AU1", model, pushCode12, 1, "8");
                        statecode = kstart2;
                        _mServer1.SendString("Go #1 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发1号车");

                        break;
                    case "13":
                        //string[] pushCode = new string[]
                        //{
                        //    start1,
                        //    end3,
                        //};
                        List<TaskLocation> pushCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start1 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end3 }
                        };
                        CreateTask(start1 + "AU1", model, pushCode, 1, "9");
                        statecode = kstart3;
                        _mServer1.SendString("Go #1 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发1号车");

                        break;
                    case "21":
                        //string[] pushCode21 = new string[]
                        //{
                        //    start2,
                        //    end1,
                        //};
                        List<TaskLocation> pushCode21 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start2 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                        };
                        CreateTask(start2 + "AU2", model, pushCode21, 2, "567");
                        statecode = kstart1;
                        _mServer1.SendString("Go #2 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发2号车");

                        break;
                    case "22":
                        //string[] pushCode22 = new string[]
                        //{
                        //    start2,
                        //    end2,
                        //};
                        List<TaskLocation> pushCode22 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start2 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end2 }
                        };

                        CreateTask(start1 + "AU2", model, pushCode22, 2, "8");
                        statecode = kstart2;
                        _mServer1.SendString("Go #2 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发2号车");

                        break;
                    case "23":
                        //string[] pushCode23 = new string[]
                        //{
                        //    start2,
                        //    end3,
                        //};
                        List<TaskLocation> pushCode23 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start2 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end3 }
                        };
                        CreateTask(start1 + "AU2", model, pushCode23, 2, "9");
                        statecode = kstart3;
                        _mServer1.SendString("Go #2 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发2号车");

                        break;
                    case "25":
                        //string[] pushCode25 = new string[]
                        //{
                        //    start2,
                        //    end1,
                        //};
                        List<TaskLocation> pushCode25 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start2 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                        };
                        CreateTask(start1 + "AU2", model, pushCode25, 2, "9");
                        statecode = kstart3;
                        _mServer1.SendString("Go #2 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发2号车");

                        break;
                    //DAD线oob发车任务模板C01(模板编号)  DAD - 1→OB8 ，DAD - 3→OB8
                    case "3oob":

                        A_logger.Error("请呼叫人工拉走OOB货架");
                        break;

                    case "30":
                        //string[] pushCode30 = new string[]
                        //{
                        //  start3,
                        //        endOOB ,
                        //};
                        List<TaskLocation> pushCode30 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start3 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        };
                        CreateTask(start1 + "AU3", OOBType, pushCode30, 3, "OOB");
                        statecode = kstart3;
                        _mServer1.SendString("Go #3 OK", _robotClient.mSocket);

                        A_logger.Error("自动拉走OOB货架");
                        break;
                    case "31":

                        //string[] pushCode1 = new string[]
                        //{
                        //    start1,
                        //    end1,
                        //};
                        //statecode = kstart1;
                        //CreateTask(start1 + "AU1", model, pushCode1, 1, "OOB");
                        //_mServer1.SendString("Go #1 OK", _robotClient.mSocket);
                        //A_logger.Error($"自动发1号车");

                        //string[] pushCode31 = new string[]
                        //{
                        //    start1,
                        //      endOOB ,
                        //};
                        List<TaskLocation> pushCode31 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start3 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        };
                        CreateTask(start2 + "AU3", OOBType, pushCode31, 3, "567");
                        statecode = kstart1;
                        _mServer1.SendString("Go #3 OK", _robotClient.mSocket);
                        A_logger.Error("自动拉走OOB货架");

                        break;
                    case "32":
                        //string[] pushCode311 = new string[]
                        //{
                        //    start3,
                        //    end1,
                        //};
                        List<TaskLocation> pushCode32 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start3 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        };
                        CreateTask(start1 + "AU3", OOBType, pushCode32, 3, "8");
                        statecode = kstart1;
                        _mServer1.SendString("Go #3 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发2号车");

                        break;
                    case "33":
                        List<TaskLocation> pushCode33 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start3 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        };
                        CreateTask(start1 + "AU3", OOBType, pushCode33, 3, "9");
                        statecode = kstart3;
                        _mServer1.SendString("Go #3 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发3号车");
                        break;

                    case "41":
                        //string[] pushCode41 = new string[]
                        //{
                        //    start4,
                        //    end1,
                        //};
                        List<TaskLocation> pushCode41 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start4 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                        };
                        CreateTask(start1 + "AU4", model, pushCode41, 4, "567");
                        statecode = kstart1;
                        _mServer1.SendString("Go #4 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发4号车");

                        break;
                    case "42":
                        //string[] pushCode42 = new string[]
                        //{
                        //    start4,
                        //    end2,
                        //};
                        List<TaskLocation> pushCode42 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start4 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end2 }
                        };
                        CreateTask(start1 + "AU4", model, pushCode42, 4, "8");
                        statecode = kstart2;
                        _mServer1.SendString("Go #4 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发4号车");

                        break;
                    case "43":
                        //string[] pushCode43 = new string[]
                        //{
                        //    start4,
                        //    end3,
                        //};
                        List<TaskLocation> pushCode43 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start4 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end3 }
                        };
                        CreateTask(start1 + "AU4", model, pushCode43, 4, "9");
                        statecode = kstart3;
                        _mServer1.SendString("Go #4 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发4号车");

                        break;
                    case "45":
                        //string[] pushCode45 = new string[]
                        //{
                        //    start4,
                        //    endOOB,
                        //};
                        //List<TaskLocation> pushCode45 = new List<TaskLocation>
                        //{
                        //    new TaskLocation { seq = 0, type = Global.TYPE, code = start4 },
                        //    new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        //};
                        //CreateTask(start4 + "AU2", "C01", pushCode45, 4, "OOB");
                        //statecode = kstart3;
                        //_mServer1.SendString("Go #4 OK", _robotClient.mSocket);
                        //A_logger.Error($"自动发4号车");

                        break;
                    case "51":
                        //string[] pushCode51 = new string[]
                        //{
                        //    start5,
                        //    end1,
                        //};
                        List<TaskLocation> pushCode51 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start5 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                        };
                        CreateTask(start1 + "AU5", model, pushCode51, 5, "567");
                        statecode = kstart1;
                        _mServer1.SendString("Go #5 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发5号车");

                        break;
                    case "52":
                        //string[] pushCode52 = new string[]
                        //{
                        //    start5,
                        //    end2,
                        //};
                        List<TaskLocation> pushCode52 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start5 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end2 }
                        };
                        CreateTask(start1 + "AU5", model, pushCode52, 5, "8");
                        statecode = kstart2;
                        _mServer1.SendString("Go #5 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发5号车");

                        break;
                    case "53":
                        //string[] pushCode53 = new string[]
                        //{
                        //    start5,
                        //    end3,
                        //};
                        List<TaskLocation> pushCode53 = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start5 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end3 }
                        };
                        CreateTask(start1 + "AU5", model, pushCode53, 5, "9");
                        statecode = kstart3;
                        _mServer1.SendString("Go #5 OK", _robotClient.mSocket);
                        A_logger.Error($"自动发5号车");

                        break;
                    case "55":
                        //string[] pushCode55 = new string[]
                        //{
                        //    start5,
                        //    endOOB,
                        //};
                        //List<TaskLocation> pushCode55 = new List<TaskLocation>
                        //{
                        //    new TaskLocation { seq = 0, type = Global.TYPE, code = start5 },
                        //    new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        //};
                        //CreateTask(start1 + "AU2", "C01", pushCode55, 5, "OOB");
                        //statecode = kstart4;
                        //_mServer1.SendString("Go #5 OK", _robotClient.mSocket);
                        //A_logger.Error($"自动发5号车");

                        break;
                    #endregion

                    #region 发车之后补位 需要增加待命点等待，等待满货料架离开后继续补空箱动作
                    case "1go":
                        if (!DelayTimer1.Enabled)
                        {
                            SocketCom.SendData("#duqu#");//查询可用的台车位置
                            _logger.Info($"查询可用的空台车地码位置");
                            //Thread.Sleep(3000);

                            //string[] code1 = new string[]
                            //{
                            //    statecode,
                            //    start1,
                            //};
                            //code1[0] = kstart1;
                            List<TaskLocation> code1 = new List<TaskLocation>
                            {
                                new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                                new TaskLocation { seq = 1, type = Global.TYPE, code = start1 }
                            };

                            CreateTask(start1 + "1GO", model2, code1, 1, statecode);
                            _mServer1.SendString("Go #1 OK", _robotClient.mSocket);
                            A_logger.Error($"自动补1号货架");
                            DelayTimer1.Start();
                        }
                        else
                        {
                            A_logger.Error($"台车未拉走或任务已存在，创建失败");
                        }
                        break;
                    case "2go":
                        if (!DelayTimer2.Enabled)
                        {
                            SocketCom.SendData("#duqu#");//查询可用的台车位置
                            _logger.Info($"查询可用的空台车地码位置");
                            //Thread.Sleep(3000);
                            //    string[] code2 = new string[]
                            //{
                            //    statecode,
                            //    start2,
                            //};
                            //code2[0] = kstart1;
                            List<TaskLocation> code2 = new List<TaskLocation>
                            {
                                new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                                new TaskLocation { seq = 1, type = Global.TYPE, code = start2 }
                            };
                            CreateTask(start1 + "2GO", model2, code2, 1, statecode);
                            _mServer1.SendString("Go #2 OK", _robotClient.mSocket);
                            A_logger.Error($"自动补2号货架");
                            DelayTimer2.Start();
                        }
                        else
                        {
                            A_logger.Error($"台车未拉走或任务已存在，创建失败");
                        }
                        break;
                    case "3go":
                        if (!DelayTimer3.Enabled)
                        {
                            SocketCom.SendData("#duqu#");//查询可用的台车位置
                            _logger.Info($"查询可用的空台车地码位置");
                            //Thread.Sleep(3000);
                            //    string[] code3 = new string[]
                            //{
                            //    statecode,
                            //    start3,
                            //};
                            //code3[0] = kstart1;
                            List<TaskLocation> code3 = new List<TaskLocation>
                            {
                                new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                                new TaskLocation { seq = 1, type = Global.TYPE, code = start3 }
                            };
                            CreateTask(start1 + "3GO", model2, code3, 1, statecode);
                            _mServer1.SendString("Go #3 OK", _robotClient.mSocket);
                            A_logger.Error($"自动补3号货架");
                            DelayTimer3.Start();
                        }
                        else
                        {
                            A_logger.Error($"台车未拉走或任务已存在，创建失败");
                        }
                        break;
                    case "4go":
                        if (!DelayTimer4.Enabled)
                        {
                            SocketCom.SendData("#duqu#");//查询可用的台车位置
                            _logger.Info($"查询可用的空台车地码位置");
                            //Thread.Sleep(3000);
                            //    string[] code4 = new string[]
                            //{
                            //    statecode,
                            //    start4,
                            //};
                            //    code4[0] = kstart1;
                            List<TaskLocation> code4 = new List<TaskLocation>
                            {
                                new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                                new TaskLocation { seq = 1, type = Global.TYPE, code = start4 }
                            };
                            CreateTask(start1 + "4GO", model2, code4, 1, statecode);
                            _mServer1.SendString("Go #4 OK", _robotClient.mSocket);
                            A_logger.Error($"自动补4号货架");
                            DelayTimer4.Start();
                        }
                        else
                        {
                            A_logger.Error($"台车未拉走或任务已存在，创建失败");
                        }
                        break;
                    case "5go":

                        if (!DelayTimer5.Enabled)
                        {
                            SocketCom.SendData("#duqu#");//查询可用的台车位置
                            _logger.Info($"查询可用的空台车地码位置");
                            //Thread.Sleep(3000);
                            //string[] code5 = new string[]
                            //{
                            //statecode,
                            //start5,
                            //};

                            //code5[0] = kstart1;
                            List<TaskLocation> code5 = new List<TaskLocation>
                            {
                                new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                                new TaskLocation { seq = 1, type = Global.TYPE, code = start5 }
                            };
                            CreateTask(start1 + "5GO", model2, code5, 1, statecode);
                            _mServer1.SendString("Go #5 OK", _robotClient.mSocket);

                            A_logger.Error($"自动补5号货架");
                            DelayTimer5.Start();
                        }
                        else
                        {
                            A_logger.Error($"台车未拉走或任务已存在，创建失败");
                        }
                        break;
                    #endregion

                    #region 继续任务
                    case "continue":
                        ContinueTask(ContinueTaskCode);
                        _logger.Info("已继续任务");
                        break;
                    #endregion


                    #region 发送信号给UR
                    case "star":

                        string boxLocation = string.Empty;
                        string outBoxResult = string.Empty;
                        string SNcompare = string.Empty;//现在获取架位使用的条码
                        string wxBoxResult = string.Empty;//现在使用的外箱结果包含条码和结果
                                                          //string usableCode = produceSN.Dequeue();
                                                          //usableCodes.Enqueue(usableCode);

                        #region OOB

                        //UpdateListCode(listBox_Codes, false, null);
                        if (isRobotTest)
                        {
                            busTcpClient.ConnectServer();
                            OperateResult result = busTcpClient.WriteOneRegister(txtdz1, short.Parse(txtdata1));
                            result = busTcpClient.WriteOneRegister(txtdz2, short.Parse(txtdata2));
                            return;
                        }
                        else
                        {
                            if (SerialNumbers.Count > 0 && SerialNumbers.Count <= 4)
                            {
                                foreach (var item in SerialNumbers)
                                {
                                    _logger.Info("SN包含：" + item);
                                }

                                SNcompare = SerialNumbers.FirstOrDefault();
                                SerialNumbers.Remove(SNcompare);
                                boxLocation = FUNC_WHLCSRACK(SNcompare);

                            }
                            else if (SerialNumbers.Count > 4)
                            {
                                _logger.Error($"SN包含：{SerialNumbers.Count}个，请清除条码");
                                boxLocation = "NG";
                            }
                            else
                            {
                                boxLocation = "NG";
                                _logger.Info($"1.码垛条码为空，存在条码错乱2.手臂异常未发99，3.称重扫码失败。。。。");
                            }
                            Thread.Sleep(100);
                            if (isUserOutBoxInspectResult)
                            {
                                if (OutBoxSerialNumbers.Count > 0)
                                {

                                    if (OutBoxSerialNumbers.Contains(SNcompare))
                                    {
                                        OutBoxSerialNumbers.Remove(SNcompare);
                                        outBoxResult = "OK";
                                    }
                                    else
                                    {
                                        outBoxResult = "NG";
                                        _logger.Info($"1.外箱结果NG，码垛：{SNcompare}");
                                    }

                                    //for (int i = 0; i < listBox_OutBoxResult.Items.Count; i++)
                                    //{

                                    //    if (listBox_OutBoxResult.Items[i].ToString().Contains(SNcompare))
                                    //    {
                                    //        wxBoxResult = listBox_OutBoxResult.Items[i].ToString();
                                    //        listBox_OutBoxResult.BeginInvoke(new Action(() => { listBox_OutBoxResult.Items.RemoveAt(i); }));
                                    //    }
                                    //}
                                    //wxBoxResult = listBox_OutBoxResult.Items[0].ToString();
                                    //Task.Run(() => { UpdateListCode(listBox_OutBoxResult, false, null); });
                                    //if (wxBoxResult.Contains("WXOK-") && wxBoxResult.Contains(SNcompare))
                                    //{
                                    //    _logger.Info($"1.外箱结果OK2.码垛：{SNcompare}--外箱：{wxBoxResult}");
                                    //    outBoxResult = "OK";
                                    //}
                                    //else
                                    //{
                                    //    outBoxResult = "NG";
                                    //    _logger.Info($"1.外箱结果NG2.外箱条码和码垛条码不一致，码垛：{SNcompare}--外箱：{wxBoxResult}");
                                    //}
                                }
                                else
                                {
                                    _logger.Info($"未收到外箱检测的结果");
                                    outBoxResult = "NG";
                                }
                            }
                            else
                            {
                                outBoxResult = "OK";
                            }
                        }

                        ModbusWriteUR(boxLocation, outBoxResult);

                        #endregion



                        break;
                    case "over":

                        break;
                    #endregion

                    case "99":
                        //    string usableCode = produceSN.Dequeue();
                        //    usableCodes.Enqueue(usableCode);
                        //    Task.Run(() => { UpdateListCode("C", false, ""); });
                        //    Task.Run(() => { UpdateListCode("U", true, usableCode); });
                        //    _logger.Info($"{ usableCode} 从称重移动至码垛条码");
                        break;

                    default:
                        _logger.Error($"{ MsgFromClient} 没有对应的Case。");
                        // Mserver.SendString($"{ MsgFromClient} there is no equivalent Case.", _robotClient.mSocket);
                        break;
                }
            }
            catch (Exception e)
            {
                _logger.Error($"手臂传入信息格式错误" + e.Message);
            }
        }

        private void _robotServer_DisconnectEventHandler(LocalEndclient obj)
        {
            _logger.Info($"{obj.IP}:{obj.Port}断开连接。");
            listBox_CommunicationStatus.BeginInvoke(new Action(() => { listBox_CommunicationStatus.Items.Add($"{obj.IP}:{obj.Port} UR断开连接"); }));
            _robotEndclients.Remove(obj.IP);
        }

        private void _robotServer_ConnectEventHandler(LocalEndclient obj)
        {
            _logger.Info($"{obj.IP}:{obj.Port}连接成功。");
            listBox_CommunicationStatus.BeginInvoke(new Action(() => { listBox_CommunicationStatus.Items.Add($"{obj.IP}:{obj.Port} UR连接成功"); }));
            _robotEndclients.Add(obj.IP, obj);
        }

        #region 配置日志
        private void LogInit()
        {
            //配置日志在界面进行输出
            var logPattern = "%d{yyyy-MM-dd HH:mm:ss} --%-5p: %m%n";
            var textBox_logAppender = new TextBoxBaseAppender("Tiering_Frm")
            {
                TextBox = TB_Log,//注释后 就只有文件log  
                Layout = new PatternLayout(logPattern)
            };
            //相当于root标签下的   <appender-ref ref="LogFile" />  

            log4net.Config.BasicConfigurator.Configure(textBox_logAppender);

            //第二个显示口
            var logPattern1 = "%d{yyyy-MM-dd HH:mm:ss} --%-5p: %m%n";
            var textBox_logAppender1 = new TextBoxBaseAppender("agvstate")
            {
                TextBox = AGVTextBox,//注释后 就只有文件log  
                Layout = new PatternLayout(logPattern1)
            };
            //相当于root标签下的   <appender-ref ref="LogFile" />  

            log4net.Config.BasicConfigurator.Configure(textBox_logAppender1);
        }
        #endregion

        #region TCP接收SN码
        /// <summary>
        /// TCP通讯初始化
        /// </summary>
        private void TCP_CommunicationInit()
        {
            _localEndclients = new Dictionary<string, LocalEndclient>();
            string SeverPortstr = _cfa.AppSettings.Settings["TcpListenPort"].Value;
            bool Parseflag = int.TryParse(SeverPortstr, out _port);
            if (Parseflag != true)
            {
                _logger.Error("配置ServerPort5555数据出错，请检查！");
            }
            _mServer = new TcpIpServer(_port, Encoding.UTF8);
            _mServer.ConnectEventHandler += mServer_ConnectEventHandler;        //客户端连接事件
            _mServer.DisconnectEventHandler += mServer_DisconnectEventHandler;  //客户端断开事件
            _mServer.ReceiveEventHandler += mServer_ReceiveHandler;             //接收到消息事件

            _logger.Info($"端口{_port}开始监听。");

        }
        /// <summary>
        /// TCP客户端连接事件
        /// </summary>
        /// <param name="oo"></param>
        private void mServer_ConnectEventHandler(LocalEndclient oo)
        {
            _logger.Info($"{oo.IP}:{oo.Port}连接成功。");
            //listBox_CommunicationStatus.BeginInvoke(new Action(() => { listBox_CommunicationStatus.Items.Add($"{oo.IP}:{oo.Port} 扫码枪连接成功"); }));
            _localEndclients.Add(oo.IP, oo);
        }

        /// <summary>
        /// TCP客户端断开事件
        /// </summary>
        /// <param name="oo"></param>
        private void mServer_DisconnectEventHandler(LocalEndclient oo)
        {
            _logger.Info($"{oo.IP}:{oo.Port}断开连接。");
            //listBox_CommunicationStatus.BeginInvoke(new Action(() => { listBox_CommunicationStatus.Items.Add($"{oo.IP}:{oo.Port} 扫码枪断开连接"); }));
            _localEndclients.Remove(oo.IP);
        }

        /// <summary>
        /// 条码TCP接收到消息事件
        /// </summary>
        /// <param name="Mserver"></param>
        /// <param name="Endclient"></param>
        private void mServer_ReceiveHandler(TcpIpServer Mserver, LocalEndclient Endclient)
        {

            try
            {
                string MsgFromClient = Endclient.ReceiveMsg;
                _logger.Info($"条码5555端口接收到{Endclient.IP}信息：{MsgFromClient}");
                //if (GlobalRes.IsJson(MsgFromClient))
                //{
                //    _logger.Error($"{Endclient.IP}传入信息格式错误");
                //    return;
                //}
                if (string.IsNullOrEmpty(MsgFromClient))
                {
                    _logger.Error($"{Endclient.IP}传入格式错误，{MsgFromClient}不能为空！");
                    return;
                }
                lab_ShowError.BeginInvoke(new MethodInvoker(delegate { lab_ShowError.Text = MsgFromClient; lab_ShowError.ForeColor = Color.Black; }));
                if (!SerialNumbers.Contains(MsgFromClient))
                {
                    SerialNumbers.Add(MsgFromClient);
                    if (SerialNumbers.Count > 4)
                    {
                        _logger.Error($"条码5555端口接收到条码信息超过{SerialNumbers.Count}个");
                        //MessageBox.Show("收到条码信息超过3个");
                        lab_ShowError.BeginInvoke(new MethodInvoker(delegate { lab_ShowError.Text = $"收到条码信息超过{SerialNumbers.Count}个，请手动清除条码"; lab_ShowError.ForeColor = Color.Red; }));
                    }
                    //UpdateListCode(listBox_Codes, true, MsgFromClient);
                    //SerialNumbers.Enqueue(MsgFromClient);
                }
            }
            catch (Exception e)
            {
                _logger.Error("条码输入信息出错" + e.Message);
            }
        }

        #endregion


        private void UpdateListCode(ListBox listBox, bool isAdd, string code)
        {
            try
            {
                if (listBox.Name == "listBox_Codes")
                {
                    if (isAdd)
                    {
                        //listBox.Invoke(new Action(() => { listBox.Items.Insert(0, code); }));
                        listBox.Invoke(new Action(() => { listBox.Items.Add(code); }));
                    }
                    else
                    {
                        if (listBox.Items.Count > 0)
                        {
                            listBox.Invoke(new Action(() => { listBox.Items.Remove(code); }));
                            //listBox.Invoke(new Action(() => { listBox.Items.Clear(); }));
                        }
                    }
                }
                else if (listBox.Name == "listBox_OutBoxResult")
                {
                    if (isAdd)
                    {
                        listBox.Invoke(new Action(() =>
                        {
                            listBox.Items.Add(code);
                        }));
                    }
                    else
                    {
                        if (listBox.Items.Count > 0)
                        {
                            listBox.Invoke(new Action(() => { listBox.Items.Remove(code); }));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Debug($"显示条码异常：{ex.Message}");
            }
        }

        #region 获取架位

        public string FUNC_WHLCSRACK(string str)
        {
            try
            {
                #region SFCS

                string wistronSystemResult;


                //string checkResult = soapClient.CheckRoute(str, "SN");
                //_logger.Debug($"USN：{str}系统获取 MIS CheckRoute 的结果 :{checkResult}");
                //if (checkResult == "OK")
                //{
                //    return wistronSystemResult = "OK";
                //}
                //else
                //{
                //    return wistronSystemResult = "NG";
                //}

                #region OOB

                wistronSystemResult = soapClient.DynamicDBFunction("FUNC_WHLCSRACK", "AO",
                                    new ServiceReference.clsDynamicParameter[] {
                                            new ServiceReference.clsDynamicParameter() {strParam = "",strValue = str}});
                _logger.Debug($"USN：{str}系统获取 MIS DynamicDBFunction 的结果 :{wistronSystemResult}");
                //  string checkResult = soapClient.CheckRoute(str, "SN");
                if (!string.IsNullOrEmpty(wistronSystemResult))
                {
                    if (wistronSystemResult.Contains("05") || wistronSystemResult.Contains("06") || wistronSystemResult.Contains("07")
                         || wistronSystemResult.Contains("08") || wistronSystemResult.Contains("09"))

                    {
                        string checkResult = soapClient.CheckRoute(str, "SN");
                        _logger.Debug($"USN：{str}系统获取 MIS CheckRoute 的结果 :{checkResult}");
                        if (checkResult == "OK")
                        {
                            return wistronSystemResult;
                        }
                        else if (checkResult.Contains("MQC"))
                        {
                            return wistronSystemResult = "OOB";
                        }
                        else
                        {
                            return wistronSystemResult = "NG";
                        }
                    }
                    else if (wistronSystemResult == "OOB" || wistronSystemResult == "QE")
                    {
                        return wistronSystemResult = "OOB";
                    }
                    else if (wistronSystemResult == "NG")
                    {
                        return wistronSystemResult = "NG";
                    }
                    else if (wistronSystemResult.Contains("empty"))
                    {
                        _logger.Info($"USN：{str}系统获取 MIS CheckRoute 的结果 :为空赋值为EMP");
                        //   return wistronSystemResult = "0508JEM";
                        return wistronSystemResult = "EMP";
                    }

                }
                else
                {
                    //if (wistronSystemResult.Contains("empty") || string.IsNullOrEmpty(wistronSystemResult))//添加在没有返回架位的时候也将机台放到架位上
                    //{

                    //    _logger.Info($"USN：{str}系统获取 MIS CheckRoute 的结果 :为空赋值到0508架位");
                    //    return wistronSystemResult = "0508JEM";
                    //}
                    //else
                    //{
                    return wistronSystemResult = "NG";
                    //  }
                }

                #endregion

                return wistronSystemResult = "NG";

                #endregion

            }
            catch
            {
                _logger.Error($"架位捕获失败，失败机台SN为：{str}");
                _logger.Warn("请检查SFCS网络连接");
                return "NG";
            }
        }
        #endregion

        #region 接收外箱检测结果 与 UR信号
        /// <summary>
        /// 与UR的TCP通讯
        /// </summary>
        private void TCP1_CommunicationInit()
        {
            _localEndclients1 = new Dictionary<string, LocalEndclient>();
            string SeverPortstr = "7777";
            bool Parseflag = int.TryParse(SeverPortstr, out _port);
            if (Parseflag != true)
            {
                _logger.Error("配置ServerPort数据出错，请检查！");
            }
            _mServer1 = new TcpIpServer(_port, Encoding.Default);
            _mServer1.ConnectEventHandler += mServer_ConnectEventHandler1;        //客户端连接事件
            _mServer1.DisconnectEventHandler += mServer_DisconnectEventHandler1;  //客户端断开事件
            _mServer1.ReceiveEventHandler += mServer_ReceiveHandler1;             //接收到消息事件
            _logger.Info($"端口{_port}开始监听。");
        }
        /// <summary>
        /// 外箱 TCP客户端连接事件
        /// </summary>
        /// <param name="oo"></param>
        private void mServer_ConnectEventHandler1(LocalEndclient oo)
        {
            _logger.Info($"{oo.IP}:{oo.Port}连接成功。");
            listBox_CommunicationStatus.BeginInvoke(new Action(() => { listBox_CommunicationStatus.Items.Add($"{oo.IP}:{oo.Port} 外箱连接成功"); }));
            _localEndclients1.Add(oo.IP, oo);
        }
        /// <summary>
        /// UR TCP客户端断开事件
        /// </summary>
        /// <param name="oo"></param>
        private void mServer_DisconnectEventHandler1(LocalEndclient oo)
        {
            _logger.Info($"{oo.IP}:{oo.Port}断开连接。");
            listBox_CommunicationStatus.BeginInvoke(new Action(() => { listBox_CommunicationStatus.Items.Add($"{oo.IP}:{oo.Port} 外箱连接失败"); }));
            _localEndclients1.Remove(oo.IP);
        }
        /// <summary>
        /// 外箱 TCP接收到消息事件
        /// </summary>
        /// <param name="Mserver"></param>
        /// <param name="Endclient"></param>
        private void mServer_ReceiveHandler1(TcpIpServer Mserver, LocalEndclient Endclient)
        {
            try
            {
                string MsgFromClient = Endclient.ReceiveMsg.ToUpper(); ;
                _logger.Info($"7777端口接收到{Endclient.IP}信息：{MsgFromClient}");
                if (GlobalRes.IsJson(MsgFromClient))
                {
                    _logger.Error($"{Endclient.IP}传入信息格式错误");
                    return;
                }
                if (string.IsNullOrEmpty(MsgFromClient))
                {
                    _logger.Error($"{Endclient.IP}传入格式错误，{MsgFromClient}不能为空！");
                    return;
                }

                if (isUserOutBoxInspectResult)
                {
                    if (MsgFromClient.Contains("WXOK-"))
                    {
                        string result = MsgFromClient.Split('-')[1];
                        if (string.IsNullOrWhiteSpace(result))
                        {
                            OutBoxSerialNumbers.Add(result);
                            _logger.Info($"接收到外箱结果：{MsgFromClient}");
                            //outBoxInspectResults.Add(MsgFromClient);
                            //UpdateListCode(listBox_OutBoxResult, true, MsgFromClient);
                        }
                    }
                }

                //if (MsgFromClient.Contains("Robot_Reset"))//接收光电信息清除条码缓存数据；
                //{
                //    produceSN.Clear();
                //    Task.Run(() => { UpdateListCode(listBox_Codes, false, MsgFromClient); });
                //}
            }
            catch (Exception e)
            {
                _logger.Error($"外箱检测传入信息格式错误" + e.Message);
            }
        }

        #endregion

        #region RCS2000
        /// <summary>
        /// 创建任务
        /// </summary>
        /// <param name="tType"></param>
        /// <param name="usercode"></param>
        private static async void CreateTask(string line, string tType, List<TaskLocation> usercode, int node1, string node2)
        {
            if (isUseAGV)
            {
                CreatTaskInfo mInfo = new CreatTaskInfo()
                {
                    robotTaskCode = "Tier" + line + DateTime.Now.ToString("yyyyMMddHHmmssm"),
                    taskType = tType,
                    targetRoute = usercode,
                };
                GlobalRes._TaskCode.Add(mInfo.robotTaskCode);
                string resStr = await GlobalRes.CreatTask(mInfo, null, null);
                JsonData jd = JsonMapper.ToObject(resStr);
                ContinueTaskCode = mInfo.robotTaskCode;
                var res = jd["code"].ToString();
                if (jd["code"].ToString().ToUpper() != "SUCCESS")
                {
                    A_logger.Error($"{mInfo.robotTaskCode}创建任务失败，失败信息：{jd["message"].ToString()}");
                    return;
                }
                else
                {
                    A_logger.Info($"{mInfo.robotTaskCode}创建任务成功");
                    A_logger.Info($"成功{node1}号发车，发车架位为{node2}，发车tType为{tType}，usercode为{usercode[0].code.ToString()}、{usercode[1].code.ToString()}");
                }
            }
            else
            {
                A_logger.Info($"模拟{node1}号发车，发车架位为{node2}，发车tType为{tType}，usercode为{usercode[0].code.ToString()}、{usercode[1].code.ToString()}");
            }
        }
        private static async void ContinueTask(string taskCode)
        {
            try
            {
                string resStr = await GlobalRes.ContinueTask(new TaskBaseInfo()
                {
                    reqCode = "manu" + DateTime.Now.ToString("yyyyMMddHHmmssm"),
                    taskCode = taskCode  //任务码
                }
                , null, null);
            }
            catch (Exception e)
            {
                _logger.Error("尝试执行失败：" + e.Message);
            }
        }
        #endregion

        #region 与UR的modbus通讯，上位机做客户端
        private void ModbusWriteUR(string boxLocation, string boxResult)
        {
            //try
            //{
            //    //解决第一次写入超时导致的写入失败
            //    busTcpClient.ConnectServer();
            //    if (isUserOutBoxInspectResult)
            //    {
            //        if (boxResult.Contains("NG"))
            //        {
            //            OperateResult operateBoxResult = busTcpClient.WriteOneRegister(txtdz1, 4);
            //            ReadModbusDataResult(operateBoxResult.IsSuccess, txtdz1, 4);
            //            return;
            //        }
            //    }
            //    if (boxLocation.Contains("NG"))
            //    {
            //        OperateResult operateLocationResult = busTcpClient.WriteOneRegister(txtdz1, 4);
            //        ReadModbusDataResult(operateLocationResult.IsSuccess, txtdz1, 4);
            //        return;
            //    }
            //    OperateResult operateResult = busTcpClient.WriteOneRegister(txtdz1, 1);
            //    ReadModbusDataResult(operateResult.IsSuccess, txtdz1, 1);
            //}
            //catch (Exception ex)
            //{
            //    _logger.Error($"机台的架位写入UR失败！" + ex.Message);
            //    _logger.Warn("请检查UR是否连接，或寄存器地址是否更改");
            //}

            #region OOB

            string box2 = "NG";
            string box3 = "NG";
            if (boxLocation.Length >= 2)
            {
                box2 = boxLocation.Substring(0, 2); //截取架位信息前两个字符
            }
            if (boxLocation.Length >= 3)
            {
                if (box2.Contains("08") || box2.Contains("OO"))
                {
                    box3 = boxLocation.Substring(0, 3); //截取架位信息前三个字符
                }
            }
            try
            {
                //解决第一次写入超时导致的写入失败
                busTcpClient.ConnectServer();
                //灵活配置的放置
                //  txtvalue = 1;  //发送手臂寄存器值，1表示靠前的3个位置放入库的架位，5表示靠前的3个位置放oob架位

                if (_local3.Contains(box2) || _local3.Contains(box3))
                {
                    OperateResult operateLocationResult = busTcpClient.WriteOneRegister(txtdz1, 5);
                    ReadModbusDataResult(operateLocationResult.IsSuccess, txtdz1, 5);
                    return;
                }
                else if (_local5.Contains(box2) || boxResult.Contains("NG"))
                {
                    // NGCount++;
                    OperateResult operateBoxResult = busTcpClient.WriteOneRegister(txtdz1, 4);
                    ReadModbusDataResult(operateBoxResult.IsSuccess, txtdz1, 4);
                }
                else if (boxResult.Contains("OK"))
                {
                    // OKCount++;
                    OperateResult operateBoxResult = busTcpClient.WriteOneRegister(txtdz1, 1);
                    ReadModbusDataResult(operateBoxResult.IsSuccess, txtdz1, 1);

                    if (_local1.Contains(box2))
                    {
                        //Count5679++;
                        OperateResult operateLocationResult = busTcpClient.WriteOneRegister(txtdz2, 1);
                        ReadModbusDataResult(operateLocationResult.IsSuccess, txtdz2, 1);
                    }
                    else if (_local2.Contains(box3))
                    {
                        // Count08K++;
                        OperateResult operateLocationResult = busTcpClient.WriteOneRegister(txtdz2, 2);
                        ReadModbusDataResult(operateLocationResult.IsSuccess, txtdz2, 2);
                    }
                    else if (_local4.Contains(box3))
                    {
                        // Count08J++;
                        OperateResult operateLocationResult = busTcpClient.WriteOneRegister(txtdz2, 3);
                        ReadModbusDataResult(operateLocationResult.IsSuccess, txtdz2, 3);
                    }
                }
                else
                {
                    OperateResult operateBoxResult = busTcpClient.WriteOneRegister(txtdz1, 4);
                    ReadModbusDataResult(operateBoxResult.IsSuccess, txtdz1, 4);
                }
            }
            catch
            {
                _logger.Error($"机台的架位写入UR失败！");
                _logger.Warn("请检查UR是否连接，或寄存器地址是否更改");
            }
            #endregion


        }
        private void ReadModbusDataResult(bool result, string address, int code)
        {
            if (result)
            {
                _logger.Info($"往{address}里成功写入->{code}");
            }
            else
            {
                _logger.Info($"往{address}里写入失败->{code}");
            }
        }
        #endregion

        private void Button1_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            switch (login_Form.ShowDialog())
            {
                case DialogResult.OK:
                    List<TaskLocation> usercode2 = new List<TaskLocation>
                    {
                        new TaskLocation { seq = 0, type = Global.TYPE, code = start1 },
                        new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                    };
                    CreateTask(start1 + "SD1", AA6, usercode2, 1, "x");
                    A_logger.Error("手动发1号车，入库机台");
                    break;
                case DialogResult.No:
                    MessageBox.Show("密码错误！");
                    break;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {//2号发车
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {

                List<TaskLocation> pushCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start2 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                        };
                CreateTask(start1 + "SD2", AA6, pushCode, 2, "x");
                A_logger.Error("手动发2号车，入库机台");
            }
        }

        private void button3_Click_2(object sender, EventArgs e)
        {
            //手动发3号00b车
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                List<TaskLocation> pushCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start3 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                        };
                CreateTask(start3 + "SD3", AA6, pushCode, 3, "x");
                A_logger.Error("手动发3号车，入库机台");

            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }
        private void button17_Click(object sender, EventArgs e)
        {//手动补3号货架
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                SocketCom.SendData("#duqu#");//查询可用的台车位置
                _logger.Info($"查询可用的空台车地码位置");
                //Thread.Sleep(3000);
                //    string[] backCode = new string[]
                //{
                //       statecode,
                //        start3,
                //}; backCode[0] = kstart3;
                List<TaskLocation> backCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = kstart3 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = start3 }
                        };
                CreateTask(start1 + "SB2", AA7, backCode, 3, "x");
                A_logger.Error($"手动补3号货架");
                DelayTimer2.Start();
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {//4号发车
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {

                List<TaskLocation> pushCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start4 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                        };
                CreateTask(start1 + "SD4", AA6, pushCode, 4, "x");
                A_logger.Error("手动发4号车，入库机台");

            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {//5号发车
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                List<TaskLocation> pushCode = new List<TaskLocation>
                {
                    new TaskLocation { seq = 0, type = Global.TYPE, code = start5 },
                    new TaskLocation { seq = 1, type = Global.TYPE, code = end1 }
                };
                CreateTask(start1 + "SD5", AA6, pushCode, 5, "x");
                A_logger.Error("手动发5号车，入库机台");
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            //清空所有计数
            //produceSN.Clear();
            //usableCodes.Clear();
            SerialNumbers.Clear();
            OutBoxSerialNumbers.Clear();
            //outBoxInspectResults.Clear();
            TB_Log.Text = null;
            AGVTextBox.Text = null;
            listBox_Codes.BeginInvoke(new MethodInvoker(delegate { listBox_Codes.Items.Clear(); }));
            listBox_OutBoxResult.BeginInvoke(new MethodInvoker(delegate { listBox_OutBoxResult.Items.Clear(); }));
            //  listBox_UsableCodes.Items.Clear();
            _logger.Warn("数据已清空");

        }

        private void Connect_Click(object sender, EventArgs e)
        {
            //手动连接modbus
            connect_modbus();
        }

        private void disconnect_Click(object sender, EventArgs e)
        {
            //手动关闭modbus
            disconnect_modbus();
        }
        private void Setting_Click(object sender, EventArgs e)
        {
            LoginForm dl = new LoginForm();
            // Login_Form login = new Login_Form();
            DialogResult result = dl.ShowDialog();
            if (result == DialogResult.OK)
            {
                setting set = new setting();
                set.ShowDialog();
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }

        private void help_Click(object sender, EventArgs e)
        {
            Help helpc = new Help();
            helpc.ShowDialog();
        }
        bool agv_dispatch = true;
        private void AGV_dispatch_Click(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                if (agv_dispatch)
                {
                    this.AGV_dispatch_.BackColor = Color.Gray;
                    this.AGV_dispatch_.Text = "启用AGV";
                    isUseAGV = false;
                    _logger.Warn("屏蔽AGV，不对AGV RCS2000请求发车，不进行发车");
                    agv_dispatch = false;
                }
                else
                {
                    this.AGV_dispatch_.BackColor = Color.Green;
                    this.AGV_dispatch_.Text = "关闭AGV";
                    isUseAGV = true;
                    _logger.Warn("调用真实AGV，请予配置文件中检查模板信息");

                    agv_dispatch = true;
                }
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }
        bool mock_data = false;
        private void Mock_data_Click(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                if (mock_data)
                {
                    this.Mock_data_.BackColor = Color.Gray;
                    this.Mock_data_.Text = "启用手臂模拟";
                    isRobotTest = false;
                    _logger.Warn("进行真实机台判断：");

                    mock_data = false;
                }
                else
                {
                    this.Mock_data_.BackColor = Color.Green;
                    this.Mock_data_.Text = "关闭手臂模拟";
                    isRobotTest = true;
                    _logger.Warn("使用模拟数据中：");

                    mock_data = true;
                }
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }
        bool test_results = false;
        private void Test_results_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            //Login_Form login = new Login_Form();
            // DialogResult result = login.ShowDialog();
            DialogResult result = loginForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                if (test_results)
                {
                    this.Test_results_.BackColor = Color.Gray;
                    this.Test_results_.Text = "启用外箱检测";
                    isUserOutBoxInspectResult = false;
                    _logger.Warn("外箱检测结果不计入判断：");
                    test_results = false;
                }
                else
                {
                    this.Test_results_.BackColor = Color.Green;
                    this.Test_results_.Text = "关闭外箱检测";
                    isUserOutBoxInspectResult = true;
                    //produceSN.Clear();
                    //listBox_Codes.Items.Clear();
                    //usableCodes.Clear();
                    // listBox_UsableCodes.Items.Clear();
                    //outBoxInspectResults.Clear();
                    _logger.Warn("接收外箱检测的结果并进行判断--");
                    test_results = true;
                }
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }
        private void Tiering_Frm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("确认退出程序吗？", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                e.Cancel = false;
                _logger.Info("关闭软件！");
                notifyIcon1?.Dispose();
                Environment.Exit(0);//彻底关闭所有进程
            }
            else
            {
                e.Cancel = true;
            }
        }

        #region xml变量传值
        /// <summary>
        /// 读取xml
        /// </summary>
        /// <returns></returns>
        public static List<TieringXMLmodel> readXML()
        {
            // 采用XmlDocument操作XML
            XmlDocument doc = new XmlDocument();
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.IgnoreComments = true;//忽略文档里面的注释 
            using (XmlReader reader = XmlReader.Create(@"Tiering.xml", settings))
            {
                doc.Load(reader);
            }
            // 实例化实体类
            TieringXMLmodel txm = new TieringXMLmodel();
            // 返回泛型
            List<TieringXMLmodel> webxmllist = new List<TieringXMLmodel>();
            // 获取根节点
            XmlNode root = doc.SelectSingleNode("webinfo");
            // 获取根节点下的所有子节点
            XmlNodeList child = root.ChildNodes;
            // 循环遍历读取XML文件
            foreach (XmlNode children in child)
            {
                // 得到web节点的所有子节点
                XmlNodeList childrens = children.ChildNodes;
                // 获取每一个子节点的值
                txm.URip = childrens.Item(0).InnerText;
                txm.URport = childrens.Item(1).InnerText;
                txm.txtdz1 = childrens.Item(2).InnerText;
                txm.txtdata1 = childrens.Item(3).InnerText;
                txm.txtdz2 = childrens.Item(4).InnerText;
                txm.txtdata2 = childrens.Item(5).InnerText;
                txm.AGVmodel = childrens.Item(6).InnerText;
                txm.code1agv = childrens.Item(7).InnerText;
                txm.code2agv = childrens.Item(8).InnerText;
                txm.code3agv = childrens.Item(9).InnerText;
                txm.code4agv = childrens.Item(10).InnerText;
                txm.code5agv = childrens.Item(11).InnerText;
                txm.end567 = childrens.Item(12).InnerText;
                txm.end8 = childrens.Item(13).InnerText;
                txm.end9 = childrens.Item(14).InnerText;
                txm.endOOB = childrens.Item(15).InnerText;
                txm.KStart1 = childrens.Item(16).InnerText;
                txm.KStart2 = childrens.Item(17).InnerText;
                txm.KStart3 = childrens.Item(18).InnerText;
                txm.KStart4 = childrens.Item(19).InnerText;
                txm.KStart5 = childrens.Item(20).InnerText;
                txm.AGVmodel2 = childrens.Item(21).InnerText;
                txm.Txtvalue = childrens.Item(22).InnerText;
                txm.AGVOOBmodel = childrens.Item(23).InnerText;
                webxmllist.Add(txm);
            }
            return webxmllist;
        }
        /// <summary>
        /// 修改xml
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool writeXML(List<TieringXMLmodel> list)
        {
            try
            {


                // 采用XmlDocument操作XML
                XmlDocument doc = new XmlDocument();
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.IgnoreComments = true;//忽略文档里面的注释 
                using (XmlReader reader = XmlReader.Create(@"Tiering.xml", settings))
                {
                    doc.Load(reader);
                }
                //doc.Load(@"Tiering.xml");
                // 获取根节点
                XmlNode root = doc.SelectSingleNode("webinfo");
                // 获取根节点下的所有子节点
                XmlNodeList child = root.ChildNodes;
                int count = list.Count();
                count = 0;
                // 循环遍历修改XML文件
                foreach (XmlNode children in child)
                {
                    // 得到web节点的所有子节点
                    XmlNodeList childrens = children.ChildNodes;
                    // 获取每一个子节点的值
                    childrens.Item(0).InnerText = list[count].URip;
                    childrens.Item(1).InnerText = list[count].URport;
                    childrens.Item(2).InnerText = list[count].txtdz1;
                    childrens.Item(3).InnerText = list[count].txtdata1;
                    childrens.Item(4).InnerText = list[count].txtdz2;
                    childrens.Item(5).InnerText = list[count].txtdata2;
                    childrens.Item(6).InnerText = list[count].AGVmodel;
                    childrens.Item(7).InnerText = list[count].code1agv;
                    childrens.Item(8).InnerText = list[count].code2agv;
                    childrens.Item(9).InnerText = list[count].code3agv;
                    childrens.Item(10).InnerText = list[count].code4agv;
                    childrens.Item(11).InnerText = list[count].code5agv;
                    childrens.Item(12).InnerText = list[count].end567;
                    childrens.Item(13).InnerText = list[count].end8;
                    childrens.Item(14).InnerText = list[count].end9;
                    childrens.Item(15).InnerText = list[count].endOOB;
                    childrens.Item(16).InnerText = list[count].KStart1;
                    childrens.Item(17).InnerText = list[count].KStart2;
                    childrens.Item(18).InnerText = list[count].KStart3;
                    childrens.Item(19).InnerText = list[count].KStart4;
                    childrens.Item(20).InnerText = list[count].KStart5;
                    childrens.Item(21).InnerText = list[count].AGVmodel2;
                    childrens.Item(22).InnerText = list[count].Txtvalue;
                    count = count + 1;
                }
                // 保存修改
                doc.Save(@"Tiering.xml");
                return true;
            }
            catch (Exception m)
            {
                _logger.Warn("写入配置失败" + m);
                return false;
            }
        }
        #endregion

        #region 连接modbus方法
        public void connect_modbus()
        {
            try
            {
                string ip = txtIP;
                int port = Convert.ToInt32(txtPort);
                if (ip == null || ip == "")
                {
                    MessageBox.Show("ip不能为空!");
                    return;
                }
                busTcpClient = new ModbusTcpNet(ip, port, 1);
                OperateResult res = busTcpClient.ConnectServer();
                if (res.IsSuccess == true) //接收状态返回值
                {
                    IsEnable = true;
                    MessageBox.Show("开启连接成功");
                }
                else
                {
                    MessageBox.Show("开启连接失败");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("开启连接失败!" + ex.Message.ToString());
            }
        }
        #endregion

        #region 断开modbus连接方法
        public void disconnect_modbus()
        {
            try
            {
                if (!IsEnable)
                {
                    MessageBox.Show("尚未建立连接!");
                    return;
                }
                busTcpClient.ConnectClose();
                IsEnable = false;
                MessageBox.Show("关闭连接成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show("关闭连接失败!" + ex.Message.ToString());
            }
        }
        #endregion

        #region MD5双重加密
        public string md5(string inMsg)
        {
            return MD5helper.MD5Encrypt64(MD5helper.MD5Encrypt64(inMsg));
        }
        #endregion

        public static void LOGGER()
        {
            _logger.Warn("配置修改完成。");
        }

        private void btn1_BackDesk_Click(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                SocketCom.SendData("#duqu#");//查询可用的台车位置
                _logger.Info($"查询可用的空台车地码位置");
                //Thread.Sleep(3000);
                //string[] backCode = new string[]{
                //    statecode,
                //    start1,
                //};
                List<TaskLocation> backCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = start1 }
                        };
                //backCode[0] = kstart1;
                CreateTask(start1 + "SB1", AA7, backCode, 1, "x");
                A_logger.Error($"手动补1号货架");
                DelayTimer1.Start();
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }

        private void btn2_BackDesk_Click(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                SocketCom.SendData("#duqu#");//查询可用的台车位置
                _logger.Info($"查询可用的空台车地码位置");
                //Thread.Sleep(3000);
                //    string[] backCode = new string[]
                //{
                //       statecode,
                //        start2,
                //}; backCode[0] = kstart1;
                List<TaskLocation> backCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = start2 }
                        };
                CreateTask(start1 + "SD2", AA7, backCode, 2, "x");
                A_logger.Error($"手动补2号货架");
                DelayTimer2.Start();
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }

        private void btn3_BackDesk_Click(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                //    string[] backCode = new string[]
                //{
                //     statecode ,
                //    start3,
                //};
                //    backCode[0] = kstart1;
                List<TaskLocation> backCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = start3 }
                        };
                CreateTask(start1 + "SB3", AA7, backCode, 3, "x");
                A_logger.Error($"手动补3号货架");
                DelayTimer3.Start();

            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }

        private void btn4_BackDesk_Click(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                SocketCom.SendData("#duqu#");//查询可用的台车位置
                _logger.Info($"查询可用的空台车地码位置");
                //Thread.Sleep(3000);
                //    string[] backCode = new string[]
                //{
                //      statecode,
                //        start4,
                //};
                //    backCode[0] = kstart1;
                List<TaskLocation> backCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = start4 }
                        };
                CreateTask(start1 + "SB4", AA7, backCode, 4, "x");
                A_logger.Error($"手动补4号货架");
                DelayTimer4.Start();
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }

        private void btn5_BackDesk_Click(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                SocketCom.SendData("#duqu#");//查询可用的台车位置
                _logger.Info($"查询可用的空台车地码位置");
                //Thread.Sleep(3000);

                //    string[] backCode = new string[]
                //{
                //     statecode ,
                //        start5,
                //};
                //    backCode[0] = kstart1;
                List<TaskLocation> backCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = kstart1 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = start5 }
                        };
                CreateTask(start1 + "SB5", AA7, backCode, 5, "x");
                A_logger.Error($"手动补5号货架");
                DelayTimer5.Start();
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }

        //清空oob计数
        private void button3_Click_1(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                //清空oob台车计数
                busTcpClient.ConnectServer();
                OperateResult operateBoxResult = busTcpClient.WriteOneRegister("240", 1);
                ReadModbusDataResult(operateBoxResult.IsSuccess, "240", 1);
                A_logger.Info("3号00B台车数据清零");
            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！");
            }
        }

        private void btn_MDeleteSerialNumber_Click(object sender, EventArgs e)
        {

            //if (listBox_Codes.SelectedItem != null)
            //{
            //    if (SerialNumbers.Count > 0)
            //    {
            //        if (SerialNumbers.Contains(listBox_Codes.SelectedItem.ToString()))
            //        {
            //            SerialNumbers.Remove(listBox_Codes.SelectedItem.ToString());
            //        }
            //    }
            //}
            //Login_Form login = new Login_Form();
            //DialogResult result = login.ShowDialog();
            //if (result == DialogResult.OK)
            //{

            //}
            //else if (result == DialogResult.No)
            //{
            //    MessageBox.Show("密码错误！");
            //}
            if (SerialNumbers.Count > 0)
            {
                SerialNumbers.Clear();
                listBox_Codes.BeginInvoke(new MethodInvoker(delegate { listBox_Codes.Items.Clear(); }));
                _logger.Info("手动删除所有SN");
            }

        }

        private void btn_NDeleteSerialNumber_Click(object sender, EventArgs e)
        {
            //Login_Form login = new Login_Form();
            //DialogResult result = login.ShowDialog();
            //if (result == DialogResult.OK)
            //{

            //}
            //else if (result == DialogResult.No)
            //{
            //    MessageBox.Show("密码错误！");
            //}

            if (SerialNumbers.Count > 0)
            {
                var SNFirst = SerialNumbers.FirstOrDefault();
                SerialNumbers.Remove(SNFirst);
                _logger.Info("手动删除第一个SN" + SNFirst);
            }
        }

        private void btn_MDeleteOutBoxResult_Click(object sender, EventArgs e)
        {
            //if (listBox_OutBoxResult.SelectedIndex >= 0)
            //{
            //    //outBoxInspectResults.RemoveAt(listBox_OutBoxResult.SelectedIndex);
            //    listBox_OutBoxResult.BeginInvoke(new Action(() =>
            //    {
            //        listBox_OutBoxResult.Items.RemoveAt(listBox_OutBoxResult.SelectedIndex);
            //    }));
            //}
            //else
            //{
            //    MessageBox.Show("选中外箱结果");
            //}
            if (OutBoxSerialNumbers.Count > 0)
            {
                OutBoxSerialNumbers.Clear();
                listBox_OutBoxResult.BeginInvoke(new MethodInvoker(delegate { listBox_OutBoxResult.Items.Clear(); }));
                _logger.Info("手动删除所有外箱结果SN");
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {//前方架位1优先三个架位，或者5优先三个架位切换
            MessageBox.Show("请确认台车上机台清空后切换，避免混淆");
            Login_Form login = new Login_Form();
            DialogResult result = login.ShowDialog();
            if (result == DialogResult.OK)
            {
                List<TieringXMLmodel> list = readXML();
                txtIP = list[0].URip;
                txtPort = list[0].URport;
                txtdz1 = list[0].txtdz1;
                txtdata1 = list[0].txtdata1;
                txtdz2 = list[0].txtdz2;
                txtdata2 = list[0].txtdata2;
                model = list[0].AGVmodel;
                start1 = list[0].code1agv;
                start2 = list[0].code2agv;
                start3 = list[0].code3agv;
                start4 = list[0].code4agv;
                start5 = list[0].code5agv;
                end1 = list[0].end567;
                end2 = list[0].end8;
                end3 = list[0].end9;
                endOOB = list[0].endOOB;
                kstart1 = list[0].KStart1;
                kstart2 = list[0].KStart2;
                kstart3 = list[0].KStart3;
                kstart4 = list[0].KStart4;
                kstart5 = list[0].KStart5;
                model2 = list[0].AGVmodel2;
                txtvalue = list[0].Txtvalue;
                if (button18.Text == "入库机台优先")
                {
                    button18.Text = "oob机台优先";
                    button18.BackColor = Color.GreenYellow;
                    txtvalue = "5";         //发送手臂寄存器值，1表示靠前的3个位置
                    list[0].Txtvalue = txtvalue;                  //发送手臂寄存器值，1表示靠前的3个位置
                    //buttontxtchange();
                    writeXML(list);         //保存到配置文件
                }
                else
                {
                    if (button18.Text == "oob机台优先")
                    {
                        button18.Text = "入库机台优先";
                        button18.BackColor = Color.Green;
                        txtvalue = "1";         //发送手臂寄存器值，1表示靠前的3个位置
                        list[0].Txtvalue = txtvalue;
                        //buttontxtchange();                  //发送手臂寄存器值，1表示靠前的3个位置
                        writeXML(list);         ////保存到配置文件
                    }
                }

            }
            else if (result == DialogResult.No)
            {
                MessageBox.Show("密码错误！不能更改设置");
            }

            //


        }

        private void 删除所有条码ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SerialNumbers.Clear();
            listBox_Codes.BeginInvoke(new MethodInvoker(delegate { listBox_Codes.Items.Clear(); }));
        }

        private void 删除所有外箱结果ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listBox_OutBoxResult.BeginInvoke(new Action(() =>
            {
                listBox_OutBoxResult.Items.Clear();
            }));
        }

        private void 退出系统ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("是否确认要退出系统", "退出系统", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }
            notifyIcon1?.Dispose();
            Process.GetCurrentProcess().Kill();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                Login_Form login_Form = new Login_Form();
                if (login_Form.ShowDialog() == DialogResult.OK)
                {
                    busTcpClient.ConnectServer();
                    OperateResult operateResult = busTcpClient.WriteOneRegister("240", 1);
                    ReadModbusDataResult(operateResult.IsSuccess, "240", 1);
                    A_logger.Info("OOB计数数据清空");
                }
                else
                {
                    MessageBox.Show("密码错误");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (new Login_Form().ShowDialog() == DialogResult.OK)
                {
                    Button btn = sender as Button;
                    if (btn.Name == "button1")
                    {
                        if (btn.Text.Contains("oob"))
                        {
                            btn.Text = "1号发车";
                        }
                        else
                        {
                            btn.Text = "1号oob";
                        }
                    }
                    else if (btn.Name == "button2")
                    {
                        if (btn.Text.Contains("oob"))
                        {
                            btn.Text = "2号发车";
                        }
                        else
                        {
                            btn.Text = "2号oob";
                        }
                    }
                    else if (btn.Name == "button3")
                    {
                        if (btn.Text.Contains("oob"))
                        {
                            btn.Text = "3号发车";
                        }
                        else
                        {
                            btn.Text = "3号oob";
                        }
                    }
                    else if (btn.Name == "button4")
                    {
                        if (btn.Text.Contains("oob"))
                        {
                            btn.Text = "4号发车";
                        }
                        else
                        {
                            btn.Text = "4号oob";
                        }
                    }
                    else if (btn.Name == "button5")
                    {
                        if (btn.Text.Contains("oob"))
                        {
                            btn.Text = "5号发车";
                        }
                        else
                        {
                            btn.Text = "5号oob";
                        }
                    }
                }

            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            switch (login_Form.ShowDialog())
            {
                case DialogResult.OK:

                    List<TaskLocation> usercode = new List<TaskLocation>
                    {
                        new TaskLocation { seq = 0, type = Global.TYPE, code = start1 },
                        new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                    };
                    CreateTask(start1 + "SD1", OOBType, usercode, 1, "x");
                    A_logger.Error("手动发1号车，OOB机台");
                    break;
                case DialogResult.No:
                    MessageBox.Show("密码错误！");
                    break;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            switch (login_Form.ShowDialog())
            {
                case DialogResult.OK:
                    List<TaskLocation> pushCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start2 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        };
                    CreateTask(start1 + "SD2", OOBType, pushCode, 2, "x");
                    A_logger.Error("手动发2号车，OOB机台");
                    break;
                case DialogResult.No:
                    MessageBox.Show("密码错误！");
                    break;
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            switch (login_Form.ShowDialog())
            {
                case DialogResult.OK:
                    List<TaskLocation> pushCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start3 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        };
                    CreateTask(start1 + "SD3", OOBType, pushCode, 3, "x");
                    A_logger.Error("手动发3号车，OOB机台");
                    break;
                case DialogResult.No:
                    MessageBox.Show("密码错误！");
                    break;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            switch (login_Form.ShowDialog())
            {
                case DialogResult.OK:
                    List<TaskLocation> pushCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start4 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        };
                    CreateTask(start1 + "SD4", OOBType, pushCode, 4, "x");
                    A_logger.Error("手动发4号车，OOB机台");
                    break;
                case DialogResult.No:
                    MessageBox.Show("密码错误！");
                    break;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Login_Form login_Form = new Login_Form();
            switch (login_Form.ShowDialog())
            {
                case DialogResult.OK:
                    List<TaskLocation> pushCode = new List<TaskLocation>
                        {
                            new TaskLocation { seq = 0, type = Global.TYPE, code = start5 },
                            new TaskLocation { seq = 1, type = Global.TYPE, code = endOOB }
                        };
                    CreateTask(start1 + "SD5", OOBType, pushCode, 5, "x");
                    A_logger.Error("手动发5号车，OOB机台");
                    break;
                case DialogResult.No:
                    MessageBox.Show("密码错误！");
                    break;
            }
        }
    }

    public class TieringXMLmodel
    {
        public TieringXMLmodel() { }
        public string URip { get; set; }
        public string URport { get; set; }
        public string txtdz1 { get; set; }
        public string txtdata1 { get; set; }
        public string txtdz2 { get; set; }
        public string txtdata2 { get; set; }
        public string AGVmodel { get; set; }
        public string code1agv { get; set; }
        public string code2agv { get; set; }
        public string code3agv { get; set; }
        public string code4agv { get; set; }
        public string code5agv { get; set; }
        public string end567 { get; set; }
        public string end8 { get; set; }
        public string end9 { get; set; }
        public string endOOB { get; set; }
        public string KStart1 { get; set; }
        public string KStart2 { get; set; }
        public string KStart3 { get; set; }
        public string KStart4 { get; set; }
        public string KStart5 { get; set; }
        public string AGVmodel2 { get; set; }
        public string AGVOOBmodel { get; set; }
        public string Txtvalue { get; set; }
    }
}
