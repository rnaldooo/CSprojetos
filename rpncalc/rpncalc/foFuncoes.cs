#region Espaços
using System;
using System.Data; // datatable datarow datarow state
using System.Drawing; // point para criação do formulário proximo do formulário1
using System.Windows.Forms; //eventos e formulário
using System.Runtime.InteropServices;//for DLL's
#endregion
namespace MINIrpncalc
{
    public partial class foFuncoes : Form
    {
        #region variáveis e constantes

        
        /// <summary>
        /// Cria vinculo para passagem de valor para foMINIrpncalc
        /// </summary>
        public string stPass2
        {
            get { return this.la0.Text; }
            set { this.la0.Text = value; }
        }
        /// <summary>
        /// Cria foMINIrpncalc para pegar localização
        /// </summary>
        public foMINIrpncalc foMINI1;
        /// <summary>
        /// para vincular form1
        /// </summary>
        public foMINIrpncalc Form1
        {
            get
            {
                return foMINI1;
            }
            set
            {
                foMINI1 = value;
            }
        }
        /// <summary>
        /// Cria data table
        /// </summary>
        public DataTable dt2;

        #endregion
        #region Inicializa o formulário
        /// <summary>
        /// construtor do form recebendo valores do foMINIrpncalc
        /// </summary>
        /// <param name="frm1"> formulário 1</param>
        public foFuncoes(foMINIrpncalc frm1)
        {
            InitializeComponent();
            foMINI1 = frm1;
            this.Location = new Point(frm1.Location.X + 100, frm1.Location.Y + 30);
        }
        #endregion
        
        #region Eventos
        /// <summary>
        /// botão
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btSair_MouseMove(object sender, MouseEventArgs e)
        {
            this.Hide();
        }

        #endregion
        /// <summary>
        /// Funções
        /// </summary>
        #region funções
        // RPN: x = último número da pilha (topo), y = penúltimo.
        // Funções de um número usam o número digitado ou, se não houver, o topo da pilha.

        private bool emGraus = true; // ângulos em graus (DEG) ou radianos (RAD)

        private double ParaRadianos(double a) { return emGraus ? a * Math.PI / 180.0 : a; }
        private double DeRadianos(double a) { return emGraus ? a * 180.0 / Math.PI : a; }
        private static double Limpa(double v) { return Math.Abs(v) < 1e-15 ? 0.0 : v; } // sen(180°) dá 0, não 1,2E-16

        // trigonométricas
        private void btSen_Click(object sender, EventArgs e) { foMINI1.Unaria(x => Limpa(Math.Sin(ParaRadianos(x)))); }
        private void btCos_Click(object sender, EventArgs e) { foMINI1.Unaria(x => Limpa(Math.Cos(ParaRadianos(x)))); }
        private void btTan_Click(object sender, EventArgs e) { foMINI1.Unaria(x => Limpa(Math.Tan(ParaRadianos(x)))); }
        private void btAsen_Click(object sender, EventArgs e) { foMINI1.Unaria(x => DeRadianos(Math.Asin(x))); }
        private void btAcos_Click(object sender, EventArgs e) { foMINI1.Unaria(x => DeRadianos(Math.Acos(x))); }
        private void btAtan_Click(object sender, EventArgs e) { foMINI1.Unaria(x => DeRadianos(Math.Atan(x))); }
        private void btGrausRad_Click(object sender, EventArgs e)
        {
            emGraus = !emGraus;
            ((Button)sender).Text = emGraus ? "DEG" : "RAD";
        }

        // básicas
        private void btTrocaSinal_Click(object sender, EventArgs e) { foMINI1.TrocaSinal(); }
        private void btSoma_Click(object sender, EventArgs e) { foMINI1.Binaria((y, x) => y + x); }
        private void btSubtrai_Click(object sender, EventArgs e) { foMINI1.Binaria((y, x) => y - x); }
        private void btMultiplica_Click(object sender, EventArgs e) { foMINI1.Binaria((y, x) => y * x); }
        private void btDivide_Click(object sender, EventArgs e) { foMINI1.Binaria((y, x) => y / x); }
        private void btInverso_Click(object sender, EventArgs e) { foMINI1.Unaria(x => 1.0 / x); }

        // potências e raiz
        private void btQuadrado_Click(object sender, EventArgs e) { foMINI1.Unaria(x => x * x); }
        private void btPotencia_Click(object sender, EventArgs e) { foMINI1.Binaria((y, x) => Math.Pow(y, x)); }
        private void btRaiz_Click(object sender, EventArgs e) { foMINI1.Unaria(x => Math.Sqrt(x)); }
        private void btExp_Click(object sender, EventArgs e) { foMINI1.Unaria(x => Math.Exp(x)); }
        private void bt10x_Click(object sender, EventArgs e) { foMINI1.Unaria(x => Math.Pow(10.0, x)); }

        // logaritmos
        private void btLn_Click(object sender, EventArgs e) { foMINI1.Unaria(x => Math.Log(x)); }
        private void btLog_Click(object sender, EventArgs e) { foMINI1.Unaria(x => Math.Log10(x)); }
        // log na base y de x:  y Enter x Log_y(x)   ex.: 2 Enter 8 -> 3
        private void btLogY_Click(object sender, EventArgs e) { foMINI1.Binaria((y, x) => Math.Log(x) / Math.Log(y)); }

        // constantes
        private void btPi_Click(object sender, EventArgs e) { foMINI1.Constante(Math.PI); }
        private void btE_Click(object sender, EventArgs e) { foMINI1.Constante(Math.E); }

        #endregion
        #region Move Formulário
        /// <summary>
        /// constante para mover form
        /// </summary>
        public const int WM_NCLBUTTONDOWN = 0xA1;
        /// <summary>
        /// constante para mover form
        /// </summary>
        public const int HT_CAPTION = 0x2;
        /// <summary>
        /// dll do sistema para mover form
        /// </summary>
        /// <param name="hWnd"><c>IntPtr</c> precisa do <c>using System;</c></param>
        /// <param name="Msg"></param>
        /// <param name="wParam"></param>
        /// <param name="lParam"></param>
        /// <returns></returns>
        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        /// <summary>
        /// dll do sistema para mover form
        /// </summary>
        /// <returns></returns>
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();
        private void foFuncoes_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
        #endregion

    }
}


// Define the list items
//lvi.SubItems.Add(drow["Valor"].ToString());
//lvi.SubItems.Add(drow["pubdate"].ToString());
// Add the list items to the ListView


//Form1 formPrincipal = (Form1)Application.OpenForms["Form1"];
 //private void Form2_MouseMove(object sender, MouseEventArgs e)
 //       {
            // this.Show();
            // timer1.Interval = 5000;
            // timer1.Enabled = true;
            // timer1.Start();
            // timer1.Tick += new EventHandler(timer1_Tick);
            // label1.Text = timer1.Interval.ToString();
            //Form1.Enable = true;
 //       }
//        private void timer1_Tick(object sender, EventArgs e)
//{
  //          this.Hide();
  //      }
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Linq;
//using System.Text;


//float[],[] a1 = new float[1],[1];
//formPrincipal.textBox1.Text = f1;
//formPrincipal.Refresh();
// instanciafrm1.TextBox1.Text = f1;
// rpncalc.Form1.textBox1.Text = f1;


// <summary>
// string auxiliar para passar valor selecionado
// </summary>
//public string f1;