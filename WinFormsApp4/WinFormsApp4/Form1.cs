namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        public int tiempoPartido;
        public int golesNosotros = 0;
        public int golesRival = 0;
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
        enum TipoEvento
        {
            Intrascendente,
            AtaquePropio,
            AtaqueRival,
            Participable,
            Ambiente
        }

        public EstadoBoton estadoActual = EstadoBoton.Esperando;
        public TipoJugada jugadaActual = TipoJugada.Intrascendente;

        public Form1()
        {
            InitializeComponent();
        }

        void lanzarEvento()
        {
            // ACÁ TENGO QUE SETEAR SÍ: 
            // EL EVENTO A SUCEDER ES:
            //UN INTRASCENDENTE (AMBIENTE O "FALSO ATAQUE" O RELLENOS {tocan por el medio})
            //O BIEN UNA TENTATIVA DE ATAQUE (SI ES DEL RIVAL, MOSTRAMOS LA PREVIA DEL ATAQUE... ESPERAMOS... Y RESOLVEMOS {GOL : NO GOL}
            //(SI ES DE NOSOTROS HAY DOS CAMINOS: HACEMOS LO MISMO O TOCA PARTICIPAR Y DEFINIR UNO CON LOS QTE EL RESULTADO)
            int roll = rnd.Next(100);

            if (roll >= 50)
            {
                jugadaActual = rnd.Next(2) == 0 ? TipoJugada.Regate : TipoJugada.Tiro;

                displayRelato(true, jugadaActual);

                timerEventos.Stop();
                timerPartido.Stop();

                actualizar_EstadoBoton("PARTICIPAR");
                return;
            }

            int subRoll = rnd.Next(100);

            if (subRoll < 40)
            {
                eventoIntrascendente();
            }
            else if (subRoll < 70)
            {
                ataquePropio();
            }
            else
            {
                ataqueRival();
            }
        }

        private void actualizarMarcador()
        {
            equipoLocal_resultado.Text = golesNosotros.ToString();
            equipoVisitante_resultado.Text = golesRival.ToString();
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

            //llamo a displayRelatos y le mando un parámetro para q sepa q recien empieza el partido
            //acá tendria que tener un delay o algo que me dé tiempo a leer la bienvenida
            //y luego seguimos el flujo (será el mismo timerEventos quien se encargue de reemplazar el
            //texto de bienvenida por el de la primer jugada en concreto (o eso creo)
            timerPartido.Start();
            timerEventos.Start();
        }

        public void displayRelato(bool participable, TipoJugada tipo, bool? resultado = null)
        {
            //  CADA LISTA SEGUN EL TIPO DE RELATO  //

            //relatos intrascendentes
            List<string> relatosIntrascendentes = new List<string>
            {
                "Partido planchado che...",
                "La gente alienta en la tribuna",
                "Mucho pase atrás... a ver si atacan",
                "Intentan por la banda..."
            };

            List<string> relatosPrevioRegate = new List<string>
            {
                "Se anima batalla...",
                "Batalla encara y...",
                "Batalla tira una gambeta",
                "Y si le sale? Batalla encara"
            };


            List<string> relatosPrevioTiro = new List<string>
            {
                "¡Atencion, Batalla!",
                "Batalla se perfila y...",
                "Batalla al arco y...",
                "Remate de batalla..."
            };


            List<string> relatosRegateExitoso = new List<string>
            {
                "¡PERO QUE DISTINGUIDO, NENE!",
                "Uy pero mira la que tiró Batalla",
                "Batalla pasa como un tren y arranca por la banda",
                "Excelsio regate de Batalla"
            };

            List<string> relatosRegateFallido = new List<string>
            {
                "... pero la pierde",
                "Falla el regate. Pelota en manos del rival",
                "... pero se cae solo",
                "¡Casi! Batalla se acomoda para recuperar"
            };


            List<string> relatosTiroExitoso = new List<string>
            {
                "¡GOOOOOOOOOOOOOOOOL!",
                "¡GOLAAAAZO NENEEEE!",
                "¡GAAAAAAAAAAAAAALLLL!",
                "¡CANTALO CANTALO CANTALO!"
            };

            List<string> relatosTiroFallido = new List<string>
            {
                "¡AFOEEEEEEEERA!",
                "Ancho y afuera, puede pasar.",
                "Cerquita, pero saque arco.",
                "La bola se va alta. Se reacomoda el equipo."
            };

            //////////////////////////////////////////

            tiempo_relatoPrincipal.Text = tiempo.Text;

            if (!participable)
            {
                label_relatoPrincipal.Text = Pick(relatosIntrascendentes);
                return;

            }

            // si no hay resultado todavía, muestra la previa
            if (resultado == null)
            {
                if (tipo == TipoJugada.Tiro) label_relatoPrincipal.Text = Pick(relatosPrevioTiro);
                else if (tipo == TipoJugada.Regate) label_relatoPrincipal.Text = Pick(relatosPrevioRegate); ;
            }
            // si ya hay resultado, muestra el desenlace
            else
            {
                if (tipo == TipoJugada.Regate)
                {
                    label_relatoPrincipal.Text = (bool)resultado ? Pick(relatosRegateExitoso) : Pick(relatosRegateFallido);
                }
                else if (tipo == TipoJugada.Tiro)
                {
                    label_relatoPrincipal.Text = (bool)resultado ? Pick(relatosTiroExitoso) : Pick(relatosTiroFallido);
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

        string Pick(List<string> lista)
        {
            return lista[rnd.Next(lista.Count)];
        }

        void eventoIntrascendente()
        {
            displayRelato(false, TipoJugada.Intrascendente);
            actualizar_EstadoBoton("ESPERANDO");
        }

        void ataquePropio()
        {
            // previa
            label_relatoPrincipal.Text = "¡Se viene el equipo!";
            tiempo_relatoPrincipal.Text = tiempo.Text;

            // resolver después de un pequeño delay (opcional más adelante)
            bool gol = rnd.Next(100) < 30; // 30% gol

            if (gol)
            {
                golesNosotros++;
                actualizarMarcador();
                label_relatoPrincipal.Text = "¡GOOOOL DEL EQUIPO!";
            }
            else
            {
                label_relatoPrincipal.Text = "La jugada no prospera.";
            }

            actualizar_EstadoBoton("ESPERANDO");
        }

        void ataqueRival()
        {
            label_relatoPrincipal.Text = "¡Ataca el rival!";
            tiempo_relatoPrincipal.Text = tiempo.Text;

            bool gol = rnd.Next(100) < 25; // podés balancear

            if (gol)
            {
                golesRival++;
                actualizarMarcador();
                label_relatoPrincipal.Text = "Gol del rival...";
            }
            else
            {
                label_relatoPrincipal.Text = "Se salva el equipo.";
            }

            actualizar_EstadoBoton("ESPERANDO");
        }



        private void btn_jugarPartido_Click(object sender, EventArgs e)
        {
            pantallaPrincipal.Visible = true; //quita pantalla pre-match 
            panel1.Visible = false; //muestra la sección de relatos
            comenzarPartido();
        }

        private void timerPartido_Tick(object sender, EventArgs e)
        {
            // label1.Text = jugadaActual.ToString();
            tiempoPartido++;
            tiempo.Text = tiempoPartido.ToString() + "'";

            if (tiempoPartido == 45)
            {
                //acá un texto de FINAL DEL PRIMER TIEMPO + alguna info (opcional)
                timerPartido.Stop();
                timerEventos.Stop();
                actualizar_EstadoBoton("SEGUNDO_TIEMPO");
                btn_Participar.Enabled = true;
            }
            if (tiempoPartido == 90)
            {
                //y acá un texto de FINAL DEL PARTIDO + alguna info (opcional)
                timerPartido.Stop();
                timerEventos.Stop();
                actualizar_EstadoBoton("FINAL");
                btn_Participar.Enabled = true;
            }
        }

        private void timerEventos_Tick(object sender, EventArgs e)
        {
            //estas dos lineas hacen el corrimiento de relatos
            label_relatoSecundario.Text = label_relatoPrincipal.Text;
            tiempo_relatoSecundario.Text = tiempo_relatoPrincipal.Text;

            //lanzo un evento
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
                jugar_again.Enabled = true;
            }
        }

        private void btn_Marcar_Click(object sender, EventArgs e)
        {
            QTE_TIRO.Visible = false;
            golesNosotros++;
            actualizarMarcador();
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void jugar_again_Click(object sender, EventArgs e)
        {
            panel1.Visible=true;
            //resetearPartido();
        }
    }
}
