using IniParser;
using IniParser.Model;
using System;
using System.Windows.Forms;

namespace TestHardLibSad
{
    public class Configuracion
    {
        private static Configuracion inst = null;

        public static Configuracion Instance
        {
            get
            {
                if (inst == null)
                    inst = new Configuracion();

                return inst;
            }
        }

        public string rutaHRL;
        public string rutaGHT;
        public string COM;
        public int rate;
        public string connectionType;
        public string ipSad;
        public string portSad;

        public string ip_message;
        public int port_message;


        private string configFilePath = "config.ini";
        private FileIniDataParser parser = new FileIniDataParser();
        private IniData configData;

        public void CargarConfiguracion()
        {
            try
            {
                configData = parser.ReadFile(configFilePath);
                connectionType = configData["Eletronic"]["typeConnection"];
                COM = configData["Electronic"]["portCOM"];
                rate = Int32.Parse(configData["Electronic"]["rate"]);
                rutaHRL = configData["Electronic"]["rutaHRL"];
                rutaGHT = configData["Electronic"]["rutaGHT"];
                ipSad = configData["Electronic"]["ipSad"];
                portSad = configData["Electronic"]["portSad"];

                ip_message = configData["Servidor"]["ipConfig"];
            }
            catch
            {
                Guardar();
            }

        }

        public void Guardar()
        {
            configData = parser.ReadFile(configFilePath);
            configData["Eletronic"]["typeConnection"] = connectionType;
            configData["Electronic"]["portCOM"] = COM;
            configData["Electronic"]["rate"] = rate.ToString();
            configData["Electronic"]["rutaHRL"] = rutaHRL;
            configData["Electronic"]["rutaGHT"] = rutaGHT;
            configData["Electronic"]["ipSad"] = ipSad;
            configData["Electronic"]["portSad"] = portSad;

            configData["ElectronicTCP"]["ipConfig"] = ip_message;

            parser.WriteFile(configFilePath, configData);
            MessageBox.Show("Configuración guardada correctamente.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


    }
}
