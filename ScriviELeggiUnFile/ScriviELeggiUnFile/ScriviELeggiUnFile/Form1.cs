using System.IO;
using System.Text;
namespace ScriviELeggiUnFile
{
    public partial class Form1 : Form
    {
        //Variabili globali
        List<Pokemon> ListaGiocatore = new List<Pokemon>();
        

        string percorsoFile = "dati_Giocatori.txt";
        public Form1()
        {
            InitializeComponent();
        }

        //Dichiarazione Struct
        struct Pokemon
        {
            public string Nome;
            public int ID;
            public string Mazzo;

            public string Scrivi()
            {
                return Nome + " , " + ID + " , " + Mazzo;
            }
        }

        // funzioni e procedure

        //salva i valori letti e li mette sulla lista
        void CaricaGiocatore()
        {
            string Nome = txtNome.Text;
            int ID = Convert.ToInt32(txtID.Text);
            string Mazzo = txtMazzo.Text;
            Pokemon p = new Pokemon();
            p.Nome = Nome;
            p.ID = ID;
            p.Mazzo = Mazzo;
            ListaGiocatore.Add(p);
            MessageBox.Show("Giocatore aggiunto");
        }

        //Procedura che stampa la lista
        void StampaLista()
        {
            lstStampa.Items.Clear();
            foreach (Pokemon c in ListaGiocatore)
            {
                lstStampa.Items.Add(c.Nome + " , " + c.ID + " , " + c.Mazzo);
            }
        }

        // Procedura Dove tutto quello che c'è stritto nel file viene messo nella lista
        void LeggiFile()
        {
            {
                if (!File.Exists(percorsoFile)) // controllo esistenza file
                {
                    MessageBox.Show("Errore, file non trovato");
                    return;
                }

                try
                {
                    Pokemon g = new Pokemon();

                    using (StreamReader sr = new StreamReader(percorsoFile))
                    {
                        string riga = sr.ReadLine();

                        while ((riga = sr.ReadLine()) != null) // leggo righe
                        {
                            if (!string.IsNullOrWhiteSpace(riga)) // ignoro righe vuote
                            {
                                string[] dati = riga.Split(';');

                                if (dati.Length == 3)
                                {
                                    if (int.TryParse(dati[1], out int ID)) // controllo ID
                                    {
                                        g.Nome = dati[0];
                                        g.ID = ID;
                                        g.Mazzo = dati[2];


                                        ListaGiocatore.Add(g); // aggiungo alla lista
                                    }
                                }
                            }
                        }
                    }

                    MessageBox.Show("Caricamento dati funzionante");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Errore durante la lettura");
                }
            }
        }



        //Procedura su cui Stampo tutta la lista nel file
        void StampaFile()
        {
            if (ListaGiocatore.Count == 0) // controllo lista vuota
            {
                MessageBox.Show("Lista vuota");
                return;
            }
            try
            {
                using (StreamWriter sw = new StreamWriter(percorsoFile, false))
                {
                    foreach (Pokemon c in ListaGiocatore)
                    {
                        sw.WriteLine(c.Scrivi());
                    }
                }

                MessageBox.Show("Dati salvati dalla lista al file");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore nei dati");
            }
        }

        private void btnAggiungiLista_Click(object sender, EventArgs e)
        {
            CaricaGiocatore();
            
        }

        private void btnImportaFile_Click(object sender, EventArgs e)
        {
            LeggiFile();

        }

        private void btnSalvaFile_Click(object sender, EventArgs e)
        {
            StampaFile();
        }

        private void btnStampaLista_Click(object sender, EventArgs e)
        {
            StampaLista();
        }
    }
}
