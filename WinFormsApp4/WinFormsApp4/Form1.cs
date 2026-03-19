using System.Text;

namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();

        public int tiempoPartido;
        public int golesNosotros = 0;
        public int golesRival = 0;

        public enum TipoJugada { Regate, Tiro }
        public enum EstadoBoton { Esperando, Participar, SegundoTiempo, Final }

        enum MatchFlowState
        {
            Intro,
            JugandoPT,
            Entretiempo,
            IntroST,
            JugandoST,
            Final
        }

        MatchFlowState estadoPartido;
        public EstadoBoton estadoActual;
        public TipoJugada jugadaActual;

        int introStep = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // ---------------- HELPERS ----------------

        void iniciarTiempo()
        {
            timerPartido.Start();
            timerEventos.Start();
        }

        void pararTiempo()
        {
            timerPartido.Stop();
            timerEventos.Stop();
        }

        void MoverRelatos()
        {
            label_relatoSecundario.Text = label_relatoPrincipal.Text;
            tiempo_relatoSecundario.Text = tiempo_relatoPrincipal.Text;
        }

        void MostrarTexto(string texto)
        {
            MoverRelatos();
            label_relatoPrincipal.Text = texto;
            tiempo_relatoPrincipal.Text = tiempo.Text;
        }

        void actualizarMarcador()
        {
            equipoLocal_resultado.Text = golesNosotros.ToString();
            equipoVisitante_resultado.Text = golesRival.ToString();
        }

        void actualizarEstadoBoton(EstadoBoton estado)
        {
            estadoActual = estado;

            switch (estado)
            {
                case EstadoBoton.Esperando:
                    btn_Participar.Text = "Esperando jugada...";
                    btn_Participar.Enabled = false;
                    btn_Participar.BackColor = Color.Gray;
                    break;

                case EstadoBoton.Participar:
                    btn_Participar.Text = "¡PARTICIPAR!";
                    btn_Participar.Enabled = true;
                    btn_Participar.BackColor = Color.MediumSeaGreen;
                    break;

                case EstadoBoton.SegundoTiempo:
                    btn_Participar.Text = "Comenzar Segundo Tiempo";
                    btn_Participar.Enabled = true;
                    btn_Participar.BackColor = Color.LightSkyBlue;
                    break;

                case EstadoBoton.Final:
                    btn_Participar.Text = "Finalizar Partido";
                    btn_Participar.Enabled = true;
                    btn_Participar.BackColor = Color.LightSkyBlue;
                    break;
            }
        }

        // ---------------- INICIO ----------------

        void comenzarPartido()
        {
            tiempoPartido = 0;
            golesNosotros = 0;
            golesRival = 0;

            tiempo.Text = "00'";
            actualizarMarcador();

            estadoPartido = MatchFlowState.Intro;
            introStep = 0;

            timerEventos.Interval = 1500;
            timerEventos.Start();

            IntroPartido(); // 🔥 inmediato
        }

        // ---------------- FLOW ----------------

        private void timerEventos_Tick(object sender, EventArgs e)
        {
            switch (estadoPartido)
            {
                case MatchFlowState.Intro:
                    IntroPartido();
                    break;

                case MatchFlowState.JugandoPT:
                case MatchFlowState.JugandoST:
                    EjecutarEvento();
                    break;

                case MatchFlowState.Entretiempo:
                    MostrarEntretiempo();
                    break;

                case MatchFlowState.IntroST:
                    IntroSegundoTiempo();
                    break;

                case MatchFlowState.Final:
                    MostrarFinal();
                    break;
            }
        }

        private void timerPartido_Tick(object sender, EventArgs e)
        {
            tiempoPartido++;
            tiempo.Text = tiempoPartido + "'";

            if (tiempoPartido == 45)
            {
                pararTiempo();

                estadoPartido = MatchFlowState.Entretiempo;
                introStep = 0;

                timerEventos.Interval = 1500;
                timerEventos.Start();

                MostrarEntretiempo(); // 🔥 instantáneo
            }

            if (tiempoPartido == 90)
            {
                pararTiempo();

                estadoPartido = MatchFlowState.Final;
                introStep = 0;

                timerEventos.Interval = 1500;
                timerEventos.Start();

                MostrarFinal(); // 🔥 instantáneo
            }
        }

        // ---------------- ESTADOS ----------------

        void IntroPartido()
        {
            if (introStep == 0)
            {
                MostrarTexto("¡Comienza el partido!");
                timerEventos.Interval = 2000;
            }
            else if (introStep == 1)
            {
                MostrarTexto("Buen clima en el estadio...");
                timerEventos.Interval = 2000;
            }
            else
            {
                estadoPartido = MatchFlowState.JugandoPT;

                timerPartido.Start();
                timerEventos.Interval = rnd.Next(1500, 4000);
            }

            introStep++;
        }

        void MostrarEntretiempo()
        {
            if (introStep == 0)
            {
                MostrarTexto("45' Final del primer tiempo.");
                timerEventos.Interval = 2000;
            }
            else
            {
                actualizarEstadoBoton(EstadoBoton.SegundoTiempo);
                timerEventos.Stop();
            }

            introStep++;
        }

        void IntroSegundoTiempo()
        {
            if (introStep == 0)
            {
                MostrarTexto("¡Comienza el segundo tiempo!");
                timerEventos.Interval = 2000;
            }
            else if (introStep == 1)
            {
                MostrarTexto("Se reanuda el partido...");
                timerEventos.Interval = 2000;
            }
            else
            {
                estadoPartido = MatchFlowState.JugandoST;

                timerPartido.Start();
                timerEventos.Interval = rnd.Next(1500, 4000);
            }

            introStep++;
        }

        void MostrarFinal()
        {
            if (introStep == 0)
            {
                MostrarTexto("90' Final del partido.");
                timerEventos.Interval = 2000;
            }
            else
            {
                actualizarEstadoBoton(EstadoBoton.Final);
                timerEventos.Stop();
            }

            introStep++;
        }

        // ---------------- EVENTOS ----------------

        void EjecutarEvento()
        {
            MoverRelatos();

            int roll = rnd.Next(100);

            if (roll >= 50)
            {
                jugadaActual = rnd.Next(2) == 0 ? TipoJugada.Regate : TipoJugada.Tiro;

                MostrarTexto("¡Te llega la pelota!");

                pararTiempo();
                actualizarEstadoBoton(EstadoBoton.Participar);
                return;
            }

            int subRoll = rnd.Next(100);

            if (subRoll < 40)
                MostrarTexto("El partido está trabado...");
            else if (subRoll < 70)
                ataquePropio();
            else
                ataqueRival();

            timerEventos.Interval = rnd.Next(1500, 4000);
        }

        void ataquePropio()
        {
            bool gol = rnd.Next(100) < 30;

            if (gol)
            {
                golesNosotros++;
                actualizarMarcador();
                MostrarTexto("¡GOOOL!");
            }
            else
            {
                MostrarTexto("No prospera el ataque.");
            }

            actualizarEstadoBoton(EstadoBoton.Esperando);
        }

        void ataqueRival()
        {
            bool gol = rnd.Next(100) < 25;

            if (gol)
            {
                golesRival++;
                actualizarMarcador();
                MostrarTexto("Gol del rival...");
            }
            else
            {
                MostrarTexto("Se salva el equipo.");
            }

            actualizarEstadoBoton(EstadoBoton.Esperando);
        }

        // ---------------- UI ----------------

        private void btn_jugarPartido_Click(object sender, EventArgs e)
        {
            jugar_again.Enabled = false;

            pantallaPrincipal.Visible = true;
            panel1.Visible = false;

            actualizarEstadoBoton(EstadoBoton.Esperando);
            comenzarPartido();
        }

        private void btn_Participar_Click(object sender, EventArgs e)
        {
            if (estadoActual == EstadoBoton.Participar)
                resolverJugada(jugadaActual);

            else if (estadoActual == EstadoBoton.SegundoTiempo)
            {
                btn_Participar.Enabled = false;
                estadoPartido = MatchFlowState.IntroST;
                introStep = 0;

                timerEventos.Interval = 1500;
                timerEventos.Start();

                IntroSegundoTiempo(); // 🔥 inmediato
            }
            else if (estadoActual == EstadoBoton.Final)
            {
                btn_Participar.Enabled = false;
                jugar_again.Enabled = true;
            }
        }

        void resolverJugada(TipoJugada tipo)
        {
            if (tipo == TipoJugada.Regate)
                QTE_REGATE.Visible = true;
            else
                QTE_TIRO.Visible = true;
        }

        void ResolverQTE(bool exito, TipoJugada tipo)
        {
            if (tipo == TipoJugada.Tiro)
            {
                QTE_TIRO.Visible = false;

                if (exito)
                {
                    golesNosotros++;
                    actualizarMarcador();
                    MostrarTexto("¡GOOOL!");
                }
                else MostrarTexto("¡AFUERA!");
            }
            else
            {
                QTE_REGATE.Visible = false;

                if (exito) MostrarTexto("Gran regate!");
                else MostrarTexto("Pierde la pelota...");
            }

            actualizarEstadoBoton(EstadoBoton.Esperando);
            iniciarTiempo();
        }

        private void btn_Marcar_Click(object sender, EventArgs e)
            => ResolverQTE(true, TipoJugada.Tiro);

        private void btn_fallarMarcar_Click(object sender, EventArgs e)
            => ResolverQTE(false, TipoJugada.Tiro);

        private void btn_Regatear_Click(object sender, EventArgs e)
            => ResolverQTE(true, TipoJugada.Regate);

        private void btn_fallarRegate_Click(object sender, EventArgs e)
            => ResolverQTE(false, TipoJugada.Regate);

        private void jugar_again_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
        }
    }
}
