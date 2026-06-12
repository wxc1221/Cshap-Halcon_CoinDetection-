namespace FuseDec
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnDec = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.dataGridViewResult = new System.Windows.Forms.DataGridView();
            this.time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yijiao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wujiao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yiyuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalMoney = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblDecImage = new System.Windows.Forms.Label();
            this.hSmartWindowControlBefore = new HalconDotNet.HSmartWindowControl();
            this.hSmartWindowControlAfter = new HalconDotNet.HSmartWindowControl();
            this.lblLoadImageNum = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnStopGetImage = new System.Windows.Forms.Button();
            this.btnCloseAcq = new System.Windows.Forms.Button();
            this.btnLiveImage = new System.Windows.Forms.Button();
            this.btnSingleGetImage = new System.Windows.Forms.Button();
            this.btnGetAcq = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnModify = new System.Windows.Forms.Button();
            this.txtLight = new System.Windows.Forms.TextBox();
            this.txtExposure = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(63, 24);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(108, 40);
            this.btnLoadImage.TabIndex = 3;
            this.btnLoadImage.Text = "导入图片";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnDec
            // 
            this.btnDec.Location = new System.Drawing.Point(59, 171);
            this.btnDec.Name = "btnDec";
            this.btnDec.Size = new System.Drawing.Size(112, 39);
            this.btnDec.TabIndex = 4;
            this.btnDec.Text = "执行检测";
            this.btnDec.UseVisualStyleBackColor = true;
            this.btnDec.Click += new System.EventHandler(this.btnDec_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Location = new System.Drawing.Point(16, 129);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(82, 36);
            this.btnPrevious.TabIndex = 5;
            this.btnPrevious.Text = "上一张";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(133, 127);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(82, 38);
            this.btnNext.TabIndex = 6;
            this.btnNext.Text = "下一张";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // dataGridViewResult
            // 
            this.dataGridViewResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.time,
            this.yijiao,
            this.wujiao,
            this.yiyuan,
            this.totalMoney});
            this.dataGridViewResult.Location = new System.Drawing.Point(12, 396);
            this.dataGridViewResult.Name = "dataGridViewResult";
            this.dataGridViewResult.RowHeadersWidth = 51;
            this.dataGridViewResult.RowTemplate.Height = 27;
            this.dataGridViewResult.Size = new System.Drawing.Size(744, 151);
            this.dataGridViewResult.TabIndex = 7;
            // 
            // time
            // 
            this.time.HeaderText = "检测时间";
            this.time.MinimumWidth = 6;
            this.time.Name = "time";
            this.time.Width = 125;
            // 
            // yijiao
            // 
            this.yijiao.HeaderText = "一角个数";
            this.yijiao.MinimumWidth = 6;
            this.yijiao.Name = "yijiao";
            this.yijiao.Width = 125;
            // 
            // wujiao
            // 
            this.wujiao.HeaderText = "五角个数";
            this.wujiao.MinimumWidth = 6;
            this.wujiao.Name = "wujiao";
            this.wujiao.Width = 125;
            // 
            // yiyuan
            // 
            this.yiyuan.HeaderText = "一元个数";
            this.yiyuan.MinimumWidth = 6;
            this.yiyuan.Name = "yiyuan";
            this.yiyuan.Width = 125;
            // 
            // totalMoney
            // 
            this.totalMoney.HeaderText = "总钱数";
            this.totalMoney.MinimumWidth = 6;
            this.totalMoney.Name = "totalMoney";
            this.totalMoney.Width = 125;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblDecImage);
            this.groupBox1.Controls.Add(this.btnLoadImage);
            this.groupBox1.Controls.Add(this.btnPrevious);
            this.groupBox1.Controls.Add(this.btnDec);
            this.groupBox1.Controls.Add(this.btnNext);
            this.groupBox1.Location = new System.Drawing.Point(739, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(226, 215);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作中心";
            // 
            // lblDecImage
            // 
            this.lblDecImage.AutoSize = true;
            this.lblDecImage.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDecImage.Location = new System.Drawing.Point(13, 82);
            this.lblDecImage.Name = "lblDecImage";
            this.lblDecImage.Size = new System.Drawing.Size(133, 18);
            this.lblDecImage.TabIndex = 7;
            this.lblDecImage.Text = "准备检测中***";
            // 
            // hSmartWindowControlBefore
            // 
            this.hSmartWindowControlBefore.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.hSmartWindowControlBefore.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.hSmartWindowControlBefore.HDoubleClickToFitContent = true;
            this.hSmartWindowControlBefore.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            this.hSmartWindowControlBefore.HImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hSmartWindowControlBefore.HKeepAspectRatio = true;
            this.hSmartWindowControlBefore.HMoveContent = true;
            this.hSmartWindowControlBefore.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            this.hSmartWindowControlBefore.Location = new System.Drawing.Point(12, 19);
            this.hSmartWindowControlBefore.Margin = new System.Windows.Forms.Padding(0);
            this.hSmartWindowControlBefore.Name = "hSmartWindowControlBefore";
            this.hSmartWindowControlBefore.Size = new System.Drawing.Size(358, 317);
            this.hSmartWindowControlBefore.TabIndex = 2;
            this.hSmartWindowControlBefore.WindowSize = new System.Drawing.Size(358, 317);
            this.hSmartWindowControlBefore.Load += new System.EventHandler(this.hSmartWindowControl1_Load);
            // 
            // hSmartWindowControlAfter
            // 
            this.hSmartWindowControlAfter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.hSmartWindowControlAfter.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.hSmartWindowControlAfter.HDoubleClickToFitContent = true;
            this.hSmartWindowControlAfter.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            this.hSmartWindowControlAfter.HImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hSmartWindowControlAfter.HKeepAspectRatio = true;
            this.hSmartWindowControlAfter.HMoveContent = true;
            this.hSmartWindowControlAfter.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            this.hSmartWindowControlAfter.Location = new System.Drawing.Point(384, 19);
            this.hSmartWindowControlAfter.Margin = new System.Windows.Forms.Padding(0);
            this.hSmartWindowControlAfter.Name = "hSmartWindowControlAfter";
            this.hSmartWindowControlAfter.Size = new System.Drawing.Size(352, 317);
            this.hSmartWindowControlAfter.TabIndex = 9;
            this.hSmartWindowControlAfter.WindowSize = new System.Drawing.Size(352, 317);
            // 
            // lblLoadImageNum
            // 
            this.lblLoadImageNum.AutoSize = true;
            this.lblLoadImageNum.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblLoadImageNum.Location = new System.Drawing.Point(12, 358);
            this.lblLoadImageNum.Name = "lblLoadImageNum";
            this.lblLoadImageNum.Size = new System.Drawing.Size(135, 20);
            this.lblLoadImageNum.TabIndex = 10;
            this.lblLoadImageNum.Text = "图片还未加载";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnStopGetImage);
            this.groupBox2.Controls.Add(this.btnCloseAcq);
            this.groupBox2.Controls.Add(this.btnLiveImage);
            this.groupBox2.Controls.Add(this.btnSingleGetImage);
            this.groupBox2.Controls.Add(this.btnGetAcq);
            this.groupBox2.Location = new System.Drawing.Point(983, 28);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(225, 183);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "相机操作";
            // 
            // btnStopGetImage
            // 
            this.btnStopGetImage.Location = new System.Drawing.Point(117, 122);
            this.btnStopGetImage.Name = "btnStopGetImage";
            this.btnStopGetImage.Size = new System.Drawing.Size(102, 34);
            this.btnStopGetImage.TabIndex = 4;
            this.btnStopGetImage.Text = "停止采集";
            this.btnStopGetImage.UseVisualStyleBackColor = true;
            this.btnStopGetImage.Click += new System.EventHandler(this.btnStopGetImage_Click);
            // 
            // btnCloseAcq
            // 
            this.btnCloseAcq.Location = new System.Drawing.Point(117, 24);
            this.btnCloseAcq.Name = "btnCloseAcq";
            this.btnCloseAcq.Size = new System.Drawing.Size(88, 31);
            this.btnCloseAcq.TabIndex = 3;
            this.btnCloseAcq.Text = "关闭相机";
            this.btnCloseAcq.UseVisualStyleBackColor = true;
            this.btnCloseAcq.Click += new System.EventHandler(this.btnCloseAcq_Click);
            // 
            // btnLiveImage
            // 
            this.btnLiveImage.Location = new System.Drawing.Point(16, 120);
            this.btnLiveImage.Name = "btnLiveImage";
            this.btnLiveImage.Size = new System.Drawing.Size(95, 36);
            this.btnLiveImage.TabIndex = 2;
            this.btnLiveImage.Text = "实时采集";
            this.btnLiveImage.UseVisualStyleBackColor = true;
            this.btnLiveImage.Click += new System.EventHandler(this.btnLiveImage_Click);
            // 
            // btnSingleGetImage
            // 
            this.btnSingleGetImage.Location = new System.Drawing.Point(16, 73);
            this.btnSingleGetImage.Name = "btnSingleGetImage";
            this.btnSingleGetImage.Size = new System.Drawing.Size(95, 33);
            this.btnSingleGetImage.TabIndex = 1;
            this.btnSingleGetImage.Text = "单次采集";
            this.btnSingleGetImage.UseVisualStyleBackColor = true;
            this.btnSingleGetImage.Click += new System.EventHandler(this.btnSingleGetImage_Click);
            // 
            // btnGetAcq
            // 
            this.btnGetAcq.Location = new System.Drawing.Point(16, 24);
            this.btnGetAcq.Name = "btnGetAcq";
            this.btnGetAcq.Size = new System.Drawing.Size(95, 31);
            this.btnGetAcq.TabIndex = 0;
            this.btnGetAcq.Text = "获取相机";
            this.btnGetAcq.UseVisualStyleBackColor = true;
            this.btnGetAcq.Click += new System.EventHandler(this.btnGetAcq_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnModify);
            this.groupBox3.Controls.Add(this.txtLight);
            this.groupBox3.Controls.Add(this.txtExposure);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Location = new System.Drawing.Point(739, 240);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(215, 150);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "简单修改相机参数";
            // 
            // btnModify
            // 
            this.btnModify.Location = new System.Drawing.Point(50, 104);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(87, 34);
            this.btnModify.TabIndex = 4;
            this.btnModify.Text = "确认修改";
            this.btnModify.UseVisualStyleBackColor = true;
            // 
            // txtLight
            // 
            this.txtLight.Location = new System.Drawing.Point(92, 67);
            this.txtLight.Name = "txtLight";
            this.txtLight.Size = new System.Drawing.Size(100, 25);
            this.txtLight.TabIndex = 3;
            // 
            // txtExposure
            // 
            this.txtExposure.Location = new System.Drawing.Point(92, 32);
            this.txtExposure.Name = "txtExposure";
            this.txtExposure.Size = new System.Drawing.Size(100, 25);
            this.txtExposure.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(13, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "亮度：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(13, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "曝光度：";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1220, 672);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lblLoadImageNum);
            this.Controls.Add(this.hSmartWindowControlAfter);
            this.Controls.Add(this.hSmartWindowControlBefore);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridViewResult);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnDec;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.DataGridView dataGridViewResult;
        private System.Windows.Forms.DataGridViewTextBoxColumn time;
        private System.Windows.Forms.DataGridViewTextBoxColumn yijiao;
        private System.Windows.Forms.DataGridViewTextBoxColumn wujiao;
        private System.Windows.Forms.DataGridViewTextBoxColumn yiyuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalMoney;
        private System.Windows.Forms.GroupBox groupBox1;
        private HalconDotNet.HSmartWindowControl hSmartWindowControlBefore;
        private HalconDotNet.HSmartWindowControl hSmartWindowControlAfter;
        private System.Windows.Forms.Label lblLoadImageNum;
        private System.Windows.Forms.Label lblDecImage;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnLiveImage;
        private System.Windows.Forms.Button btnSingleGetImage;
        private System.Windows.Forms.Button btnGetAcq;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnStopGetImage;
        private System.Windows.Forms.Button btnCloseAcq;
        private System.Windows.Forms.Button btnModify;
        private System.Windows.Forms.TextBox txtLight;
        private System.Windows.Forms.TextBox txtExposure;
    }
}

