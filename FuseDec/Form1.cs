using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FuseDec
{
    public partial class Form1 : Form
    {
        public List<string> imagePathList = new List<string>();
        public int imageIndex = 0;
        public HObject currentImage;
        public  HTuple hv_AcqHandle;
        public bool isGrabImageLive=false;
        public  Thread threadGrab;

        public Form1()
        {
            InitializeComponent();
        }
        //***********************获取相机采集到的图片**********************************
        public void GetGrabberImage() 
        {

            HOperatorSet.OpenFramegrabber("MediaFoundation", 0, 0, 0, 0, 0, 0, "progressive", -1, "default", -1, "false", "default", "USB2.0_HD_UVC_WebCam_vid_322e&pid_202c&mi_00#7&359322b1&0&0000", 0, -1,out hv_AcqHandle);
            if (hv_AcqHandle != null)
            {
                MessageBox.Show("已成功连接相机！");
            }
            else 
            {
                MessageBox.Show("未连接相机！");
            }
        }
        private void btnGetAcq_Click(object sender, EventArgs e)
        {
            GetGrabberImage();
        }
        //***********************关闭相机*************************
        public void CloseCamera() 
        {
            HOperatorSet.CloseFramegrabber(hv_AcqHandle);
        }
        private void btnCloseAcq_Click(object sender, EventArgs e)
        {
            CloseCamera();

        }
        //********************单次采集相机的图片****************************
        public void GetImageSingle() 
        {
            if (hv_AcqHandle != null)
            {
                HOperatorSet.GrabImageStart(hv_AcqHandle, -1);
                //HOperatorSet.GrabImage(out HObject hImage, hv_AcqHandle);
                HOperatorSet.GrabImageAsync(out HObject hImage, hv_AcqHandle, -1);
                HOperatorSet.DispObj(hImage, this.hSmartWindowControlBefore.HalconWindow);
                this.hSmartWindowControlBefore.SetFullImagePart();

                HDevelopExport hDevelopExport = new HDevelopExport();
                hDevelopExport.action(hImage, hSmartWindowControlAfter.HalconWindow);
                hSmartWindowControlAfter.SetFullImagePart();
            }
            else 
            {
                MessageBox.Show("未获取到相机！");
            }
        }
        private void btnSingleGetImage_Click(object sender, EventArgs e)
        {
            GetImageSingle();
        }
        //********************实时采集相机的图像***********************
        
        public void GetImageLive()
        {
            HObject imageLive;
            while (isGrabImageLive) 
                {            
                if (hv_AcqHandle != null)
                {
                    HOperatorSet.GrabImageStart(hv_AcqHandle, -1);
                    HOperatorSet.GrabImageAsync(out imageLive, hv_AcqHandle, -1);
                    this.Invoke(new Action(()=>
                        {            
                            //this.hSmartWindowControlBefore.HalconWindow.ClearWindow();
                            HOperatorSet.DispObj(imageLive, this.hSmartWindowControlBefore.HalconWindow);
                            this.hSmartWindowControlBefore.SetFullImagePart();
                            HDevelopExport hDevelopExport = new HDevelopExport();
                            hDevelopExport.action(imageLive,hSmartWindowControlAfter.HalconWindow);
                            hSmartWindowControlAfter.SetFullImagePart();
                        }));             
                }
                else
                {
                    MessageBox.Show("未获取到相机！");
                    break;                
                }
               
            }
        }
        private void btnLiveImage_Click(object sender, EventArgs e)
        {
            isGrabImageLive = true;
            threadGrab = new Thread(GetImageLive);
            threadGrab.IsBackground = true;
            threadGrab.Start();
         
        }
        //************************停止实时采集图像*****************************
        public void StopGetImage() 
        {
            isGrabImageLive = false;
        }

        private void btnStopGetImage_Click(object sender, EventArgs e)
        {
            StopGetImage();
        }
        //*****************************选择检测图片将其显示到Hwindow控件中*************************************
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Multiselect = true;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    imagePathList.Clear();
                    imagePathList.AddRange(ofd.FileNames);
                    //通过下标索引来进行展示图片到Hsmartwindowcontrol中
                    ShowImageToHwindow(imageIndex);
                    this.lblLoadImageNum.Text = $"当前导入了{imagePathList.Count}张图片!";
                    this.lblDecImage.Text = $"当前正在检测第{imageIndex+1}/{imagePathList.Count}张图片！";
                
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        //展示选择的图片到Hwindowcontrol控件中的方法
        public void ShowImageToHwindow(int Index) 
        {
            HOperatorSet.ReadImage(out currentImage, imagePathList[Index]);
            hSmartWindowControlBefore.HalconWindow.DispObj(currentImage);
            hSmartWindowControlBefore.SetFullImagePart();
            
        }


        private void btnPrevious_Click(object sender, EventArgs e)
        {
            imageIndex--;
            ShowImageToHwindow(imageIndex);
            this.lblDecImage.Text = $"当前正在检测第{imageIndex+1}/{imagePathList.Count}张图片！";
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            imageIndex++;
            ShowImageToHwindow(imageIndex);
            this.lblDecImage.Text = $"当前正在检测第{imageIndex+1}/{imagePathList.Count}张图片！";
        }
        //********************************************************************************************

        

        private void btnDec_Click(object sender, EventArgs e)
        {
            HDevelopExport developExport = new HDevelopExport();
            HOperatorSet.ReadImage(out HObject imageDec, imagePathList[imageIndex]);
            developExport.action(imageDec, hSmartWindowControlAfter.HalconWindow);
            hSmartWindowControlAfter.SetFullImagePart();
            dataGridViewResult.Rows.Add(DateTime.Now.ToString(), DetectionResult.CoinYiJiaoCount, DetectionResult.CoinWuJiaoCount, DetectionResult.CoinYiYuanCount, DetectionResult.CoinTotalMoney);
        }

        private void hSmartWindowControl1_Load(object sender, EventArgs e)
        {

        }

    }
}
