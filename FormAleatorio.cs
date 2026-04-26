using System;
using System.Windows.Forms;
using System.IO;

namespace AnalisadorMegaSena
{
    public partial class FormAleatorio : Form
    {
        public StreamWriter fileWriter; // writes data to text file
        private StreamReader fileReader; // reads data from a text file
      private string fileName;
        FileStream output;

     int MAX = 300;
     string jogoscarregados = "";
     int quantidadealeatorios = 0;      // armazenará os aleatórios escolhidos (quantidade)
     int [,] apostas;
     int linha = 0;
     int ndois = 0, ntres = 0, nquatro = 0, ncinco = 0, nseis = 0;		// são inicializados com 0 na construção de megasena. Podem ser utilizados para apontamentos de quantidades de acertos. Exemplo. Quantidade de acertos de 2 igual a 350 -> ndois=350

        public FormAleatorio()
        {
            InitializeComponent();
        }

        int[,] dadosaleatorios = new int[300, 6];
        int[,] dados2 = new int[10000, 6];      // armazena resultados da mega sena em array


int repetido(int apos, int num)
{

		for(int i=0; i<6;i++)
		{

			if (apostas[apos,i]==num)
			return 1;
				
		}
			

	return 0;
}
private void armazenaraleatorios()
{


    int espacos = 0;      //
    string dezena = "";
    string dezena2 = "";
    string dezena3 = "";
    string dezena4 = "";
    string dezena5 = "";
    string dezena6 = "";

    int idezena = 0;
    int idezena2 = 0;
    int idezena3 = 0;
    int idezena4 = 0;
    int idezena5 = 0;
    int idezena6 = 0;

    int linhasdejogos = 0;

    for (int xx = 0; xx < richTextaleatorios.TextLength; xx++)
    {
        if (richTextaleatorios.Text[xx] == '\t')
        {
            espacos++;

            if (espacos == 1 && richTextaleatorios.Text[xx + 1] != '\n' && richTextaleatorios.Text[xx + 1] != '\t')
            {
                dezena += richTextaleatorios.Text[xx + 1];
              //  if (richTextaleatorios.Text[xx + 2] != '\n' && richTextaleatorios.Text[xx + 2] != '\t')
                //    dezena += richTextaleatorios.Text[xx + 2];

            }
        }
        if (espacos == 2 && richTextaleatorios.Text[xx + 1] != '\n' && richTextaleatorios.Text[xx + 1] != '\t')
        {
            dezena2 += richTextaleatorios.Text[xx + 1];
          //  if (richTextaleatorios.Text[xx + 2] != '\n' && richTextaleatorios.Text[xx + 2] != '\t')
            //    dezena2 += richTextaleatorios.Text[xx + 2];
        }
        if (espacos == 3 && richTextaleatorios.Text[xx + 1] != '\n' && richTextaleatorios.Text[xx + 1] != '\t')
        {
            dezena3 += richTextaleatorios.Text[xx + 1];
           // if (richTextaleatorios.Text[xx + 2] != '\n' && richTextaleatorios.Text[xx + 2] != '\t')
             //   dezena3 += richTextaleatorios.Text[xx + 2];
        }
        if (espacos == 4 && richTextaleatorios.Text[xx + 1] != '\n' && richTextaleatorios.Text[xx + 1] != '\t')
        {
            dezena4 += richTextaleatorios.Text[xx + 1];
          //  if (richTextaleatorios.Text[xx + 2] != '\n' && richTextaleatorios.Text[xx + 2] != '\t')
            //    dezena4 += richTextaleatorios.Text[xx + 2];

        }
        if (espacos == 5 && richTextaleatorios.Text[xx + 1] != '\n' && richTextaleatorios.Text[xx + 1] != '\t')
        {
            dezena5 += richTextaleatorios.Text[xx + 1];
            //if (richTextaleatorios.Text[xx + 2] != '\n' && richTextaleatorios.Text[xx + 2] != '\t')
              //  dezena5 += richTextaleatorios.Text[xx + 2];

        }
        if (espacos == 6 && richTextaleatorios.Text[xx + 1] != '\n' && richTextaleatorios.Text[xx + 1] != '\t')
        {
            dezena6 += richTextaleatorios.Text[xx + 1];
            //if (richTextaleatorios.Text[xx + 2] != '\n' && richTextaleatorios.Text[xx + 2] != '\t')
              //  dezena6 += richTextaleatorios.Text[xx + 2];

        }

        if (espacos > 6)
        {
            // MessageBox.Show(dezena.ToString()+"-"+dezena2.ToString()+"-"+dezena3.ToString()+"-"+dezena4.ToString()+"-"+dezena5.ToString()+"-"+dezena6.ToString());
            espacos = 0;

            idezena = Convert.ToInt32(dezena);
            idezena2 = Convert.ToInt32(dezena2);
            idezena3 = Convert.ToInt32(dezena3);
            idezena4 = Convert.ToInt32(dezena4);
            idezena5 = Convert.ToInt32(dezena5);
            idezena6 = Convert.ToInt32(dezena6);

            dadosaleatorios[linhasdejogos, 0] = idezena;
            dadosaleatorios[linhasdejogos, 1] = idezena2;
            dadosaleatorios[linhasdejogos, 2] = idezena3;
            dadosaleatorios[linhasdejogos, 3] = idezena4;
            dadosaleatorios[linhasdejogos, 4] = idezena5;
            dadosaleatorios[linhasdejogos, 5] = idezena6;

            linhasdejogos++;

            dezena = "";
            dezena2 = "";
            dezena3 = "";
            dezena4 = "";
            dezena5 = "";
            dezena6 = "";

        }


    }
    }


void geradoraleatorio(int limitador)
{

    //	FILE * entrada, * saida;
    int x, i;

    int[] numeros = new int[60];
    string aleatoriosstring = "";

    apostas = new int[MAX, 6];

    int SEMENTE;
    Random randomNumbers = new Random(); // random-number generator

    for (i = 0; i < 60; i++)
        numeros[i] = i + 1;

    for (x = 0; x < limitador; x++)			// limitdor é uma variável pública da classe megasena. Armazena a quantidade de números que será processado comparando com MAX = número máximo de possibilidades de ocorrência da megasena
    {
        for (i = 0; i < 6; i++)
            apostas[x, i] = 0;				// apostas é um array global e é definida por apostas[MAX][6]
    }


    //dado.aposta[0]=0;


    i = MAX - x;
    limitador = MAX - i;				// limitdor é uma variável pública da classe megasena. Armazena a quantidade de números que será processado comparando com MAX = número máximo de possibilidades de ocorrência da megasena

    for (x = 0; x < limitador; x++)		// x está controlando  a quantidade de apostas (número de apostas com 6 dezenas)
    {
        for (i = 0; i < 6; )
        {


            SEMENTE = randomNumbers.Next();

            if (repetido(x, numeros[SEMENTE % 60]) == 0)
            {			// repetido() retorna 0 para dezena não repetida dentro das 6 dezenas aleatórias que estão sendo criadas
                apostas[x, i] = numeros[SEMENTE % 60]; i++;				// o módulo retorna 0 a 59, no array é 1 a 60
            }				// o módulo retorna 0 a 59, no array é 1 a 60
            else
                continue;

            //	srand(unsigned int(time(NULL)));
        }

    }

    for (x = 0; x < limitador; x++)		// limitador é variável global utilizado em geraraleatorio()
    {

        aleatoriosstring += x+1 + "º:" + '\t';

        for (i = 0; i < 6; i++)
        {

            aleatoriosstring += apostas[x, i].ToString() + '\t';

        }

        aleatoriosstring += "\n";



    }

    richTextaleatorios.Text = aleatoriosstring;
}
        bool _ignorandoEvento = false;

        private void checkListaAleatorios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_ignorandoEvento) return;
            if (checkListaAleatorios.SelectedItem == null) return;

            label1.Text = "Números Gerados";

            if (int.TryParse(checkListaAleatorios.SelectedItem.ToString(), out int item))
            {
                label1.Text = "Análises Geradas...";
                quantidadealeatorios = item;
                geradoraleatorio(item);
            }

            _ignorandoEvento = true;
            checkListaAleatorios.ClearSelected();
            _ignorandoEvento = false;
        }


        private void textBoxAleatorio_TextChanged(object sender, EventArgs e)
        {

        }
        private void fechararquivo()
        {

            // determine whether file exists
            if (output != null)
            {
                // close file
                try
                {
                    output.Close(); // close FileStream
                } // end try
                // notify user of error closing file
                catch (IOException)
                {
                    MessageBox.Show("Cannot close file", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                } // end catch

            }
        
             }
            
            private void abrirarquivoparaleitura()
        {
            // create and show dialog box enabling user to save file
            DialogResult result; // result of SaveFileDialog

            using (SaveFileDialog fileChooser = new SaveFileDialog())
            {
                fileChooser.CheckFileExists = false; // let user create file
                result = fileChooser.ShowDialog();
                fileName = fileChooser.FileName; // name of file to save data
            }


            // ensure that user clicked "OK"
            if (result == DialogResult.OK)
            {
                // show error if user specified invalid file
                if (fileName == string.Empty)
                    MessageBox.Show("Invalid File Name", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    // save file via FileStream if user specified valid file
                    try
                    {
                        // open file with write access
                         output = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write);


                        // sets file to where data is written
                        fileWriter = new StreamWriter(output);
                    }

                    catch (IOException)
                    {
                        // notify user if file does not exist
                        MessageBox.Show("Error opening file", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    } // end catch


                }
            }
        }

        private void gravaraleatorios_Click(object sender, EventArgs e)
        {
            try              // bloco para gravaçao dos aleatórios
            {
                abrirarquivoparaleitura();

                fileWriter.WriteLine(richTextaleatorios.Text);
            }

            catch (IOException)
            {
                MessageBox.Show("Error Writing to File", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            } // end catch
            // notify user if error occurs regarding parameter format
            catch (FormatException)
            {
                MessageBox.Show("Invalid Format", "Error",
                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            } // end catch          // fim bloco para gravaçao dos aleatórios

            fechararquivo();

        }

        private void FormAleatorio_Load(object sender, EventArgs e)
        {
            richTextaleatorios.Clear();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextaleatorios.Clear();
        }

        private void richTextaleatorios_TextChanged(object sender, EventArgs e)
        {

        }
        void compararaleatorios(int cd1, int cd2, int cd3, int cd4, int cd5, int cd6)
        {

            int acertos = 0;
            int um = 0, dois = 0, tres = 0, quatro = 0, cinco = 0, seis = 0;		// armazena as contabilizações de acertos com 1 número, 2 números, etc...


            for (int t = 0; t < linha; t++)				// linha é a quantidade de jogos já realizados pela cef...
            // linha é uma variável privada da classe mega sena do tipo inteiro
            {
                // richTextBox1.Text += dados2[t, 0] + "\t" + dados2[t, 1] + "\t" + dados2[t, 2] + "\t" + dados2[t, 3] + "\t" + dados2[t, 4] + "\t" + dados2[t, 5] + "\n";

                // dados2 contém os resultados da megasena armazenados na memória. Esses resultados foram extraidos do arquivo resultados.txt

                if (dados2[t, 0] == cd1)
                {
                    acertos++;
                }
                if (dados2[t, 0] == cd2)
                {
                    acertos++;
                }
                if (dados2[t, 0] == cd3)
                {
                    acertos++;
                }
                if (dados2[t, 0] == cd4)
                {		// as dezenas fornecidas pelo usuário são comparadas com o resultado da megasena armazenado em dados2. O número do concurso do resultado é controlado por t
                    acertos++;
                }
                if (dados2[t, 0] == cd5)
                {
                    acertos++;
                }
                if (dados2[t, 0] == cd6)
                {
                    acertos++;
                }

                ///////////////////////////////////////////////////////////////////
                if (dados2[t, 1] == cd1)
                {
                    acertos++;
                }
                if (dados2[t, 1] == cd2)
                {
                    acertos++;
                }

                if (dados2[t, 1] == cd3)
                {
                    acertos++;
                }

                if (dados2[t, 1] == cd4)
                {		// as dezenas fornecidas pelo usuário são comparadas com o resultado da megasena armazenado em dados2. O número do concurso do resultado é controlado por t
                    acertos++;
                }


                if (dados2[t, 1] == cd5)
                {
                    acertos++;
                }

                if (dados2[t, 1] == cd6)
                {
                    acertos++;
                }

                ///////////////////////////////////////////////////////////////////


                if (dados2[t, 2] == cd1)
                {
                    acertos++;
                }

                if (dados2[t, 2] == cd2)
                {
                    acertos++;
                }
                if (dados2[t, 2] == cd3)
                {
                    acertos++;
                }
                if (dados2[t, 2] == cd4)
                {		// as dezenas fornecidas pelo usuário são comparadas com o resultado da megasena armazenado em dados2. O número do concurso do resultado é controlado por t
                    acertos++;
                }
                if (dados2[t, 2] == cd5)
                {
                    acertos++;
                }
                if (dados2[t, 2] == cd6)
                {
                    acertos++;
                }

                ///////////////////////////////////////////////////////////////////

                if (dados2[t, 3] == cd1)
                {
                    acertos++;
                }

                if (dados2[t, 3] == cd2)
                {
                    acertos++;
                }
                if (dados2[t, 3] == cd3)
                {
                    acertos++;
                }
                if (dados2[t, 3] == cd4)
                {		// as dezenas fornecidas pelo usuário são comparadas com o resultado da megasena armazenado em dados2. O número do concurso do resultado é controlado por t
                    acertos++;
                }
                if (dados2[t, 3] == cd5)
                {
                    acertos++;
                }
                if (dados2[t, 3] == cd6)
                {
                    acertos++;
                }

                ///////////////////////////////////////////////////////////////////

                if (dados2[t, 4] == cd1)
                {
                    acertos++;
                }

                if (dados2[t, 4] == cd2)
                {
                    acertos++;
                }
                if (dados2[t, 4] == cd3)
                {
                    acertos++;
                }
                if (dados2[t, 4] == cd4)
                {		// as dezenas fornecidas pelo usuário são comparadas com o resultado da megasena armazenado em dados2. O número do concurso do resultado é controlado por t
                    acertos++;
                }
                if (dados2[t, 4] == cd5)
                {
                    acertos++;
                }
                if (dados2[t, 4] == cd6)
                {
                    acertos++;
                }

                ///////////////////////////////////////////////////////////////////

                if (dados2[t, 5] == cd1)
                {
                    acertos++;
                }

                if (dados2[t, 5] == cd2)
                {
                    acertos++;
                }
                if (dados2[t, 5] == cd3)
                {
                    acertos++;
                }
                if (dados2[t, 5] == cd4)
                {		// as dezenas fornecidas pelo usuário são comparadas com o resultado da megasena armazenado em dados2. O número do concurso do resultado é controlado por t
                    acertos++;
                }
                if (dados2[t, 5] == cd5)
                {
                    acertos++;
                }
                if (dados2[t, 5] == cd6)
                {
                    acertos++;
                }





                if (acertos == 1)
                    um++;					// contabiliza a quantidade de acerto denominado pela variável, ex: quantidade de acertos com número 1 igual a 300 -> um=300;

                if (acertos == 2)
                    dois++;					// contabiliza a quantidade de acerto denominado pela variável, ex: quantidade de acertos com número 1 igual a 300 -> um=300;

                if (acertos == 3)
                    tres++;					// contabiliza a quantidade de acerto denominado pela variável, ex: quantidade de acertos com número 1 igual a 300 -> um=300;

                if (acertos == 4)
                    quatro++;					// contabiliza a quantidade de acerto denominado pela variável, ex: quantidade de acertos com número 1 igual a 300 -> um=300;

                if (acertos == 5)
                    cinco++;					// contabiliza a quantidade de acerto denominado pela variável, ex: quantidade de acertos com número 1 igual a 300 -> um=300;

                if (acertos == 6)
                    seis++;					// contabiliza a quantidade de acerto denominado pela variável, ex: quantidade de acertos com número 1 igual a 300 -> um=300;

                //resultcomparacoes[t,t]=acertos;
                acertos = 0;					// zera acertos para recomeçar contagem com a comparação com o próximo concurso controlado por t em dados2[concurso][dezenas]

            }

            //int ndois,ntres,nquatro,ncinco,nseis;		 são inicializados com 0 na construção de megasena. Podem ser utilizados para apontamentos de quantidades de acertos. Exemplo. Quantidade de acertos de 2 igual a 350 -> ndois=350

            if (tres >= ntres || quatro >= nquatro || cinco >= ncinco || seis >= nseis || dois >= ndois)
            {

                richTextaleatorios.Text += "\n\nSequência em análise:" + (char)9 + cd1.ToString() + (char)9 + cd2.ToString() + (char)9 + cd3.ToString() + (char)9 + cd4.ToString() + (char)9 + cd5.ToString() + (char)9 + cd6.ToString();
                richTextaleatorios.Text += (char)13 + " Quantidade de acertos de 1 numero ao longo dos anos: " + um.ToString();
                richTextaleatorios.Text += (char)13 + " Quantidade de acertos de 2 numero ao longo dos anos: " + dois.ToString();
                richTextaleatorios.Text += (char)13 + " Quantidade de acertos de 3 numero ao longo dos anos: " + tres.ToString();
                richTextaleatorios.Text += (char)13 + " Quantidade de acertos de 4 numero ao longo dos anos: " + quatro.ToString();
                richTextaleatorios.Text += (char)13 + " Quantidade de acertos de 5 numero ao longo dos anos: " + cinco.ToString();
                richTextaleatorios.Text += (char)13 + " Quantidade de acertos de 6 numero ao longo dos anos: " + seis.ToString();


                um = 0;
                dois = 0;
                tres = 0;
                quatro = 0;
                cinco = 0;
                seis = 0;
            }


        }

        private void carregarjogos()
        {

            //MessageBox.Show("Carregue o arquivo com os resultados históricos...", "Carregamento...", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult result; // result of OpenFileDialog
            string fileName; // name of file containing data

            using (OpenFileDialog fileChooser = new OpenFileDialog())
            {
                result = fileChooser.ShowDialog();
                fileName = fileChooser.FileName; // get specified name

            } // end using

            // ensure that user clicked "OK"
            if (result == DialogResult.OK)
            {

                // show error if user specified invalid file
                if (fileName == string.Empty)
                    MessageBox.Show("Invalid File Name", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    try
                    {
                        // create FileStream to obtain read access to file

                        FileStream input = new FileStream(
                        fileName, FileMode.Open, FileAccess.Read);

                        // set file from where data is read
                        fileReader = new StreamReader(input);


                    } // end try
                    catch (IOException)
                    {
                        MessageBox.Show("Error reading from file",
                        "File Error", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    } // end catch
                } // end else
            } // end if

            string inputFields = ""; // will store individual pieces of data*/

            try
            {
                string inputRecord = fileReader.ReadToEnd();


                inputFields = inputRecord;
                jogoscarregados = inputFields;
            }
            catch (NullReferenceException)
            {
                MessageBox.Show("Você deverá selecionar o arquivo Resultados.txt para obter os resultados mais atualizados utilizados para as análises...", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException)
            {
                MessageBox.Show("Error Reading from File", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            } // end catch


            for (int xx = 0; xx < inputFields.Length; xx++)  // contára a quantidades de jogos ocorridos no arquivo resultados.tx
            {
                if (inputFields[xx] == '\n')
                {
                    linha++;
                }
            }
            int espacos = 0;      //
            string dezena = "";
            string dezena2 = "";
            string dezena3 = "";
            string dezena4 = "";
            string dezena5 = "";
            string dezena6 = "";

            int idezena = 0;
            int idezena2 = 0;
            int idezena3 = 0;
            int idezena4 = 0;
            int idezena5 = 0;
            int idezena6 = 0;

            int linhasdejogos = 0;

            for (int xx = 0; xx < inputFields.Length; xx++)
            {
                if (inputFields[xx] == (char)9)
                {
                    espacos++;

                    if (espacos == 1)
                    { }
                    if (espacos == 2 && inputFields[xx + 1] != (char)13 && inputFields[xx + 1] != (char)9)
                    {
                        dezena += inputFields[xx + 1];
                        if (inputFields[xx + 2] != (char)13 && inputFields[xx + 2] != (char)9)
                            dezena += inputFields[xx + 2];
                    }
                    if (espacos == 3 && inputFields[xx + 1] != (char)13 && inputFields[xx + 1] != (char)9)
                    {
                        dezena2 += inputFields[xx + 1];
                        if (inputFields[xx + 2] != (char)13 && inputFields[xx + 2] != (char)9)
                            dezena2 += inputFields[xx + 2];
                    }
                    if (espacos == 4 && inputFields[xx + 1] != (char)13 && inputFields[xx + 1] != (char)9)
                    {
                        dezena3 += inputFields[xx + 1];
                        if (inputFields[xx + 2] != (char)13 && inputFields[xx + 2] != (char)9)
                            dezena3 += inputFields[xx + 2];

                    }
                    if (espacos == 5 && inputFields[xx + 1] != (char)13 && inputFields[xx + 1] != (char)9)
                    {
                        dezena4 += inputFields[xx + 1];
                        if (inputFields[xx + 2] != (char)13 && inputFields[xx + 2] != (char)9)
                            dezena4 += inputFields[xx + 2];

                    }
                    if (espacos == 6 && inputFields[xx + 1] != (char)13 && inputFields[xx + 1] != (char)9)
                    {
                        dezena5 += inputFields[xx + 1];
                        if (inputFields[xx + 2] != (char)13 && inputFields[xx + 2] != (char)9)
                            dezena5 += inputFields[xx + 2];

                    }
                    if (espacos == 7 && inputFields[xx + 1] != (char)13 && inputFields[xx + 1] != (char)9)
                    {
                        dezena6 += inputFields[xx + 1];
                        if (inputFields[xx + 2] != (char)13 && inputFields[xx + 2] != (char)9)
                            dezena6 += inputFields[xx + 2];

                    }
                    if (espacos > 7)
                    {
                        // MessageBox.Show(dezena.ToString()+"-"+dezena2.ToString()+"-"+dezena3.ToString()+"-"+dezena4.ToString()+"-"+dezena5.ToString()+"-"+dezena6.ToString());
                        espacos = 0;
                        try
                        {
                            idezena = Convert.ToInt32(dezena);
                            idezena2 = Convert.ToInt32(dezena2);
                            idezena3 = Convert.ToInt32(dezena3);
                            idezena4 = Convert.ToInt32(dezena4);
                            idezena5 = Convert.ToInt32(dezena5);
                            idezena6 = Convert.ToInt32(dezena6);

                            dados2[linhasdejogos, 0] = idezena;
                            dados2[linhasdejogos, 1] = idezena2;
                            dados2[linhasdejogos, 2] = idezena3;
                            dados2[linhasdejogos, 3] = idezena4;
                            dados2[linhasdejogos, 4] = idezena5;
                            dados2[linhasdejogos, 5] = idezena6;

                            linhasdejogos++;

                            dezena = "";
                            dezena2 = "";
                            dezena3 = "";
                            dezena4 = "";
                            dezena5 = "";
                            dezena6 = "";
                        }
                        catch (FormatException)
                        {
                            MessageBox.Show("Você deverá solecionar o arquivo Resultados.txt correto!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Application.Exit();
                        }
                    }


                }
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Aguarde. Processando...";

            carregarjogos();
            armazenaraleatorios();
            
            richTextaleatorios.Clear();


            for (int x = 0; x < quantidadealeatorios; x++)
            {
                compararaleatorios(dadosaleatorios[x, 0], dadosaleatorios[x, 1], dadosaleatorios[x, 2], dadosaleatorios[x, 3], dadosaleatorios[x, 4], dadosaleatorios[x, 5]);
            }

            label1.Text = "Análises Geradas...";

        }
    }
}
