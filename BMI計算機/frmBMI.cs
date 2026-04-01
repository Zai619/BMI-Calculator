using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace BMI計算機
{
    public partial class frmBMI : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        // 這是 Windows 定義的「設定提示文字」的代碼
        private const int EM_SETCUEBANNER = 0x1501;
        public frmBMI()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            bool isHeightValid = Double.TryParse(this.txtHeight.Text, out double dH);
            bool isWeightValid = Double.TryParse(this.txtWeight.Text, out double dW);

            string[] strResultList = { "體重過輕", "健康體位", "體位過重", "輕度肥胖", "中度肥胖", "重度肥胖" };
            Color[] colorList = { Color.LightBlue, Color.LightGreen, Color.Orange, Color.DarkOrange, Color.Red, Color.Purple };

            if (!isHeightValid)
            {
                MessageBox.Show("請輸入有效身高數值", "身高值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            else
            {
                if (dH < 0)
                {
                    MessageBox.Show("身高必須大於零","身高值錯誤",MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (!isWeightValid)
            {
                MessageBox.Show("請輸入有效體重數值", "體重值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            else
            {
                if(dW < 0)
                {
                    MessageBox.Show("體重必須大於零", "體重值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }
            }

                dH = dH / 100.0;



            double dBMI = dW / (dH * dH);
            Color colorResult = Color.White;
            int iResultIndex = 0;

            if(dBMI >= 35)
            {
                iResultIndex = 5;
            }
            else if(dBMI >= 30){
                iResultIndex = 4;

            }
            else if( dBMI >= 27)
            {
                iResultIndex = 3;

            }
            else if(dBMI >= 24)
            {
                iResultIndex = 2;

            }
            else if(dBMI >= 18.5)
            {
                iResultIndex = 1;

            }
            else
            {
                iResultIndex = 0;
            }

            colorResult = colorList[iResultIndex];
            this.lblResult.Text = $"{dBMI:F2} ({strResultList[iResultIndex]})";
            this.lblResult.BackColor = colorResult;
        }

        private void lblWeight_Click(object sender, EventArgs e)
        {

        }

        private void grpOutput_Enter(object sender, EventArgs e)
        {

        }

        private void frmBMI_Load(object sender, EventArgs e)
        {
            SendMessage(txtHeight.Handle, EM_SETCUEBANNER, 1, "請輸入身高 (cm)...");
            SendMessage(txtWeight.Handle, EM_SETCUEBANNER, 1, "請輸入體重 (kg)...");

        }

        private void txtWeight_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
