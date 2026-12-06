using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PressurizationStationPro
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            this.Load +=FrmLogin_Load;
        }

        private SysAdminService sysAdminService = new SysAdminService();

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            var sysAdmins = sysAdminService.QuerySysAdmins();

            if(sysAdmins.Count>0)
            {
                foreach(var item in sysAdmins)
                {
                    this.cmb_User.Items.Add(item.LoginName);
                }
                this.cmb_User.SelectedIndex = 0;
            }
            else
            {
                new FrmMsgNoAck("没用可使用的登录用户，请联系管理员！", "登录提示").ShowDialog();
            }
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            //【1】验证数据
            if(this.cmb_User.SelectedIndex<0)
            {
                new FrmMsgNoAck("请选择登录用户！", "登录提示").ShowDialog();
                return;
            }
            if(string.IsNullOrEmpty(this.txt_Pwd.Text))
            {
                new FrmMsgNoAck("请输入登录密码！", "登录提示").ShowDialog();
                return;
            }
            //【2】封装对象
            SysAdmin sysAdmin = new SysAdmin();
            {
                sysAdmin.LoginName = this.cmb_User.Text.Trim();
                sysAdmin.LoginPwd = this.txt_Pwd.Text.Trim();
            };
            //【3】用户查询
            sysAdmin = sysAdminService.AdminLogin(sysAdmin);
            //【4】判断结果
            if(sysAdmin==null)
            {
                new FrmMsgNoAck("用户名或密码错误！", "登录提示").ShowDialog();
                return;
            }
            else
            {
                this.DialogResult = DialogResult.OK;
                //将登录用户信息保存
                Program.CurrentUser = sysAdmin;
            }

        }

        private void txt_Pwd_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                this.btn_Login_Click(null,null);
            }
        }

        private void lbl_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region 无边框拖动 

        private Point mPoint;
        private void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            mPoint = new Point(e.X, e.Y);
        }

        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(this.Location.X + e.X - mPoint.X, this.Location.Y + e.Y - mPoint.Y);
            }
        }
        #endregion
    }
}
