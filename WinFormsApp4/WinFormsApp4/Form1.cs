namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        public int tiempoPartido;
        public enum TipoJugada
        {
            Regate,
            Tiro,
            Intrascendente
        }
        public enum EstadoBoton
        {
            Esperando,
            Participar,
            SegundoTiempo,
            Final
        }

        public EstadoBoton estadoActual = EstadoBoton.Esperando;
        public TipoJugada jugadaActual = TipoJugada.Intrascendente;
        public Form1()
        {
            InitializeComponent();
        }

        private void actualizar_EstadoBoton(string estado)
        {
            switch (estado)
            {
                case "ESPERANDO":
                    estadoActual = EstadoBoton.Esperando;
                    btn_Participar.Text = "Esperando jugada...";
                    btn_Participar.Enabled = false;
                    btn_Participar.BackColor = Color.Gray;
                    break;
                case "PARTICIPAR":
                    estadoActual = EstadoBoton.Participar;
                    btn_Participar.Text = "¡PARTICIPAR!";
                    btn_Participar.Enabled = true;
                    btn_Participar.BackColor = Color.MediumSeaGreen;
                    break;
                case "SEGUNDO_TIEMPO":
                    estadoActual = EstadoBoton.SegundoTiempo;
                    btn_Participar.Text = "Comenzar Segundo Tiempo";
                    btn_Participar.Enabled = true;
                    btn_Participar.BackColor = Color.LightBlue;
                    break;
                case "FINAL":
                    estadoActual = EstadoBoton.Final;
                    btn_Participar.Text = "Finalizar Partido";
                    btn_Participar.Enabled = true;
                    btn_Participar.BackColor = Color.LightBlue;
                    break;
            }
        }
        void comenzarPartido()
        {
            tiempoPartido = 0;

            timerPartido.Start();
            timerEventos.Start();

        }
        void lanzarEvento()
        {
            int evento = rnd.Next(100);

            if (evento < 69)
            {
                displayRelato(false, TipoJugada.Intrascendente); //jugada no participable
                actualizar_EstadoBoton("ESPERANDO");
            }
            else
            {
                jugadaActual = (TipoJugada)rnd.Next(0, 2);
                displayRelato(true, jugadaActual);
                timerEventos.Stop();
                timerPartido.Stop();

                //activa el boton
                actualizar_EstadoBoton("PARTICIPAR");
                btn_Participar.Enabled = true;
            }
        }

        public void displayRelato(bool participable, TipoJugada tipo, bool? resultado = null)
        {
            tiempo_relatoPrincipal.Text = tiempo.Text;

            if (!participable)
            {
                label_relatoPrincipal.Text = "Jugada Intrascendente";
                return;

            }

            // si no hay resultado todavía, muestra la previa
            if (resultado == null)
            {
                if (tipo == TipoJugada.Tiro) label_relatoPrincipal.Text = "Batalla dispara y...";
                else if (tipo == TipoJugada.Regate) label_relatoPrincipal.Text = "Batalla encara y...";
            }
            // si ya hay resultado, muestra el desenlace
            else
            {
                if (tipo == TipoJugada.Regate)
                {
                    label_relatoPrincipal.Text = (bool)resultado ? "¡PERO QUE DISTINGUIDO BATALLA!" : "Batalla pierde la pelota";
                }
                else if (tipo == TipoJugada.Tiro)
                {
                    label_relatoPrincipal.Text = (bool)resultado ? "¡GAAAAAAAAAAAALL!" : "Ancho y afuera. ";
                }
            }
        }

        public void resolverJugada(TipoJugada x)
        {
            if (x == TipoJugada.Regate)
            {
                QTE_REGATE.Visible = true;
            }
            else if (x == TipoJugada.Tiro)
            {
                QTE_TIRO.Visible = true;
            }
        }

        private void btn_jugarPartido_Click(object sender, EventArgs e)
        {
            pantallaPrincipal.Visible = true;
            panel1.Visible = false;
            comenzarPartido();
        }

        private void timerPartido_Tick(object sender, EventArgs e)
        {
            label1.Text = jugadaActual.ToString();
            tiempoPartido++;
            tiempo.Text = tiempoPartido.ToString() + "'";

            if (tiempoPartido == 45)
            {
                timerPartido.Stop();
                timerEventos.Stop();
                actualizar_EstadoBoton("SEGUNDO_TIEMPO");
                btn_Participar.Enabled = true;
            }
            if (tiempoPartido == 90)
            {
                timerPartido.Stop();
                timerEventos.Stop();
                actualizar_EstadoBoton("FINAL");
                btn_Participar.Enabled = true;
            }
        }

        private void timerEventos_Tick(object sender, EventArgs e)
        {
            label_relatoSecundario.Text = label_relatoPrincipal.Text;
            tiempo_relatoSecundario.Text = tiempo_relatoPrincipal.Text;
            lanzarEvento();
        }

        private void btn_Participar_Click(object sender, EventArgs e)
        {
            btn_Participar.Enabled = false;
            if (estadoActual == EstadoBoton.Participar)
            {
                resolverJugada(jugadaActual);
            }
            if (estadoActual == EstadoBoton.SegundoTiempo)
            {
                btn_Participar.Enabled = false;
                actualizar_EstadoBoton("ESPERANDO");

                timerPartido.Start();
                timerEventos.Start();
            }
            if (estadoActual == EstadoBoton.Final)
            {
                //aun no sabemos
            }
        }

        private void btn_Marcar_Click(object sender, EventArgs e)
        {
            QTE_TIRO.Visible = false;
            displayRelato(true, TipoJugada.Tiro, true);

            // volver al estado de espera y seguir el partido
            actualizar_EstadoBoton("ESPERANDO");
            timerPartido.Start();
            timerEventos.Start();
        }

        private void btn_fallarMarcar_Click(object sender, EventArgs e)
        {
            QTE_TIRO.Visible = false;
            displayRelato(true, TipoJugada.Tiro, false);

            // volver al estado de espera y seguir el partido
            actualizar_EstadoBoton("ESPERANDO");
            timerPartido.Start();
            timerEventos.Start();
        }

        private void btn_Regatear_Click(object sender, EventArgs e)
        {
            QTE_REGATE.Visible = false;
            displayRelato(true, TipoJugada.Regate, true);

            // Volver al estado de espera y seguir el partido
            actualizar_EstadoBoton("ESPERANDO");
            timerPartido.Start();
            timerEventos.Start();
        }

        private void btn_fallarRegate_Click(object sender, EventArgs e)
        {
            QTE_REGATE.Visible = false;
            displayRelato(true, TipoJugada.Regate, false);

            // Volver al estado de espera y seguir el partido
            actualizar_EstadoBoton("ESPERANDO");
            timerPartido.Start();
            timerEventos.Start();
        }
    }
}
