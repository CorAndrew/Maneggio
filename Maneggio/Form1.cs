using System;
using System.IO;
using System.Windows.Forms;

namespace Maneggio
{
    public partial class Form1 : Form
    {
        // Array di struct per gestire i dati in memoria
        cavalli[] stalla = new cavalli[10];
        int pos = 0; // Contatore elementi inseriti
        string path = "maneggio"; // File di salvataggio

        // Definizione della struttura Cavalli
        struct cavalli
        {
            public string nome;
            public string razza;
            public int data;
            public bool sesso;

            public cavalli(string n, string r, int d, bool s)
            {
                nome = n;
                razza = r;
                data = d;
                sesso = s;
            }
        }

        public Form1()
        {
            InitializeComponent();
            // Associazione filtri input
            txtRazza.KeyPress += txtNome_KeyPress;
            txtNome.KeyPress += txtNome_KeyPress;
            radioSesso.Checked = true;
        }

        // Carica i dati dal file quando apri il programma
        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists(path))
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    string riga;
                    while ((riga = sr.ReadLine()) != null && pos < 10)
                    {
                        string[] dati = riga.Split(';');
                        if (dati.Length == 4)
                        {
                            stalla[pos] = new cavalli(dati[0], dati[1], Convert.ToInt32(dati[2]), Convert.ToBoolean(dati[3]));
                            pos++;
                        }
                    }
                }
                AggiornaInterfaccia();
            }
        }

        // Sincronizza ListBox e File di testo con l'array
        private void AggiornaInterfaccia()
        {
            listBox1.Items.Clear();
            using (StreamWriter sw = new StreamWriter(path, false))
            {
                for (int i = 0; i < pos; i++)
                {
                    string sessoStr;

                    if (stalla[i].sesso == true)
                    {
                        sessoStr = "Maschio";
                    }
                    else
                    {
                        sessoStr = "Femmina";
                    }
                    // Scrive nella listbox e nel file
                    listBox1.Items.Add($"Nome: {stalla[i].nome} | Razza: {stalla[i].razza} | Anno: {stalla[i].data} | Sesso: {sessoStr}");
                    sw.WriteLine($"{stalla[i].nome};{stalla[i].razza};{stalla[i].data};{stalla[i].sesso}");
                }
            }
        }

        // Aggiunge un nuovo cavallo
        private void btnSalva_Click(object sender, EventArgs e)
        {
            if (txtNome.Text != "" && txtRazza.Text != "" && txtAnno.Text != "")
            {
                if (pos >= 10)
                {
                    MessageBox.Show("Stalla piena (max 10 cavalli)!");
                    return;
                }

                stalla[pos] = new cavalli(txtNome.Text, txtRazza.Text, Convert.ToInt32(txtAnno.Text), radioSesso.Checked);
                pos++;
                AggiornaInterfaccia();
                PulisciCampi();
            }
            else MessageBox.Show("Compila tutti i campi!");
        }

        // Rimuove il cavallo selezionato
        private void btnElimina_Click(object sender, EventArgs e)
        {
            int indice = listBox1.SelectedIndex;
            if (indice != -1)
            {
                for (int i = indice; i < pos - 1; i++)
                {
                    stalla[i] = stalla[i + 1];
                }
                pos--;
                AggiornaInterfaccia();
                MessageBox.Show("Cavallo rimosso.");
            }
            else
            {
                MessageBox.Show("Seleziona un cavallo dalla lista.");
            }
        }

        // Sovrascrive i dati del cavallo selezionato
        private void btnModifica_Click(object sender, EventArgs e)
        {
            int indice = listBox1.SelectedIndex;
            if (indice != -1 && txtNome.Text != "")
            {
                stalla[indice] = new cavalli(txtNome.Text, txtRazza.Text, Convert.ToInt32(txtAnno.Text), radioSesso.Checked);
                AggiornaInterfaccia();
                MessageBox.Show("Dati aggiornati!");
            }
            else
            {
                MessageBox.Show("Seleziona un cavallo e compila i campi per modificare.");
            }
        }

        // Cerca per nome
        private void btnCerca_Click(object sender, EventArgs e)
        {
            string cerca = txtNome.Text;
            bool trovato = false;
            for (int i = 0; i < pos; i++)
            {
                if (stalla[i].nome.Equals(cerca, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Cavallo trovato");

                    trovato = true;
                    break;
                }
                
            }
            if (!trovato)
            {
                MessageBox.Show("Nessun cavallo trovato con questo nome.");
            }
        }

        // Gestione input e pulizia
        private void PulisciCampi()
        {
            txtNome.Clear(); 
            txtRazza.Clear(); 
            txtAnno.Clear();
            txtNome.Focus();
        }

        private void txtAnno_KeyDown(object sender, KeyEventArgs e)
        {
            bool isNumber = (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) || (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9);
            bool isControl = (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete);
            if (!isNumber && !isControl) e.SuppressKeyPress = true;
        }

        private void txtNome_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}