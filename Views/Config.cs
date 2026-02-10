using Sunny.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Windows.Forms;

namespace TestHardLibSad.Views
{
    public partial class ConfigViews : UIForm
    {

        public enum typeConnection { COM, TCP }

        public typeConnection connectionType = typeConnection.COM;
        public string rutaHRL;
        public string rutaGHT;
        public string COM;
        public int rate;
        public string ipTcp;
        public string port;


        List<Panel> panels = new List<Panel>();

        public ConfigViews()
        {
            InitializeComponent();

            getPort();

            panels.Add(panelCOM);
            panels.Add(panelTCP);

            getConfig();

        }

        private void getConfig()
        {
            var r = cmbPorts.FindString(Configuracion.Instance.COM);

            if (Configuracion.Instance.connectionType == "COM")
            {
                rbCOM.Checked = true;
                ShowPanelType(panelCOM);
            }
            else
            {
                ShowPanelType(panelTCP);
                rbTCP.Checked = true;
            }


            cmbPorts.SelectedIndex = r;
            txtIpTcp.Text = Configuracion.Instance.ipSad;
            txtPortTcp.Text = Configuracion.Instance.portSad;
            txtRate.Text = Configuracion.Instance.rate.ToString();

            directFileGHT.Text = Configuracion.Instance.rutaGHT;
            directFileHRL.Text = Configuracion.Instance.rutaHRL;
        }

        public void getPort()
        {
            try
            {
                // Obtener la lista de puertos COM disponibles
                string[] ports = SerialPort.GetPortNames();

                // Verificar si hay puertos disponibles
                if (ports.Length == 0)
                {
                    Console.WriteLine("No se encontraron puertos COM disponibles.");
                }
                else
                {
                    Console.WriteLine("Puertos COM disponibles:");
                    foreach (string port in ports)
                    {
                        cmbPorts.Items.Add(port);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los puertos COM: {ex.Message}");
            }
        }

        private void directFileHRL_ButtonClick(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Seleccionar archivo HRL";
                openFileDialog.Filter = "Archivos de texto (*.hrl)|*.hrl";
                openFileDialog.InitialDirectory = Application.ExecutablePath;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {

                    string filePath = openFileDialog.FileName;

                    string fileName = Path.GetFileName(filePath);

                    string carpeta = Path.GetFileName(Path.GetDirectoryName(filePath));

                    directFileHRL.Text = Path.Combine(carpeta, fileName);

                }
            }
        }

        private void directFileGHT_ButtonClick(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Seleccionar archivo GHT";
                openFileDialog.Filter = "Archivos de texto (*.ght)|*.ght";
                openFileDialog.InitialDirectory = Application.ExecutablePath;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {

                    string filePath = openFileDialog.FileName;

                    string fileName = Path.GetFileName(filePath);

                    string carpeta = Path.GetFileName(Path.GetDirectoryName(filePath));

                    directFileGHT.Text = Path.Combine(carpeta, fileName);

                    rutaGHT = Path.Combine(carpeta, fileName);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Configuracion.Instance.COM = cmbPorts.SelectedText;
            Configuracion.Instance.rate = Int32.Parse(txtRate.Text);
            Configuracion.Instance.rutaHRL = directFileHRL.Text;
            Configuracion.Instance.rutaGHT = directFileGHT.Text;
            Configuracion.Instance.connectionType = connectionType.ToString();
            if (connectionType == typeConnection.TCP)
            {
                Configuracion.Instance.ipSad = txtIpTcp.Text;
                Configuracion.Instance.portSad = txtPortTcp.Text;
            }
            Configuracion.Instance.Guardar();

            Application.Restart();
        }

        private void rbCOM_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCOM.Checked)
            {
                connectionType = typeConnection.COM;
                ShowPanelType(panelCOM);
            }
        }

        private void rbTCP_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTCP.Checked)
            {
                connectionType = typeConnection.TCP;
                ShowPanelType(panelTCP);
            }
        }

        private void ShowPanelType(Panel panel)
        {

            foreach (var item in panels)
            {
                if (item == panel)
                    item.Visible = true;
                else
                    item.Visible = false;
            }
        }
    }
}
