using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.PropertyGridInternal;

namespace Carga_OnBase.View
{
    public partial class MainCargaOnBase : Form
    {
        private Button btnSeleccionarArchivo;
        private Button btnIniciarProceso;
        private Button btnInitProcess;
        private ProgressBar progressBar;
        private TextBox txtLog;
        private Label lblRutaArchivo;
        private Label lblProgreso;

        public string RutaArchivoSeleccionado { get; private set; }

        // Eventos
        public event EventHandler InitProcessEvent;
        public event EventHandler SeleccionarArchivoEvent;
        public event EventHandler IniciarProcesoEvent;

        public MainCargaOnBase()
        {
            InitializeComponent_1();
            ConfigurarVentana();
        }

        private void ConfigurarVentana()
        {
            this.Text = "Carga de tipos documentales OnBase";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(700, 500);
            this.Icon = CargaOnBase.Properties.Resources.iCargaOnBase_ico;
        }

        private void InitializeComponent_1()
        {
            this.SuspendLayout();

            // Panel superior para controles
            var panelSuperior = new Panel
            {
                Height = 120,
                Dock = DockStyle.Top,
                Padding = new Padding(10),
                BackColor = SystemColors.Control
            };

            // Botón Seleccionar Archivo
            btnSeleccionarArchivo = new Button
            {
                Text = "Seleccionar Archivo",
                Size = new Size(150, 35),
                Location = new Point(10, 15),
                UseVisualStyleBackColor = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            btnSeleccionarArchivo.Click += BtnSeleccionarArchivo_Click;

            // Botón Iniciar Proceso
            btnIniciarProceso = new Button
            {
                Text = "Iniciar Proceso",
                Size = new Size(120, 35),
                Location = new Point(170, 15),
                UseVisualStyleBackColor = true,
                Enabled = false,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            btnIniciarProceso.Click += BtnIniciarProceso_Click;

            btnInitProcess = new Button
            {
                Text = "Inicio",
                Size = new Size(90, 35),
                Location = new Point(330, 15),
                BackColor = Color.Yellow,
                UseVisualStyleBackColor = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            btnInitProcess.Click += BtnInitProcess_Click;
            // Label para mostrar ruta del archivo
            lblRutaArchivo = new Label
            {
                Text = "Ningún archivo seleccionado",
                Location = new Point(10, 55),
                Size = new Size(750, 20),
                ForeColor = SystemColors.GrayText,
                Font = new Font("Segoe UI", 8F, FontStyle.Italic)
            };

            // Label para progreso
            lblProgreso = new Label
            {
                Text = "Listo para iniciar",
                Location = new Point(10, 80),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 8F, FontStyle.Regular)
            };

            // ProgressBar
            progressBar = new ProgressBar
            {
                Location = new Point(220, 80),
                Size = new Size(350, 20),
                Style = ProgressBarStyle.Continuous,
                Minimum = 0,
                Maximum = 100,
                Value = 0
            };

            // Agregar controles al panel superior
            panelSuperior.Controls.AddRange(new Control[]
            {
                //btnSeleccionarArchivo,
                //btnIniciarProceso,
                btnInitProcess,
                lblProgreso,
                progressBar
            });

            // Panel para el log
            var panelLog = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            // Label para el log
            var lblLog = new Label
            {
                Text = "Log de proceso:",
                Location = new Point(0, 0),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            // TextBox para log
            txtLog = new TextBox
            {
                Location = new Point(0, 25),
                Size = new Size(750, 400),
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                ReadOnly = true,
                Font = new Font("Consolas", 8F, FontStyle.Regular),
                BackColor = Color.Black,
                ForeColor = Color.LimeGreen,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            panelLog.Controls.AddRange(new Control[] { lblLog, txtLog });

            // Agregar paneles al formulario
            this.Controls.AddRange(new Control[] { panelSuperior, panelLog });

            this.ResumeLayout(false);
        }

        private void BtnSeleccionarArchivo_Click(object sender, EventArgs e)
        {
            SeleccionarArchivoEvent?.Invoke(this, EventArgs.Empty);
        }

        private void BtnIniciarProceso_Click(object sender, EventArgs e)
        {
            IniciarProcesoEvent?.Invoke(this, EventArgs.Empty);
        }

        private void BtnInitProcess_Click(object sender, EventArgs e)
        {
            InitProcessEvent?.Invoke(this, EventArgs.Empty);
        }

        // Métodos públicos para el controlador
        public void EstablecerRutaArchivo(string ruta)
        {
            RutaArchivoSeleccionado = ruta;
            lblRutaArchivo.Text = $"Archivo: {System.IO.Path.GetFileName(ruta)}";
            lblRutaArchivo.ForeColor = SystemColors.ControlText;

            // Tooltip con la ruta completa
            var tooltip = new ToolTip();
            tooltip.SetToolTip(lblRutaArchivo, ruta);
        }

        public void HabilitarBotonIniciar(bool habilitado)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<bool>(HabilitarBotonIniciar), habilitado);
                return;
            }

            btnIniciarProceso.Enabled = habilitado;
        }

        public void HabilitarControles(bool habilitado)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<bool>(HabilitarControles), habilitado);
                return;
            }

            btnSeleccionarArchivo.Enabled = habilitado;
            btnIniciarProceso.Enabled = habilitado;
            btnInitProcess.Enabled = habilitado;
        }

        public void AgregarLog(string mensaje)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(AgregarLog), mensaje);
                return;
            }

            txtLog.AppendText($"{mensaje}{Environment.NewLine}");
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }

        public void LimpiarLog()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(LimpiarLog));
                return;
            }

            txtLog.Clear();
        }

        public void ActualizarProgreso(int porcentaje)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<int>(ActualizarProgreso), porcentaje);
                return;
            }

            progressBar.Value = Math.Min(100, Math.Max(0, porcentaje));
            lblProgreso.Text = $"Progreso: {porcentaje}%";
        }

        public void ReiniciarProgreso()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(ReiniciarProgreso));
                return;
            }

            progressBar.Value = 0;
            lblProgreso.Text = "Iniciando proceso...";
        }

        public void CompletarProgreso()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(CompletarProgreso));
                return;
            }

            progressBar.Value = 100;
            lblProgreso.Text = "Proceso completado";
        }

        public void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void MostrarInformacion(string mensaje)
        {
            MessageBox.Show(mensaje, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void MostrarAdvertencia(string mensaje)
        {
            MessageBox.Show(mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!btnSeleccionarArchivo.Enabled) // Si hay un proceso en curso
            {
                var result = MessageBox.Show(
                    "Hay un proceso en curso. ¿Está seguro de que desea cerrar la aplicación?",
                    "Confirmar cierre",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnFormClosing(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Ajustar el tamaño del TextBox cuando se redimensiona la ventana
            if (txtLog != null)
            {
                txtLog.Size = new Size(
                    this.ClientSize.Width - 40,
                    this.ClientSize.Height - 170
                );
            }
        }
    }
}
