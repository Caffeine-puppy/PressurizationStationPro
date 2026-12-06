namespace PressurizationStationPro
{
    partial class FrmReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmReport));
            this.lbl_Exit = new System.Windows.Forms.Label();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TopPanel = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LevelTank1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PressureTank2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PressureTank1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TempOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TempIn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TempIn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btm_Print = new System.Windows.Forms.Button();
            this.btn_Export = new System.Windows.Forms.Button();
            this.btn_Query = new System.Windows.Forms.Button();
            this.dtp_ReportTime = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.rdb_Avg = new System.Windows.Forms.RadioButton();
            this.rdb_Min = new System.Windows.Forms.RadioButton();
            this.rdb_Max = new System.Windows.Forms.RadioButton();
            this.cmb_ReportType = new System.Windows.Forms.ComboBox();
            this.dgv_Data = new System.Windows.Forms.DataGridView();
            this.PressureOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TopPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.MainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_Exit
            // 
            this.lbl_Exit.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbl_Exit.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_Exit.ForeColor = System.Drawing.Color.White;
            this.lbl_Exit.Location = new System.Drawing.Point(1089, 0);
            this.lbl_Exit.Name = "lbl_Exit";
            this.lbl_Exit.Size = new System.Drawing.Size(61, 58);
            this.lbl_Exit.TabIndex = 3;
            this.lbl_Exit.Text = "X";
            this.lbl_Exit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Exit.Click += new System.EventHandler(this.lbl_Exit_Click);
            // 
            // lbl_Title
            // 
            this.lbl_Title.AutoSize = true;
            this.lbl_Title.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.ForeColor = System.Drawing.Color.White;
            this.lbl_Title.Location = new System.Drawing.Point(56, 17);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(133, 39);
            this.lbl_Title.TabIndex = 3;
            this.lbl_Title.Text = "数据报表";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label1.Location = new System.Drawing.Point(0, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1150, 2);
            this.label1.TabIndex = 1;
            // 
            // TopPanel
            // 
            this.TopPanel.Controls.Add(this.lbl_Exit);
            this.TopPanel.Controls.Add(this.lbl_Title);
            this.TopPanel.Controls.Add(this.pictureBox1);
            this.TopPanel.Controls.Add(this.label1);
            this.TopPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TopPanel.Location = new System.Drawing.Point(0, 0);
            this.TopPanel.Name = "TopPanel";
            this.TopPanel.Size = new System.Drawing.Size(1150, 60);
            this.TopPanel.TabIndex = 1;
            this.TopPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseDown);
            this.TopPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseMove);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PressurizationStationPro.Properties.Resources.Report;
            this.pictureBox1.Location = new System.Drawing.Point(14, 13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(36, 34);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // Column11
            // 
            this.Column11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column11.DataPropertyName = "PressureTankOut";
            this.Column11.HeaderText = "水箱出水压力";
            this.Column11.MinimumWidth = 8;
            this.Column11.Name = "Column11";
            this.Column11.ReadOnly = true;
            this.Column11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column10
            // 
            this.Column10.DataPropertyName = "LevelTank2";
            this.Column10.HeaderText = "水箱液位2";
            this.Column10.MinimumWidth = 8;
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            this.Column10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column10.Width = 85;
            // 
            // LevelTank1
            // 
            this.LevelTank1.DataPropertyName = "LevelTank1";
            this.LevelTank1.HeaderText = "水箱液位1";
            this.LevelTank1.MinimumWidth = 8;
            this.LevelTank1.Name = "LevelTank1";
            this.LevelTank1.ReadOnly = true;
            this.LevelTank1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.LevelTank1.Width = 85;
            // 
            // PressureTank2
            // 
            this.PressureTank2.DataPropertyName = "PressureTank2";
            this.PressureTank2.HeaderText = "水箱压力2";
            this.PressureTank2.MinimumWidth = 8;
            this.PressureTank2.Name = "PressureTank2";
            this.PressureTank2.ReadOnly = true;
            this.PressureTank2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PressureTank2.Width = 85;
            // 
            // PressureTank1
            // 
            this.PressureTank1.DataPropertyName = "PressureTank1";
            this.PressureTank1.HeaderText = "水箱压力1";
            this.PressureTank1.MinimumWidth = 8;
            this.PressureTank1.Name = "PressureTank1";
            this.PressureTank1.ReadOnly = true;
            this.PressureTank1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PressureTank1.Width = 85;
            // 
            // TempOut
            // 
            this.TempOut.DataPropertyName = "TempOut";
            this.TempOut.HeaderText = "出口温度";
            this.TempOut.MinimumWidth = 8;
            this.TempOut.Name = "TempOut";
            this.TempOut.ReadOnly = true;
            this.TempOut.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TempOut.Width = 80;
            // 
            // TempIn2
            // 
            this.TempIn2.DataPropertyName = "TempIn2";
            this.TempIn2.HeaderText = "进口温度2";
            this.TempIn2.MinimumWidth = 8;
            this.TempIn2.Name = "TempIn2";
            this.TempIn2.ReadOnly = true;
            this.TempIn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TempIn2.Width = 85;
            // 
            // TempIn1
            // 
            this.TempIn1.DataPropertyName = "TempIn1";
            this.TempIn1.HeaderText = "进口温度1";
            this.TempIn1.MinimumWidth = 8;
            this.TempIn1.Name = "TempIn1";
            this.TempIn1.ReadOnly = true;
            this.TempIn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TempIn1.Width = 85;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "PressureIn";
            this.Column2.HeaderText = "进口压力";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column2.Width = 80;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "InsertTime";
            this.Column1.HeaderText = "时间日期";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 180;
            // 
            // btm_Print
            // 
            this.btm_Print.BackgroundImage = global::PressurizationStationPro.Properties.Resources.Yellow;
            this.btm_Print.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btm_Print.Location = new System.Drawing.Point(1016, 77);
            this.btm_Print.Name = "btm_Print";
            this.btm_Print.Size = new System.Drawing.Size(126, 45);
            this.btm_Print.TabIndex = 5;
            this.btm_Print.Text = "打印记录";
            this.btm_Print.UseVisualStyleBackColor = true;
            this.btm_Print.Click += new System.EventHandler(this.btm_Print_Click);
            // 
            // btn_Export
            // 
            this.btn_Export.BackgroundImage = global::PressurizationStationPro.Properties.Resources.Green;
            this.btn_Export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Export.Location = new System.Drawing.Point(884, 77);
            this.btn_Export.Name = "btn_Export";
            this.btn_Export.Size = new System.Drawing.Size(126, 45);
            this.btn_Export.TabIndex = 5;
            this.btn_Export.Text = "导出记录";
            this.btn_Export.UseVisualStyleBackColor = true;
            this.btn_Export.Click += new System.EventHandler(this.btn_Export_Click);
            // 
            // btn_Query
            // 
            this.btn_Query.BackgroundImage = global::PressurizationStationPro.Properties.Resources.Pink;
            this.btn_Query.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Query.Location = new System.Drawing.Point(752, 77);
            this.btn_Query.Name = "btn_Query";
            this.btn_Query.Size = new System.Drawing.Size(126, 45);
            this.btn_Query.TabIndex = 5;
            this.btn_Query.Text = "查询记录";
            this.btn_Query.UseVisualStyleBackColor = true;
            this.btn_Query.Click += new System.EventHandler(this.btn_Query_Click);
            // 
            // dtp_ReportTime
            // 
            this.dtp_ReportTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtp_ReportTime.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dtp_ReportTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_ReportTime.Location = new System.Drawing.Point(283, 86);
            this.dtp_ReportTime.Name = "dtp_ReportTime";
            this.dtp_ReportTime.Size = new System.Drawing.Size(191, 35);
            this.dtp_ReportTime.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(205, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 24);
            this.label3.TabIndex = 3;
            this.label3.Text = "日期时间:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(25, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 24);
            this.label2.TabIndex = 3;
            this.label2.Text = "报表类型:";
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.MainPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.MainPanel.Controls.Add(this.rdb_Avg);
            this.MainPanel.Controls.Add(this.rdb_Min);
            this.MainPanel.Controls.Add(this.rdb_Max);
            this.MainPanel.Controls.Add(this.cmb_ReportType);
            this.MainPanel.Controls.Add(this.btm_Print);
            this.MainPanel.Controls.Add(this.btn_Export);
            this.MainPanel.Controls.Add(this.btn_Query);
            this.MainPanel.Controls.Add(this.dtp_ReportTime);
            this.MainPanel.Controls.Add(this.label3);
            this.MainPanel.Controls.Add(this.label2);
            this.MainPanel.Controls.Add(this.dgv_Data);
            this.MainPanel.Controls.Add(this.TopPanel);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(1, 1);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(1154, 614);
            this.MainPanel.TabIndex = 1;
            // 
            // rdb_Avg
            // 
            this.rdb_Avg.AutoSize = true;
            this.rdb_Avg.Font = new System.Drawing.Font("微软雅黑", 12.5F);
            this.rdb_Avg.ForeColor = System.Drawing.Color.White;
            this.rdb_Avg.Location = new System.Drawing.Point(658, 87);
            this.rdb_Avg.Name = "rdb_Avg";
            this.rdb_Avg.Size = new System.Drawing.Size(114, 36);
            this.rdb_Avg.TabIndex = 7;
            this.rdb_Avg.Text = "平均值";
            this.rdb_Avg.UseVisualStyleBackColor = true;
            this.rdb_Avg.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rdb_Min
            // 
            this.rdb_Min.AutoSize = true;
            this.rdb_Min.Font = new System.Drawing.Font("微软雅黑", 12.5F);
            this.rdb_Min.ForeColor = System.Drawing.Color.White;
            this.rdb_Min.Location = new System.Drawing.Point(573, 87);
            this.rdb_Min.Name = "rdb_Min";
            this.rdb_Min.Size = new System.Drawing.Size(114, 36);
            this.rdb_Min.TabIndex = 7;
            this.rdb_Min.Text = "最小值";
            this.rdb_Min.UseVisualStyleBackColor = true;
            this.rdb_Min.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rdb_Max
            // 
            this.rdb_Max.AutoSize = true;
            this.rdb_Max.Checked = true;
            this.rdb_Max.Font = new System.Drawing.Font("微软雅黑", 12.5F);
            this.rdb_Max.ForeColor = System.Drawing.Color.White;
            this.rdb_Max.Location = new System.Drawing.Point(488, 87);
            this.rdb_Max.Name = "rdb_Max";
            this.rdb_Max.Size = new System.Drawing.Size(114, 36);
            this.rdb_Max.TabIndex = 7;
            this.rdb_Max.TabStop = true;
            this.rdb_Max.Text = "最大值";
            this.rdb_Max.UseVisualStyleBackColor = true;
            this.rdb_Max.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // cmb_ReportType
            // 
            this.cmb_ReportType.FormattingEnabled = true;
            this.cmb_ReportType.Location = new System.Drawing.Point(110, 84);
            this.cmb_ReportType.Name = "cmb_ReportType";
            this.cmb_ReportType.Size = new System.Drawing.Size(88, 36);
            this.cmb_ReportType.TabIndex = 6;
            this.cmb_ReportType.SelectedIndexChanged += new System.EventHandler(this.cmb_ReportType_SelectedIndexChanged);
            // 
            // dgv_Data
            // 
            this.dgv_Data.AllowUserToAddRows = false;
            this.dgv_Data.AllowUserToDeleteRows = false;
            this.dgv_Data.AllowUserToResizeColumns = false;
            this.dgv_Data.AllowUserToResizeRows = false;
            this.dgv_Data.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.dgv_Data.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_Data.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Data.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Data.ColumnHeadersHeight = 45;
            this.dgv_Data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Data.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.PressureOut,
            this.TempIn1,
            this.TempIn2,
            this.TempOut,
            this.PressureTank1,
            this.PressureTank2,
            this.LevelTank1,
            this.Column10,
            this.Column11});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_Data.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_Data.EnableHeadersVisualStyles = false;
            this.dgv_Data.Location = new System.Drawing.Point(14, 140);
            this.dgv_Data.MultiSelect = false;
            this.dgv_Data.Name = "dgv_Data";
            this.dgv_Data.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Data.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_Data.RowHeadersWidth = 55;
            this.dgv_Data.RowTemplate.Height = 35;
            this.dgv_Data.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Data.Size = new System.Drawing.Size(1128, 458);
            this.dgv_Data.TabIndex = 2;
            this.dgv_Data.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgv_Data_RowPostPaint);
            // 
            // PressureOut
            // 
            this.PressureOut.DataPropertyName = "PressureOut";
            this.PressureOut.HeaderText = "出口压力";
            this.PressureOut.MinimumWidth = 8;
            this.PressureOut.Name = "PressureOut";
            this.PressureOut.ReadOnly = true;
            this.PressureOut.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PressureOut.Width = 80;
            // 
            // FrmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1156, 616);
            this.Controls.Add(this.MainPanel);
            this.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmReport";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "数据报表";
            this.TopPanel.ResumeLayout(false);
            this.TopPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Data)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Exit;
        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel TopPanel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn LevelTank1;
        private System.Windows.Forms.DataGridViewTextBoxColumn PressureTank2;
        private System.Windows.Forms.DataGridViewTextBoxColumn PressureTank1;
        private System.Windows.Forms.DataGridViewTextBoxColumn TempOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn TempIn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn TempIn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Button btm_Print;
        private System.Windows.Forms.Button btn_Export;
        private System.Windows.Forms.Button btn_Query;
        private System.Windows.Forms.DateTimePicker dtp_ReportTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.DataGridView dgv_Data;
        private System.Windows.Forms.DataGridViewTextBoxColumn PressureOut;
        private System.Windows.Forms.ComboBox cmb_ReportType;
        private System.Windows.Forms.RadioButton rdb_Max;
        private System.Windows.Forms.RadioButton rdb_Avg;
        private System.Windows.Forms.RadioButton rdb_Min;
    }
}