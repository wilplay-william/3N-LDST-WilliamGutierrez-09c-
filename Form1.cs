using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3N_LDST_WilliamGutierrez_09c_
{
    public partial class Form1 : Form
    {
        SerialPort ArduinoPort;

        delegate void SetTextDelegate(string valor);

        public Form1()
        {
            InitializeComponent();

            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM6"; //Checar en su computadora
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 6;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);

            this.BtnConectar.Click += BtnConectar_Click;
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            EscribirDato(dato);
        }

        private void EscribirDato(string dato)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new SetTextDelegate(EscribirDato), dato);
                }
                catch { }
            }
            else
            {
                lbTemp.Text = dato;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void BtnConectar_Click(object sender, EventArgs e)
        {
            BtnConectar.Enabled = false;

            try
            {
                if (!ArduinoPort.IsOpen)
                    ArduinoPort.Open();

                if (int.TryParse(tbLimite.Text, out int temperaturaLimite))
                {
                    string LimiteString = temperaturaLimite.ToString();
                    ArduinoPort.Write(LimiteString);
                }
                else
                {
                    MessageBox.Show(
                        "Ingrese un valor correcto en la caja de texto",
                        "Error de Limite de Temperatura",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                lbConexion.Text = "Conexión Correcta";
                lbConexion.ForeColor = System.Drawing.Color.Lime;
            }
            catch
            {
                MessageBox.Show(
                    "Configure el puerto de comunicacion correcto",
                    "Error de COM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnDesconectar_Click(object sender, EventArgs e)
        {
            BtnConectar.Enabled = true;
            BtnDesconectar.Enabled = false;

            if (ArduinoPort.IsOpen)
                ArduinoPort.Close();
            lbConexion.Text = "Desconectado";
            lbConexion.ForeColor = System.Drawing.Color.Red;
            lbTemp.Text = "00.0";
        }
    }
}










