using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static Simpro.Sad;

namespace TestHardLibSad.Views
{
    public partial class ViewList : UIForm
    {
        // =====================================================
        // CAMPOS
        // =====================================================

        // Lista original de piezas obtenida del SAD
        private List<Piece> dtPieces = new List<Piece>();

        List<Piece> piecesSalidas = new List<Piece>();

        // Lista enlazada al DataGridView (binding dinámico)
        private BindingList<Piece> piecesD = new BindingList<Piece>();

        // Bloque actualmente seleccionado en el ComboBox
        private string nameBlockSelect;

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public ViewList()
        {
            InitializeComponent();

            // Cargar configuración persistida
            Configuracion.Instance.CargarConfiguracion();
        }

        // =====================================================
        // INICIALIZACIÓN GENERAL
        // =====================================================

        private void ViewList_Load(object sender, EventArgs e)
        {
            InitElectronic();
        }

        /// <summary>
        /// Inicializa comunicación SAD, carga bloques
        /// y configura el DataGridView
        /// </summary>
        public void InitElectronic()
        {
            // Configuración de conexión SAD
            SAD.Instance.COM = Configuracion.Instance.COM;
            SAD.Instance.RATE = Configuracion.Instance.rate;
            SAD.Instance.db_GHT = Configuracion.Instance.rutaGHT;
            SAD.Instance.db_HRL = Configuracion.Instance.rutaHRL;

            // Cargar bases de datos
            SAD.Instance.GetDB();

            // ---------------------------------------------
            // Cargar bloques en ComboBox
            // ---------------------------------------------
            cmb_Blocks.Items.Clear();

            foreach (var block in SAD.Instance.db.Blocks)
            {
                if (!string.IsNullOrEmpty(block.Name))
                    cmb_Blocks.Items.Add(block.Name);

                dtPieces = block.Pieces;

                // Evitar pieza con mismo nombre del bloque
                var dtSalidas = dtPieces?.FindAll(p => p.Name != nameBlockSelect && p.Type == PieceType.Output);

                if (dtSalidas != null)
                    piecesSalidas.AddRange(dtSalidas);

            }
            cmb_Blocks.Items.Add("Entradas_SAD");

            if (cmb_Blocks.Items.Count > 0)
                cmb_Blocks.SelectedIndex = 0;

            // ---------------------------------------------
            // Configuración DataGridView
            // ---------------------------------------------
            pieceBindingSource.DataSource = piecesD;
            dtTablaPieces.DataSource = pieceBindingSource;

            dtTablaPieces.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Columna ComboBox para estados
            var colEstado = new DataGridViewComboBoxColumn
            {
                Name = "state",
                HeaderText = "State",
                Width = 100
            };

            dtTablaPieces.Columns.Add(colEstado);

            // Eventos necesarios para ComboBox
            dtTablaPieces.CurrentCellDirtyStateChanged += DataGrid_CurrentCellDirtyStateChanged;
            dtTablaPieces.CellValueChanged += DataGrid_CellValueChanged;
        }

        // =====================================================
        // EVENTOS DATAGRIDVIEW
        // =====================================================

        /// <summary>
        /// Fuerza commit inmediato cuando se cambia un ComboBox
        /// </summary>
        private void DataGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dtTablaPieces.IsCurrentCellDirty)
                dtTablaPieces.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        /// <summary>
        /// Detecta cambio de estado y lo asigna a la pieza
        /// </summary>
        private void DataGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dtTablaPieces.Columns[e.ColumnIndex].Name != "state")
                return;

            var row = dtTablaPieces.Rows[e.RowIndex];
            var piece = row.DataBoundItem as Piece;

            if (piece == null)
                return;

            string nuevoEstado = row.Cells["state"].Value?.ToString();

            try
            {
                if (int.TryParse(nuevoEstado, out int estado))
                {
                    piece.Value = estado;
                    Console.WriteLine($"Fila {e.RowIndex} → Nuevo estado: {estado}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo modifciar el valor de la piece " + ex.Message, "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        // =====================================================
        // TIMER DE ACTUALIZACIÓN
        // =====================================================

        private void timer_update_Tick(object sender, EventArgs e)
        {
            // Refrescar binding
            piecesD.Clear();
            if (dtPieces != null)
                foreach (var piece in dtPieces)
                    piecesD.Add(piece);

            // ---------------------------------------------
            // Bloque SALIDAS → usar ComboBox de estados
            // ---------------------------------------------
            if (nameBlockSelect == "Entradas_SAD")
            {
                ToggleColumns(showValue: false, showState: true);

                foreach (DataGridViewRow row in dtTablaPieces.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    if (row.DataBoundItem is Piece piece)
                    {
                        var comboCell = new DataGridViewComboBoxCell
                        {
                            DataSource = piece.States,
                            DisplayMember = "Name",
                            ValueMember = "Value"
                        };

                        // Asignar valor actual si es válido
                        if (piece.Value >= 0 && piece.Value < piece.States.Count)
                            comboCell.Value = piece.States[piece.Value].Value;

                        row.Cells["state"] = comboCell;
                    }
                }

                timer_update.Enabled = false;
                dtTablaPieces.Enabled = true;
            }
            else
            {
                // Otros bloques → mostrar Value normal
                ToggleColumns(showValue: true, showState: false);
            }
        }

        // =====================================================
        // COMBOBOX BLOQUES
        // =====================================================


        private void cmb_Blocks_SelectedIndexChanged(object sender, EventArgs e)
        {
            nameBlockSelect = cmb_Blocks.SelectedItem.ToString();

            // Obtener piezas del bloque seleccionado
            dtPieces = SAD.Instance.db.Blocks
                .Find(b => b.Name == nameBlockSelect)?
                .Pieces;

            var dtEntradas = dtPieces?.FindAll(p => p.Name != nameBlockSelect && p.Type == PieceType.Input);

            if (nameBlockSelect != "Entradas_SAD")
            {
                timer_update.Enabled = true;

                dtTablaPieces.ReadOnly = true;

                dtPieces = dtEntradas;
            }
            else
            {
                dtPieces = piecesSalidas;

                dtTablaPieces.ReadOnly = false;
            }

        }

        // =====================================================
        // BOTONES
        // =====================================================

        private void toolConfig_Click(object sender, EventArgs e)
        {
            new ConfigViews().ShowDialog();
        }

        private void sadStart_Click(object sender, EventArgs e)
        {
            bool connect = SAD.Instance.SadConnect();

            toollabel.Text = connect ? "Conectado" : "Desconetado";

            toollabel.ForeColor = connect ? Color.Green : Color.Red;

            cmb_Blocks.Enabled = connect;
        }

        // =====================================================
        // MÉTODOS AUXILIARES
        // =====================================================

        /// <summary>
        /// Controla visibilidad de columnas del DataGridView
        /// </summary>
        private void ToggleColumns(bool showValue, bool showState)
        {
            if (dtTablaPieces.Columns.Contains("value"))
                dtTablaPieces.Columns["value"].Visible = showValue;

            if (dtTablaPieces.Columns.Contains("state"))
                dtTablaPieces.Columns["state"].Visible = showState;
        }
    }
}
