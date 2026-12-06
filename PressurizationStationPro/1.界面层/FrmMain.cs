using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using xbd.ControlLib;
using xbd.s7netplus;
using Timer = System.Windows.Forms.Timer;

namespace PressurizationStationPro
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();

            this.updateTimer.Interval = 500;
            this.updateTimer.Tick += UpdateTimer_Tick;
            this.updateTimer.Start();

            this.Load += FrmMain_Load;
            this.FormClosing += FrmMain_FormClosing;
        }

        #region 字段和属性
        /// <summary>
        /// 配置系统信息文件路径
        /// </summary>
        private string sysinfoPath = Application.StartupPath + "\\Sysinfo.ini";

        /// <summary>
        /// 系统配置文件服务对象
        /// </summary>
        private SysInfoService infoService = new SysInfoService();

        /// <summary>
        /// 系统配置对象
        /// </summary>
        private SysInfo sysInfo = new SysInfo();

        /// <summary>
        /// 多线程取消源
        /// </summary>
        private CancellationTokenSource cts;

        private PlcDataService dataService = new PlcDataService();

        private Timer updateTimer = new Timer();

        /// <summary>
        /// 第一次扫描标志位
        /// </summary>
        private bool FirstScan = true;

        private MessageFilter messageFilter;

        /// <summary>
        /// 登录时间
        /// </summary>
        private DateTime LoginTime = DateTime.Now;

        //摄像头采集对象
        private CameraHelper camera = null;
        private void btn_ParamSet_Click(object sender, EventArgs e)
        {
            if (!CheckRole(RoleName.工程师, "当前未登录或权限不足，只有工程师和管理员可以设置参数！"))
                return;

            new FrmParamSet(this.sysInfo, this.infoService, this.sysinfoPath).ShowDialog();
        }


        private HistoryDataService historyDataService = new HistoryDataService();

        /// <summary>
        /// 最后一次数据采集时间
        /// </summary>
        private DateTime lastTime = DateTime.Now;

        #endregion

        private bool CheckRole(RoleName minRole, string message)
        {
            if (Program.CurrentUser == null || (int)Program.CurrentUser.RoleName < (int)minRole)
            {
                new FrmMsgNoAck(message, "权限提示").ShowDialog();
                return false;
            }
            return true;
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            this.lbl_Time.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + new CultureInfo("zh-CN").DateTimeFormat.GetDayName(DateTime.Now.DayOfWeek);

            this.led_PLCState.State = dataService.isConnected;


            //如果大于零才启用该功能，鼠标键盘无操作
            if (sysInfo.ScreenTime > 0)
            {
                Program.TickCount++;

                if (sysInfo.ScreenTime * 1000 / this.updateTimer.Interval == Program.TickCount)
                {
                    //锁屏 调用WinDows底层API
                    LockWorkStation();

                }
            }

            //启用用户自动注销功能
            if (sysInfo.LogoffTime > 0)
            {
                if (Program.CurrentUser != null)
                {
                    TimeSpan timeSpan = DateTime.Now - this.LoginTime;

                    if (timeSpan.TotalSeconds > sysInfo.LogoffTime)
                    {
                        Program.CurrentUser = null;
                        this.btn_UserLogin.Text = "用户登录";
                        this.lbl_User.Text = "未登录";
                    }
                }
            }
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            camera?.StopCamera();
            updateTimer.Stop();
            cts?.Cancel();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.sysInfo = infoService.GetSysInfoFromPath(sysinfoPath);

            if (sysInfo == null)
            {
                new FrmMsgNoAck("系统配置加载失败！", "系统配置").ShowDialog();
                return;
            }

            if (sysInfo.ScreenTime > 0)
            {
                messageFilter = new MessageFilter();
                Application.AddMessageFilter(messageFilter);
            }

            cts = new CancellationTokenSource();

            Task.Run(new Action(() =>
            {
                PLCComminication();
            }));

            //采集摄像头
            this.camera = new CameraHelper(sysInfo.CameraIndex, this.vsp_Panel);
            this.camera.StartCamera();
        }

        private void PLCComminication()
        {
            while (!cts.IsCancellationRequested)
            {
                //已经连接成功
                if (dataService.isConnected)
                {
                    var data = dataService.ReadPlcDate();

                    if (data.IsSuccess)
                    {
                        //清零错误次数
                        dataService.AllowErrorTimes = 0;
                        //更新
                        this.Invoke(new Action(() => this.UpdateUIData(data.Content)));
                        //逻辑

                        //存储
                        int timeSpan = DateTime.Now.Second - lastTime.Second;

                        if (timeSpan == 1 || timeSpan == -59)
                        {
                            historyDataService.AddHistoryData(new HistoryData()
                            {
                                InsertTime = DateTime.Now,
                                PressureIn = data.Content.PressureIn.ToString("f2"),
                                PressureOut = data.Content.PressureOut.ToString("f2"),
                                TempIn1 = data.Content.TempIn1.ToString("f2"),
                                TempIn2 = data.Content.TempIn2.ToString("f2"),
                                TempOut = data.Content.TempOut.ToString("f2"),
                                PressureTank1 = data.Content.PressureTank1.ToString("f2"),
                                PressureTank2 = data.Content.PressureTank2.ToString("f2"),
                                LevelTank1 = data.Content.LevelTank1.ToString("f2"),
                                LevelTank2 = data.Content.LevelTank2.ToString("f2"),
                                PressureTankOut = data.Content.PressureTankOut.ToString("f2"),


                            });
                        }
                        lastTime = DateTime.Now;
                    }
                    else
                    {
                        //容错次数
                        dataService.ErrorTimes++;
                        if (dataService.ErrorTimes >= dataService.AllowErrorTimes)
                        {
                            dataService.isConnected = false;
                            this.Invoke(new Action(() => this.led_PLCState.State = false));
                        }

                    }
                    Thread.Sleep(300);
                }
                //连接
                else
                {
                    //如果是第一次扫描，直接连接
                    //如果不是第一次扫描，先断开再重新连接
                    if (!dataService.IsFirstScan)
                    {
                        //重连周期
                        Thread.Sleep(3000);
                        //断开连接
                        dataService.DisConnect();
                    }
                    else
                    {
                        dataService.IsFirstScan = false;
                    }

                    //连接
                    var result = dataService.Connect(this.sysInfo);

                    dataService.isConnected = result.IsSuccess;
                    this.Invoke(new Action(() => this.led_PLCState.State = dataService.isConnected));
                }

            }
        }



        /// <summary>
        /// 通用更新Ui界面
        /// </summary>
        /// <param name="plcData"></param>
        private void UpdateUIData(PlcData plcData)
        {
            if (this.InvokeRequired)
            {
                try
                {
                    //委托处理
                    this.Invoke(new Action<PlcData>(UpdateUIData), plcData);
                }
                catch (Exception)
                {

                    return;
                }

            }
            else
            {
                if (FirstScan)
                {
                    //第一次扫描执行，以后不执行
                    this.toggle_Pump1.Checked = plcData.InPump1State;
                    this.toggle_Pump1.Checked = plcData.InPump1State;
                    FirstScan = false;
                }


                //左侧仪表
                this.lbl_PressureIn.Text = plcData.PressureIn.ToString("f2") + " bar";
                this.lbl_PressureOut.Text = plcData.PressureOut.ToString("f2") + " bar";
                this.meter_PresssureIn.Value = plcData.PressureIn;
                this.meter_PresssureOut.Value = plcData.PressureOut;

                //底侧仪表
                this.ms_TempIn1.ParamValue = plcData.TempIn1;
                this.ms_TempIn2.ParamValue = plcData.TempIn2;
                this.ms_TempOut.ParamValue = plcData.TempOut;
                this.ms_PressureTank1.ParamValue = plcData.PressureTank1;
                this.ms_PressureTank2.ParamValue = plcData.PressureTank2;
                this.ms_PressureTankOut.ParamValue = plcData.PressureTankOut;

                //系统状态
                this.led_RunState.State = plcData.SysRunState;
                this.led_SysAlarmState.State = !plcData.SysAlarmState;

                //系统参数
                this.lbl_PressureTank1.Text = plcData.PressureTank1.ToString("f2");
                this.lbl_LevelTank1.Text = plcData.PressureTank1.ToString("f2");
                this.lbl_PressureTank2.Text = plcData.PressureTank2.ToString("f2");
                this.lbl_LevelTank2.Text = plcData.LevelTank2.ToString("f2");
                this.lbl_PressureTankOut.Text = plcData.PressureTankOut.ToString("f2");

                //流程图数据
                this.lbl_TempIn1.Text = plcData.TempIn1.ToString("f2");
                this.lbl_TempIn2.Text = plcData.TempIn2.ToString("f2");
                this.lbl_TempInOut.Text = plcData.TempOut.ToString("f2");

                this.pum_In1.IsRun = plcData.InPump1State;
                this.pum_In2.IsRun = plcData.InPump2State;


                this.valve_In.State = plcData.ValveInState;
                this.valve_Out.State = plcData.ValveOutState;

                this.motor_Pump1.PumpState = plcData.CirclePump1State ? PumpState.运行 : PumpState.停止;
                this.motor_Pump2.PumpState = plcData.CirclePump2State ? PumpState.运行 : PumpState.停止;

                //量程
                this.wave_Tank1.Value = Convert.ToInt32((plcData.LevelTank1 / 2.0f) * 100.0f);
                this.wave_Tank2.Value = Convert.ToInt32((plcData.LevelTank2 / 2.0f) * 100.0f);

                this.lbl_PreTankOut.Text = plcData.PressureOut.ToString("f2");

                this.btn_Pump1.Text = plcData.CirclePump1State ? "停止" : "启动";
                this.btn_Pump2.Text = plcData.CirclePump2State ? "停止" : "启动";

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {


        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_Pump1_Click(object sender, EventArgs e)
        {

            dataService.CirclePump1Control(this.btn_Pump1.Text == "启动");

        }

        private void btn_Pump2_Click(object sender, EventArgs e)
        {
            dataService.CirclePump2Control(this.btn_Pump2.Text == "启动");
        }

        private void toggle_Pump1_CheckedChanged(object sender, EventArgs e)
        {
            if (dataService.InPump1Control(this.toggle_Pump1.Checked) == false)
            {
                this.toggle_Pump1.CheckedChanged -= toggle_Pump1_CheckedChanged;
                this.toggle_Pump1.Checked = !this.toggle_Pump1.Checked;
                this.toggle_Pump1.CheckedChanged += toggle_Pump1_CheckedChanged;
            }
        }

        private void toggle_Pump2_CheckedChanged(object sender, EventArgs e)
        {
            if (dataService.InPump2Control(this.toggle_Pump2.Checked) == false)
            {
                this.toggle_Pump2.CheckedChanged -= toggle_Pump2_CheckedChanged;
                this.toggle_Pump2.Checked = !this.toggle_Pump2.Checked;
                this.toggle_Pump2.CheckedChanged += toggle_Pump2_CheckedChanged;
            }
        }

        private void Commonvalve_In_DoubleClick(object sender, EventArgs e)
        {
            if (sender is xbdValve valve)

            {
                FrmValveControl frmValveControl = new FrmValveControl(valve.ValveName, valve.State, this.dataService);

                frmValveControl.ShowDialog();
            }
        }

        #region 系统锁屏

        [DllImport("user32")]
        public static extern bool LockWorkStation();


        #endregion

        private void btn_UserLogin_Click(object sender, EventArgs e)
        {
            if (this.btn_UserLogin.Text == "用户登录")
            {
                DialogResult dialogResult = new FrmLogin().ShowDialog();

                if (dialogResult == DialogResult.OK)
                {
                    this.lbl_User.Text = Program.CurrentUser.LoginName;

                    //记录登录时间
                    LoginTime = DateTime.Now;
                    this.btn_UserLogin.Text = "用户管理";

                }
            }
            else
            {
                //加个用户权限判断
                if(Program.CurrentUser!=null && Program.CurrentUser.RoleName ==RoleName.管理员)
                {

                    FrmUserManage frmUserManage = new FrmUserManage();
                    frmUserManage.ShowDialog();
                }
                else
                {
                    new FrmMsgNoAck("当前未登录或登录权限不足！", "权限登录").ShowDialog();
                }

            }


        }

        private void btn_History_Click(object sender, EventArgs e)
        {
            if (!CheckRole(RoleName.工程师, "当前未登录或权限不足，只有工程师和管理员可以查看历史记录！"))
                return;

            new FrmHistory().ShowDialog();
        }

        private void btn_Report_Click(object sender, EventArgs e)
        {
            if (!CheckRole(RoleName.工程师, "当前未登录或权限不足，只有工程师和管理员可以查看数据报表！"))
                return;

            new FrmReport().ShowDialog();
        }

        private void lbl_User_Click(object sender, EventArgs e)
        {
            if (new FrmMsgWithAck("是否确认要注销登录？", "注销用户").ShowDialog() == DialogResult.OK)
            {
                Program.CurrentUser = null;
                this.btn_UserLogin.Text = "用户登录";
                this.lbl_User.Text = "未登录";
            }


        }
    }

    #region 消息筛选器 
    public class MessageFilter : IMessageFilter
    {
        public bool PreFilterMessage(ref Message m)
        {
            //如果检测到有鼠标或则键盘的消息，则使计数为0.....
            if (m.Msg == 0x0200 || m.Msg == 0x0201 || m.Msg == 0x0204 || m.Msg == 0x0207)
            {
                Program.TickCount = 0;
            }
            return false;
        }
    }
    #endregion
}
