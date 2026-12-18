using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
using System.Windows.Forms; //eventos forms
using System.Runtime.InteropServices;//for DLL's
using System.Data; //dataset datatable
using System.Globalization;


namespace MINIrpncalc
{
    class cFunções
    {
        #region Variáveis e constantes
        [DllImport("user32.dll")]
        static extern int MapVirtualKey(uint uCode, uint uMapType);
        public foMINIrpncalc foMINI1;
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
        #endregion

        #region Funções
        protected string stDigitado(Keys keyData)
        {
            int nonVirtualKey = MapVirtualKey((uint)keyData, 2);// 2 para passar char se SHIFT 
            char mappedChar = Convert.ToChar(nonVirtualKey);
            string stteste1 = mappedChar.ToString();
            return stteste1;
        }
        public string Analiza(cLinhas cLi, object sender, KeyEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            string stAux1 = "";
            string stAntes = tb.Text;
            string stApertou = stDigitado(e.KeyData);
            string se2 = e.KeyCode.ToString();
            string se3 = e.KeyValue.ToString();
            string decimalChar = System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyDecimalSeparator;

            string stTecla = e.KeyValue.ToString();
            // 56 é a tecla "8": só vale como multiplicação com SHIFT (o "*"); sem SHIFT é o dígito 8
            if (stTecla == "56" && !e.Shift)
                stTecla = "";
            switch (stTecla)
            {
                case "\r"://Keys.Return:
                case "13":
                    // Enter sem nada digitado no verde: pega o valor do roxo (tbL1),
                    // coloca no verde e acrescenta na pilha/lista
                    if (foMINI1.tbL0.Text.Trim() == "" && foMINI1.tbL1.Text.Trim() != "")
                        foMINI1.tbL0.Text = foMINI1.tbL1.Text;
                    EmpurraDigitado(cLi, decimalChar);
                    atualiza(cLi);
                    stAux1 = "limpa";
                    break;
                //case Keys.Oemplus:
                //case Keys.Add:
                case "187":
                case "107":
                    Opera(cLi, '+', decimalChar);
                    stAux1 = "limpa";
                    break;
                //case Keys.OemMinus:
                //case Keys.Subtract:
                case "189":
                case "109":
                    // "-" é sempre subtração (como na HP): o número digitado entra e faz a conta.
                    // Para trocar o sinal use o botão +|- do formulário Funções.
                    // Única exceção: pilha vazia e nada digitado -> deixa escrever o "-" para
                    // começar um número negativo.
                    if (stAntes.Trim() == "" && cLi.uiTam == 0)
                    {
                        stAux1 = ""; // a caixa recebe o "-" normalmente
                    }
                    else
                    {
                        Opera(cLi, '-', decimalChar);
                        stAux1 = "limpa";
                    }
                    break;
                //case Keys.D8:
                //case Keys.Multiply:
                case "56":
                case "106":
                    Opera(cLi, '*', decimalChar);
                    stAux1 = "limpa";
                    break;
                //case Keys.None:
                //case Keys.Divide:
                case "193":
                case "111":
                    Opera(cLi, '/', decimalChar);
                    stAux1 = "limpa";
                    break;
                case "46": // Delete: com o verde vazio, apaga o último valor da pilha (o roxo)
                    if (stAntes.Trim() == "")
                    {
                        if (cLi.uiTam >= 1)
                        {
                            double descartado;
                            cLi.ComeValor(out descartado);
                            atualiza(cLi);
                        }
                        stAux1 = "limpa";
                    }
                    // com algo digitado, o Delete funciona normalmente na caixa de texto
                    break;
                case "38": // seta para cima: inverte o roxo (último) com o laranja (penúltimo)
                    EmpurraDigitado(cLi, decimalChar); // se houver número digitado, entra antes
                    if (cLi.uiTam >= 2)
                    {
                        double x, y;
                        cLi.ComeValor(out x);
                        cLi.ComeValor(out y);
                        cLi.Empurra(x);
                        cLi.Empurra(y);
                    }
                    atualiza(cLi);
                    stAux1 = "limpa";
                    break;
                // MessageBox.Show(e.KeyValue.ToString());
                default:
                    //MessageBox.Show(e.KeyData.ToString());
                    stAux1 = "";
                    break;
            }
            return stAux1;
        }

        /// <summary>
        /// Coloca na pilha o número que está digitado em tbL0 (se houver).
        /// Substitui o antigo SendKeys.Send("{ENTER}"), que rodava só depois da conta.
        /// </summary>
        private bool EmpurraDigitado(cLinhas cLi, string decimalChar)
        {
            string stPadra = foMINI1.tbL0.Text.Trim();
            if (stPadra == "")
                return false;
            // Aceita ponto ou vírgula como separador decimal, independente das
            // configurações regionais do Windows: troca a vírgula por ponto e
            // converte sempre com a cultura invariante (onde o decimal é ".").
            // NumberStyles.Float não aceita separador de milhar, então "1,5" e
            // "1.5" viram 1,5 (e não 15). Ex.: "2.75", "2,75", "-0.5", "1e3".
            stPadra = stPadra.Replace(",", ".");
            double number;
            if (!double.TryParse(stPadra, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
                return false;
            cLi.Empurra(number);
            foMINI1.tbL0.Clear();
            return true;
        }

        /// <summary>
        /// Coloca o número digitado na pilha e faz a conta com os dois últimos valores.
        /// Se não houver dois valores, não faz nada (evita estragar a pilha).
        /// </summary>
        private void Opera(cLinhas cLi, char op, string decimalChar)
        {
            EmpurraDigitado(cLi, decimalChar);
            if (cLi.uiTam >= 2)
            {
                Calcula(cLi, op);
                atualiza(cLi);
                CopiaResultado();
                return;
            }
            atualiza(cLi);
        }

        /// <summary>
        /// Depois de cada operação, copia o resultado (campo roxo) para a área de transferência.
        /// </summary>
        private void CopiaResultado()
        {
            foMINIrpncalc.CopiaParaAreaTransferencia(foMINI1.tbL1.Text);
        }

        #region Operações usadas pelo formulário Funções
        private static string SeparadorDecimal()
        {
            return System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        }

        /// <summary>
        /// Função de um número (sen, raiz, ln...): usa o número digitado ou, se não houver, o topo da pilha.
        /// </summary>
        public void AplicaUnaria(cLinhas cLi, Func<double, double> f)
        {
            EmpurraDigitado(cLi, SeparadorDecimal());
            if (cLi.uiTam >= 1)
            {
                double x;
                cLi.ComeValor(out x);
                cLi.Empurra(f(x));
                atualiza(cLi);
                CopiaResultado();
                return;
            }
            atualiza(cLi);
        }

        /// <summary>
        /// Função de dois números: y é o penúltimo da pilha e x é o último (topo).
        /// Ex.: y^x  ->  2 Enter 3 y^x = 8
        /// </summary>
        public void AplicaBinaria(cLinhas cLi, Func<double, double, double> f)
        {
            EmpurraDigitado(cLi, SeparadorDecimal());
            if (cLi.uiTam >= 2)
            {
                double x, y;
                cLi.ComeValor(out x);
                cLi.ComeValor(out y);
                cLi.Empurra(f(y, x));
                atualiza(cLi);
                CopiaResultado();
                return;
            }
            atualiza(cLi);
        }

        /// <summary>
        /// Coloca uma constante (π, e) na pilha, depois do número digitado (se houver).
        /// </summary>
        public void EmpurraValor(cLinhas cLi, double valor)
        {
            EmpurraDigitado(cLi, SeparadorDecimal());
            cLi.Empurra(valor);
            atualiza(cLi);
        }

        /// <summary>
        /// +|- : troca o sinal do número digitado; se não houver, troca o sinal do topo da pilha.
        /// </summary>
        public void TrocaSinal(cLinhas cLi)
        {
            string st = foMINI1.tbL0.Text.Trim();
            if (st != "")
            {
                foMINI1.tbL0.Text = st.StartsWith("-") ? st.Substring(1) : "-" + st;
                foMINI1.tbL0.SelectionStart = foMINI1.tbL0.Text.Length;
            }
            else
            {
                AplicaUnaria(cLi, x => -x);
            }
        }
        /// <summary>
        /// Exclui da pilha a posição selecionada na lista.
        /// </summary>
        public void RemovePosicao(cLinhas cLi, int posicao)
        {
            if (cLi.Remove(posicao))
                atualiza(cLi);
        }
        #endregion

        private void atualiza(cLinhas cLi)
        {
            try
            {
                foMINI1.tbL3.Text = cLi.doLista[cLi.uiTam - 2].ToString();
            }
            catch
            {
                foMINI1.tbL3.Text = "";
            }
            try
            {
                foMINI1.tbL1.Text = cLi.doLista[cLi.uiTam - 1].ToString();
            }
            catch
            {
                foMINI1.tbL1.Text = "";
            }
            try
            {
                ListViewItem[] lvItem = new ListViewItem[cLi.uiTam];
                foMINI1.stZ1 = new string[cLi.uiTam + 1];
                foMINI1.stZ2 = new string[cLi.uiTam + 1];
                int i1 = 0;
                foreach (double dd in cLi.doLista)
                {
                    foMINI1.stZ1[i1] = i1.ToString();
                    foMINI1.stZ2[i1++] = dd.ToString();
                }
                foMINI1.tbL0.Clear();
                foMINI1.tbL0.Text = string.Empty;
                DataSet dataSet = new DataSet();
                DataTable dataTable = dataSet.Tables.Add();
                dataTable.Columns.Add("Posição");
                dataTable.Columns.Add("Valor");
                // mostra só as posições ocupadas (uiTam); o vetor tem uma casa
                // extra vazia no fim, que aparecia na lista como um "0" a mais
                for (int i2 = 0; i2 < cLi.uiTam; i2++)
                {
                    dataTable.Rows.Add(foMINI1.stZ1[i2], foMINI1.stZ2[i2]);
                }
                foMINI1.dt1 = dataTable;
                foMINI1.foLi.dt2 = foMINI1.dt1;
                if (foMINI1.foLi.Visible)
                    foMINI1.foLi.crialista(); // atualiza a lista na hora, se estiver aberta
            }
            catch
            {
            }
        }
        public static void Calcula(cLinhas cli, char op)
        {
            double do1;
            double do2;
            cli.ComeValor(out do2);
            cli.ComeValor(out do1);
            switch (op)
            {
                case '+': cli.Empurra(do1 + do2);
                    break;
                case '-': cli.Empurra(do1 - do2);
                    break;
                case '*': cli.Empurra(do1 * do2);
                    break;
                case '/': cli.Empurra(do1 / do2);
                    break;
                default:
                    //Console.WriteLine("From Evaluate: Unexpected Error.");
                    break;
            }
        }
        public static void Pega0(out string stRt, ref string stEx)
        {
            int indexOfSpace;
            if (stEx.Length > 0)
            {
                indexOfSpace = stEx.IndexOf(' ');
                if (indexOfSpace == -1)
                {
                    stRt = stEx.Substring(0, stEx.Length);
                    stEx = "";
                }
                else
                {
                    stRt = stEx.Substring(0, indexOfSpace);
                    stEx = stEx.Substring(indexOfSpace + 1, stEx.Length - (indexOfSpace + 1));
                }
            }
            else
            {
                stRt = "";
            }
        }
        public static bool Éoperação(string st1)
        {
            return
            ((st1.Length == 1) &&
            ((st1[0] == '+') ||
            (st1[0] == '-') ||
            (st1[0] == '*') ||
            (st1[0] == '/')
            )
            );
        }
        public static bool Quit()
        {
            //string answer;
            //Console.WriteLine("Would you like to enter an expression? (yes/no)");
            //answer = Console.ReadLine();
            return true;//(answer.Equals("no"));
        }
        #endregion
    }
}
//foMINI1.tbL0.Focus();
//SendKeys.Send("{CTRL}+{A}");
//SendKeys.Send("{DELETE}");
