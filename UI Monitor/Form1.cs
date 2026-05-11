using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;

namespace GiaoDien_DieuKhien
{
    public partial class Form1 : Form
    {
        Int32 do1, do2, xanh1, xanh2, vang1, vang2;
        Int32 mode = 0;
        Int32 timeline, timelimit;
        Int32 ht_do1, ht_do2, ht_xanh1, ht_xanh2, ht_vang1, ht_vang2;
        Int32 reset_status = 0;
        byte[] transmit;
        byte[] transmit_activation;
        public Form1()
        {
            InitializeComponent();
            timerRealTime.Start();
            timerControlLed.Enabled = false;
            transmit = new byte[6];  //   ['A'][bit H cua led DON][bit L cua led DON] ['B'][bit H cua led 7 thanh][bit thap cua led 7 thanh]
            transmit_activation = new byte[1];
            /*
             * Khung truyền dữ liệu ra cổng COM
             * Led đơn
             * ['A'][0][<giá trị để một LED làn 1 sáng và một LED làn 2 sáng>]
             * Led 7 thanh
             * ['B'][byteCao<làn đường 1>][byteThap<làn đường 2>]
             * sử dụng 2 ký tự A và B để giúp vi điều khiển nhận dạng dữ liệu
             */
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] ports = SerialPort.GetPortNames();

            foreach (string port in ports)
            {
                comboBoxPortName.Items.Add(port);
            }

        }
        private void buttonReLoad_Click(object sender, EventArgs e)
        {
            try
            {
                // Xóa danh sách cũ trước khi tải mới
                comboBoxPortName.Items.Clear();

                // Lấy danh sách tất cả các cổng COM khả dụng
                string[] ports = SerialPort.GetPortNames();

                // Thêm các cổng vào ComboBox
                comboBoxPortName.Items.AddRange(ports);

                // Nếu có ít nhất một cổng, chọn mặc định là cổng đầu tiên
                if (ports.Length > 0)
                {
                    comboBoxPortName.SelectedIndex = 0;
                }
                else
                {
                    // Hiển thị thông báo nếu không có cổng COM nào
                    MessageBox.Show("Không tìm thấy cổng COM nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi tải danh sách cổng COM: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void comboBoxPortName_SelectedIndexChanged(object sender, EventArgs e)
        {
            serialPort_Connect.PortName = comboBoxPortName.Text;
        }
        private void buttonConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxPortName.Text == "")
                {
                    MessageBox.Show("Lỗi: " + "cổng COM chưa được chọn!",
                                    "Warning",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
                else
                {
                    if (!serialPort_Connect.IsOpen)
                    {
                        comboBoxPortName.Enabled = false;
                        serialPort_Connect.Open();
                        buttonConnect.BackColor = Color.Green;
                        buttonConnect.Text = "Disconnect";
                    }
                    else
                    {
                        timerControlLed.Enabled = false;
                        comboBoxPortName.Enabled = true;
                        serialPort_Connect.Close();
                        buttonConnect.BackColor = Color.White;
                        buttonConnect.Text = "Connect";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi" + ex.Message);
            }
        }
        //============== thời gian thực ======================                
        private void timerRealTime_Tick(object sender, EventArgs e)
        {
            RealTime.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");
        }
        private void Set_Initial_status_LED()
        {
            LEDRED1.BackColor = Color.Black;
            LEDRED2.BackColor = Color.Black;
            LEDGREEN1.BackColor = Color.Black;
            LEDGREEN2.BackColor = Color.Black;
            LEDYELLOW1.BackColor = Color.Black;
            LEDYELLOW2.BackColor = Color.Black;
            Time1.ForeColor = Color.Black;
            Time2.ForeColor = Color.Black;
        }
        //============== Đổi từ chế độ khách sang các chế độ khác =================
        private void Exit_Customer_mode()
        {
            buttonCustomer.BackColor = Color.White;
            buttonCheck.Enabled = false;
            buttonCustomerStart.Enabled = false;
            Set_Initial_Value_textboxLED();
        }                
        //============== thiết lập thời gian sáng cho LED =========================
        private void Set_Time_LED_AutoMode(Int32 giatrido1, Int32 giatrixanh1, Int32 giatrivang1)
        {
            // giá trị đếm ngược
            ht_do1 = giatrido1; ht_xanh1 = giatrixanh1; ht_vang1 = giatrivang1;
            ht_do2 = giatrixanh1 + giatrivang1;
            ht_vang2 = giatrivang1;
            ht_xanh2 = giatrido1 - giatrivang1;
            // giá trị so sánh trong câu lệnh điều kiện
            do1 = giatrido1;
            xanh2 = giatrido1 - giatrivang1;
            xanh1 = giatrido1 + giatrixanh1;
            timelimit = giatrido1 + giatrixanh1 + giatrivang1;
        }

        
        //============== chế độ 1 ===========================
        //============== làn ưu tiên ========================
        private void button1_Click(object sender, EventArgs e)
        {
            if (!serialPort_Connect.IsOpen)
            {
                MessageBox.Show("Lỗi: " + "cổng COM chưa được chọn!",
                                    "Warning",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
            }
            else
            {
                if (button1.BackColor == Color.White)
                {
                    button1.BackColor = Color.Green;
                    button2.BackColor = Color.White;
                    button3.BackColor = Color.White;
                    buttonCustomer.BackColor = Color.White;
                    Set_Initial_status_LED();
                    if (mode != 1)
                    {
                        if (mode == 4) Exit_Customer_mode();
                        timerControlLed.Enabled = false;
                        mode = 1;
                        timeline = 0;
                        reset_status = 0;
                        timerControlLed.Enabled = true;
                    }
                }
                else
                {
                    button1.BackColor = Color.White;
                    button2.BackColor = Color.White;
                    button3.BackColor = Color.White;
                    buttonCustomer.BackColor = Color.White;
                    Set_Initial_status_LED();
                    timerControlLed.Enabled = false;
                }
            }

        }
        //============== chế độ 2 ===========================
        //============== không ưu tiên ======================
        private void button2_Click(object sender, EventArgs e)
        {
            if (!serialPort_Connect.IsOpen)
            {
                MessageBox.Show("Lỗi: " + "cổng COM chưa được chọn!",
                                    "Warning",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
            }
            else
            {
                if (button2.BackColor == Color.White)
                {
                    button1.BackColor = Color.White;
                    button2.BackColor = Color.Green;
                    button3.BackColor = Color.White;
                    buttonCustomer.BackColor = Color.White;
                    Set_Initial_status_LED();
                    if (mode != 2)
                    {
                        if (mode == 4) Exit_Customer_mode();
                        timerControlLed.Enabled = false;
                        mode = 2;
                        timeline = 0;
                        reset_status = 0;
                        timerControlLed.Enabled = true;
                    }
                }
                else
                {
                    button1.BackColor = Color.White;
                    button2.BackColor = Color.White;
                    button3.BackColor = Color.White;
                    buttonCustomer.BackColor = Color.White;
                    Set_Initial_status_LED();
                    timerControlLed.Enabled = false;
                }
            }
        }
        //============== chế độ 3 ============================
        //============== đi chậm =============================
        private void button3_Click(object sender, EventArgs e)
        {
            if (!serialPort_Connect.IsOpen)
            {
                MessageBox.Show("Lỗi: " + "cổng COM chưa được chọn!",
                                    "Warning",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
            }
            else
            {
                if (button3.BackColor == Color.White)
                {
                    button1.BackColor = Color.White;
                    button2.BackColor = Color.White;
                    button3.BackColor = Color.Green;
                    buttonCustomer.BackColor = Color.White;
                    Set_Initial_status_LED();
                    if (mode != 3)
                    {
                        if (mode == 4) Exit_Customer_mode();
                        timerControlLed.Enabled = false;
                        mode = 3;
                        timeline = 0;
                        reset_status = 0;
                        timerControlLed.Enabled = true;
                    }
                }
                else
                {
                    button1.BackColor = Color.White;
                    button2.BackColor = Color.White;
                    button3.BackColor = Color.White;
                    buttonCustomer.BackColor = Color.White;
                    Set_Initial_status_LED();
                    timerControlLed.Enabled = false;
                }
            }
        }
        //============== Điều khiển LED ======================
        private void Status_Of_LED(Int32 status_light = 0)
        {
            Set_Initial_status_LED();
            if (status_light == 1)
            {
                Time1.ForeColor = Color.Red;
                Time2.ForeColor = Color.Green;
                LEDRED1.BackColor = Color.Red;
                LEDGREEN2.BackColor = Color.Green;
            }
            else if (status_light == 2)
            {
                Time1.ForeColor = Color.Red;
                Time2.ForeColor = Color.Yellow;
                LEDRED1.BackColor = Color.Red;
                LEDYELLOW2.BackColor = Color.Yellow;
            }
            else if (status_light == 3)
            {
                Time1.ForeColor = Color.Green;
                Time2.ForeColor = Color.Red;
                LEDGREEN1.BackColor = Color.Green;
                LEDRED2.BackColor = Color.Red;

            }
            else if (status_light == 4)
            {
                Time1.ForeColor = Color.Yellow;
                Time2.ForeColor = Color.Red;
                LEDYELLOW1.BackColor = Color.Yellow;
                LEDRED2.BackColor = Color.Red;
            }   
            else
            {
                Set_Initial_status_LED();
            }    
        }
        
        //============== tùy chỉnh thời gian điều khiển LED ======================
        private void TextBoxReadOnly(Boolean giatri = true)
        {
            textBoxRED1.ReadOnly = giatri;
            textBoxGREEN1.ReadOnly = giatri;
            textBoxYELLOW1.ReadOnly = giatri;
        }
        private void buttonCustomer_Click(object sender, EventArgs e)
        {
            if (!serialPort_Connect.IsOpen)
            {
                MessageBox.Show("Lỗi: " + "cổng COM chưa được chọn!",
                                    "Warning",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
            }
            else
            {
                mode = 0;
                Set_Initial_status_LED();
                timerControlLed.Enabled = false;
                if (buttonCustomer.BackColor == Color.White)
                {
                    button1.BackColor = Color.White;
                    button2.BackColor = Color.White;
                    button3.BackColor = Color.White;
                    buttonCustomer.BackColor = Color.Green;
                    TextBoxReadOnly(false);
                    buttonCheck.Enabled = true;
                }
                else
                {
                    button1.BackColor = Color.White;
                    button2.BackColor = Color.White;
                    button3.BackColor = Color.White;
                    buttonCustomer.BackColor = Color.White;
                    TextBoxReadOnly(true);
                    buttonCheck.Enabled = false;
                }
            }
        }
        private void Set_Initial_Value_textboxLED(Boolean bandau = true)
        {
            if (!bandau)
            {
                do1 = Convert.ToInt32(textBoxRED1.Text);
                xanh1 = Convert.ToInt32(textBoxGREEN1.Text);
                vang1 = Convert.ToInt32(textBoxYELLOW1.Text);
            }
            else
            {
                textBoxRED1.Text = "0";
                textBoxGREEN1.Text = "0";
                textBoxYELLOW1.Text = "0";
                textBoxRED2.Text = "0";
                textBoxGREEN2.Text = "0";
                textBoxYELLOW2.Text = "0";
            }
        }
        private void buttonCheck_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Initial_Value_textboxLED(false);

                if (do1 > 0 && xanh1 > 0 && vang1 > 0)
                {
                    if (do1 > xanh1 && do1 > vang1)
                    {
                        do2 = xanh1 + vang1;
                        vang2 = vang1;
                        xanh2 = do1 - vang2;
                        textBoxRED2.Text = do2.ToString();
                        textBoxGREEN2.Text = xanh2.ToString();
                        textBoxYELLOW2.Text = vang2.ToString();

                        buttonCustomerStart.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Thiết lập thời gian không hợp lệ\n" +
                                         "Đỏ 1 cần phải lớn hơn Xanh1 và Vàng 1");
                        buttonCustomerStart.Enabled = false;
                        Set_Initial_Value_textboxLED();
                    }
                }
                else if (do1 >= 100 | xanh1 >= 100 | vang1 >= 100)
                {
                    MessageBox.Show("Giá trị thiết lập vượt ngưỡng cho phép\n" +
                                    "Hãy chọn giá trị trong khoảng từ 0 đến 100",
                                    "Error", MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    buttonCustomerStart.Enabled = false;
                    Set_Initial_Value_textboxLED();
                }    
                else
                {
                    MessageBox.Show("Thiết lập thời gian không hợp lệ\n" +
                                     "Thời gian là các số nguyên dương");
                    buttonCustomerStart.Enabled = false;
                    Set_Initial_Value_textboxLED();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                buttonCustomerStart.Enabled = false;
            }
        }
        //============== chế độ customer ============================
        //============== tùy chỉnh thời gian ========================
        private void buttonCustomerStart_Click(object sender, EventArgs e)
        {
            if (mode != 4)
            {
                mode = 4;
                reset_status = 0;
                timeline = 0;
                timerControlLed.Enabled = true;
            }
        }
        //============================================================
        //=========================== PHẦN ===========================
        //=========================== CHẤP ===========================
        //=========================== HÀNH ===========================
        //============================================================

        private void Transmit_Data_UART(Int32 giatriLEDdon1, Int32 giatriLEDdon2,
                                        Int32 landuong1, Int32 landuong2)
        {
            try
            {
                transmit[0] = Convert.ToByte('A');
                transmit[1] = Convert.ToByte(giatriLEDdon1);
                transmit[2] = Convert.ToByte(giatriLEDdon2);
                transmit[3] = Convert.ToByte('B');
                transmit[4] = Convert.ToByte((landuong1 * 100 + landuong2) / 256);
                transmit[5] = Convert.ToByte((landuong1 * 100 + landuong2) % 256);
                serialPort_Connect.Write(transmit, 0, 6);
            }
            catch (Exception ex)
            {
                serialPort_Connect.Close();
                MessageBox.Show("Cổng COM đã bị ngắt kết nối, vui lòng kết nối lại!",
                                    "Error", MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                
            }

        }

        private void timerControlLed_Tick(object sender, EventArgs e)
        {
            if (mode == 1)
            {
                if (reset_status == 0)
                {
                    Set_Time_LED_AutoMode(22, 18, 5); // thay đổi thời gian cho chế độ 1
                    reset_status = 1;
                }
                if (timeline < do1)
                {
                    if (timeline < xanh2)
                    {
                        ht_xanh2 -= 1;
                        ht_do1 -= 1;
                        Status_Of_LED(1);
                        Time1.Text = ht_do1.ToString();
                        Time2.Text = ht_xanh2.ToString();
                        Transmit_Data_UART(0, 17, ht_do1, ht_xanh2);
                    }
                    else if (timeline >= xanh2)
                    {
                        ht_vang2 -= 1;
                        ht_do1 -= 1;
                        Status_Of_LED(2);
                        Time1.Text = ht_do1.ToString();
                        Time2.Text = ht_vang2.ToString();
                        Transmit_Data_UART(0, 33, ht_do1, ht_vang2);
                    }
                }
                else if (timeline >= do1)
                {
                    if (timeline < xanh1)
                    {
                        ht_xanh1 -= 1;
                        ht_do2 -= 1;
                        Status_Of_LED(3);
                        Time1.Text = ht_xanh1.ToString();
                        Time2.Text = ht_do2.ToString();
                        Transmit_Data_UART(0, 10, ht_xanh1, ht_do2);
                    }
                    else if (timeline >= xanh1)
                    {
                        ht_vang1 -= 1;
                        ht_do2 -= 1;
                        Status_Of_LED(4);
                        Time1.Text = ht_vang1.ToString();
                        Time2.Text = ht_do2.ToString();
                        Transmit_Data_UART(0, 12, ht_vang1, ht_do2);
                    }
                }
                timeline = timeline + 1;
                if (timeline >= timelimit)
                {
                    timeline = 0;
                    reset_status = 0;
                }
            }

            else if (mode == 2)
            {
                if (reset_status == 0)
                {
                    Set_Time_LED_AutoMode(30, 25, 5); // thay đổi thời gian cho chế độ 2
                    reset_status = 1;
                }
                if (timeline < do1)
                {
                    if (timeline < xanh2)
                    {
                        ht_xanh2 -= 1;
                        ht_do1 -= 1;
                        Status_Of_LED(1);
                        Time1.Text = ht_do1.ToString();
                        Time2.Text = ht_xanh2.ToString();
                        Transmit_Data_UART(0, 17, ht_do1, ht_xanh2);
                    }
                    else if (timeline >= xanh2)
                    {
                        ht_vang2 -= 1;
                        ht_do1 -= 1;
                        Status_Of_LED(2);
                        Time1.Text = ht_do1.ToString();
                        Time2.Text = ht_vang2.ToString();
                        Transmit_Data_UART(0, 33, ht_do1, ht_vang2);
                    }
                }
                else if (timeline >= do1)
                {
                    if (timeline < xanh1)
                    {
                        ht_xanh1 -= 1;
                        ht_do2 -= 1;
                        Status_Of_LED(3);
                        Time1.Text = ht_xanh1.ToString();
                        Time2.Text = ht_do2.ToString();
                        Transmit_Data_UART(0, 10, ht_xanh1, ht_do2);
                    }
                    else if (timeline >= xanh1)
                    {
                        ht_vang1 -= 1;
                        ht_do2 -= 1;
                        Status_Of_LED(4);
                        Time1.Text = ht_vang1.ToString();
                        Time2.Text = ht_do2.ToString();
                        Transmit_Data_UART(0, 12, ht_vang1, ht_do2);
                    }
                }
                timeline = timeline + 1;
                if (timeline >= timelimit)
                {
                    timeline = 0;
                    reset_status = 0;
                }
            }

            else if (mode == 3)
            {
                if (timeline == 0)
                {
                    LEDYELLOW1.BackColor = Color.Yellow;
                    LEDYELLOW2.BackColor = Color.Yellow;
                    Time1.ForeColor = Color.Black;
                    Time2.ForeColor = Color.Black;
                    Transmit_Data_UART(0, 36, 0, 0);
                }
                else
                {
                    LEDYELLOW1.BackColor = Color.Black;
                    LEDYELLOW2.BackColor = Color.Black;
                    Time1.ForeColor = Color.Black;
                    Time2.ForeColor = Color.Black;
                    Transmit_Data_UART(0, 0, 0, 0);
                }
                timeline = timeline + 1;
                if (timeline > 1) timeline = 0;
            }

            else if (mode == 4)
            {
                if (reset_status == 0)
                {
                    Set_Time_LED_AutoMode(Convert.ToInt32(textBoxRED1.Text), 
                                          Convert.ToInt32(textBoxGREEN1.Text),
                                          Convert.ToInt32(textBoxYELLOW1.Text));
                    reset_status = 1;
                }
                if (timeline < do1)
                {
                    if (timeline < xanh2)
                    {
                        ht_xanh2 -= 1;
                        ht_do1 -= 1;
                        Status_Of_LED(1);
                        Time1.Text = ht_do1.ToString();
                        Time2.Text = ht_xanh2.ToString();
                        Transmit_Data_UART(0, 17, ht_do1, ht_xanh2);
                    }
                    else if (timeline >= xanh2)
                    {
                        ht_vang2 -= 1;
                        ht_do1 -= 1;
                        Status_Of_LED(2);
                        Time1.Text = ht_do1.ToString();
                        Time2.Text = ht_vang2.ToString();
                        Transmit_Data_UART(0, 33, ht_do1, ht_vang2);
                    }
                }
                else if (timeline >= do1)
                {
                    if (timeline < xanh1)
                    {
                        ht_xanh1 -= 1;
                        ht_do2 -= 1;
                        Status_Of_LED(3);
                        Time1.Text = ht_xanh1.ToString();
                        Time2.Text = ht_do2.ToString();
                        Transmit_Data_UART(0, 10, ht_xanh1, ht_do2);
                    }
                    else if (timeline >= xanh1)
                    {
                        ht_vang1 -= 1;
                        ht_do2 -= 1;
                        Status_Of_LED(4);
                        Time1.Text = ht_vang1.ToString();
                        Time2.Text = ht_do2.ToString();
                        Transmit_Data_UART(0, 12, ht_vang1, ht_do2);
                    }
                }
                timeline = timeline + 1;
                if (timeline >= timelimit)
                {
                    timeline = 0;
                    reset_status = 0;
                }
            }
        }
    }
}
