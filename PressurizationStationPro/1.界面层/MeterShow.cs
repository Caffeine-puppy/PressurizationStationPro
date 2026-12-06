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
    public partial class _1MeterShow : UserControl
    {
        public _1MeterShow()
        {
            InitializeComponent();
        }

        private string paramName = "出水管温度";

        [Browsable(true)]//可见的
        [Category("自定义属性")]//类别
        [Description("设置或获取变量的名称")]//描述
        public string ParamName
        {
            get { return paramName; }
            set
            {
                paramName = value;
                this.lbl_ParamName.Text = paramName;
            }
        }

        private float paramValue = 0.0f;
        [Browsable(true)]//可见的
        [Category("自定义属性")]//类别
        [Description("设置或获取变量的数值")]//描述
        public float ParamValue
        {
            get { return paramValue; }
            set
            {
                //变化更新
                if (paramValue != value)
                {
                    paramValue = value;
                    this.lbl_ParamValue.Text = paramValue.ToString("f2") + " " + unit;
                    this.meter_Param.Value = value;
                }

            }
        }

        private string unit = "℃";
        [Browsable(true)]//可见的
        [Category("自定义属性")]//类别
        [Description("设置或获取变量的单位")]//描述
        public string Unit
        {
            get { return unit; }
            set
            {
                unit = value;
                this.lbl_ParamValue.Text = paramValue.ToString("f2") + " " + unit;
            }
        }


        private float metweMax=100.0f;
        [Browsable(true)]//可见的
        [Category("自定义属性")]//类别
        [Description("设置或获取仪表盘量程最大值")]//描述
        public float meterMax
        {
            get { return metweMax; }
            set
            {
                metweMax = value;
                this.meter_Param.MaxValue = metweMax;
            }
        }

        private float metweMin = 100.0f;
        [Browsable(true)]//可见的
        [Category("自定义属性")]//类别
        [Description("设置或获取仪表盘量程最小值")]//描述
        public float meterMin
        {
            get { return metweMin; }
            set
            {
                metweMin = value;
                this.meter_Param.MinValue = metweMin;
            }
        }


    }
}
