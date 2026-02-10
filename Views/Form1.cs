using Sunny.UI;
using System.Drawing;
using System.Windows.Forms;
using TestHardLibSad.Views;
using static Simpro.Sad;

namespace TestHardLibSad
{
    public partial class Form1 : UIForm
    {
        // =====================================================
        // DECLARACIÓN DE PIECES (ELECTRÓNICA)
        // =====================================================
        #region Pieces

        // Entradas digitales / analógicas
        private Piece p_power;
        private Piece p_rueda;
        private Piece p_gatillo;

        private Piece p_th_trim_pos;
        private Piece p_th_trim_neg;

        private Piece p_st_trim_pos;
        private Piece p_st_trim_neg;

        private Piece p_st_dr_pos;
        private Piece p_st_dr_neg;

        private Piece p_st_rev;
        private Piece p_th_rev;

        private Piece p_antena;

        // Salidas
        private Piece p_led_red;
        private Piece p_led_green;

        // Sistema
        private Piece p_heart;
        private Piece p_fuente;

        #endregion

        // =====================================================
        // CAMPOS DE ESTADO
        // =====================================================

        private bool connectSAD = false;

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public Form1()
        {
            InitializeComponent();
        }

        // =====================================================
        // CICLO DE VIDA DEL FORMULARIO
        // =====================================================

        private void Form1_Load(object sender, System.EventArgs e)
        {
            // Cargar configuración persistida
            Configuracion.Instance.CargarConfiguracion();

            // Inicializar sistema electrónico
            StartElectronic();
        }

        // =====================================================
        // INICIALIZACIÓN SAD
        // =====================================================

        /// <summary>
        /// Inicializa comunicación con SAD y activa timers
        /// </summary>
        private void StartElectronic()
        {
            // Configuración de conexión
            SAD.Instance.COM = Configuracion.Instance.COM;
            SAD.Instance.RATE = Configuracion.Instance.rate;
            SAD.Instance.db_GHT = Configuracion.Instance.rutaGHT;
            SAD.Instance.db_HRL = Configuracion.Instance.rutaHRL;

            // Conectar solo una vez
            if (!connectSAD)
                connectSAD = SAD.Instance.GetDB();

            if (connectSAD)
            {
                lblStatus.ForeColor = Color.Lime;

                // Obtener referencias a las piezas
                GetPieces();

                // Activar timers
                timerUpdate.Enabled = true;
                timerHeart.Enabled = true;
            }
            else
            {
                lblStatus.ForeColor = Color.Red;

                MessageBox.Show(
                    $"Error de comunicación con SAD {Configuracion.Instance.COM}:{Configuracion.Instance.rate}",
                    "Error SAD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                timerUpdate.Enabled = false;
                timerHeart.Enabled = false;
            }
        }

        // =====================================================
        // CARGA DE PIECES
        // =====================================================

        /// <summary>
        /// Obtiene referencias a todas las piezas desde la base SAD
        /// </summary>
        private void GetPieces()
        {
            try
            {
                var entradas = SAD.Instance.db.Blocks.Find(b => b.Name == "ENTRADAS")?.Pieces;
                var salidas = SAD.Instance.db.Blocks.Find(b => b.Name == "SALIDAS")?.Pieces;
                var sistema = SAD.Instance.db.Blocks.Find(b => b.Name == "SAD")?.Pieces;

                // Entradas
                p_power = entradas.Find(p => p.Name == "POWER");
                p_rueda = entradas.Find(p => p.Name == "RUEDA");
                p_gatillo = entradas.Find(p => p.Name == "GATILLO");

                p_th_trim_pos = entradas.Find(p => p.Name == "TH_TRIM_POS");
                p_th_trim_neg = entradas.Find(p => p.Name == "TH_TRIM_NEG");

                p_st_trim_pos = entradas.Find(p => p.Name == "ST_TRIM_POS");
                p_st_trim_neg = entradas.Find(p => p.Name == "ST_TRIM_NEG");

                p_st_dr_pos = entradas.Find(p => p.Name == "ST_DR_POS");
                p_st_dr_neg = entradas.Find(p => p.Name == "ST_DR_NEG");

                p_th_rev = entradas.Find(p => p.Name == "TH_REV");
                p_st_rev = entradas.Find(p => p.Name == "ST_REV");

                p_antena = entradas.Find(p => p.Name == "ANTENA");

                // Salidas
                p_led_red = salidas.Find(p => p.Name == "R_LED");
                p_led_green = salidas.Find(p => p.Name == "G_LED");

                // Sistema
                p_heart = sistema.Find(p => p.Name == "HEART_BEAT");
            }
            catch
            {
                MessageBox.Show("Error de lectura en SAD", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                timerUpdate.Enabled = false;
            }
        }

        // =====================================================
        // TIMER DE ACTUALIZACIÓN UI
        // =====================================================

        /// <summary>
        /// Actualiza controles visuales según el estado de las piezas
        /// </summary>
        private void timer1_Tick(object sender, System.EventArgs e)
        {
            if (p_power != null)
                sw_POWER.Active = p_power.Value != 0;

            if (p_th_rev != null)
                sw_TH_REV.Active = p_th_rev.Value != 0;

            if (p_st_rev != null)
                sw_ST_REV.Active = p_st_rev.Value != 0;

            if (p_rueda != null)
                txt_rueda.Text = p_rueda.Value.ToString();

            if (p_gatillo != null)
                txt_gatillo.Text = p_gatillo.Value.ToString();

            if (p_antena != null)
                signalAntena.Level = p_antena.Value == 1 ? 5 : 0;

            if (p_st_trim_pos != null)
                led_st_trim_pos.On = p_st_trim_pos.Value != 0;

            if (p_st_trim_neg != null)
                led_st_trim_neg.On = p_st_trim_neg.Value != 0;

            if (p_led_red != null)
                led_RED.On = p_led_red.Value != 0;

            if (p_led_green != null)
                led_GREEN.On = p_led_green.Value != 0;
        }

        // =====================================================
        // TIMER HEARTBEAT
        // =====================================================

        /// <summary>
        /// Envía pulso periódico al SAD (watchdog)
        /// </summary>
        private void timerHeart_Tick(object sender, System.EventArgs e)
        {
            try
            {
                if (p_heart != null)
                    p_heart.Value = p_heart.Value == 1 ? 0 : 1;
            }
            catch
            {
                MessageBox.Show("Error de escritura en SAD", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                timerHeart.Enabled = false;
            }
        }

        // =====================================================
        // BOTONES
        // =====================================================

        private void btnViewList_Click(object sender, System.EventArgs e)
        {
            new ViewList().Show();
        }

        private void btnConfig_Click(object sender, System.EventArgs e)
        {
            new ConfigViews().ShowDialog();
        }
    }
}
