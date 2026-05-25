namespace ScriviELeggiUnFile
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNome = new TextBox();
            txtMazzo = new TextBox();
            txtID = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnAggiungiLista = new Button();
            lstStampa = new ListBox();
            btnImportaFile = new Button();
            btnSalvaFile = new Button();
            btnStampaLista = new Button();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(32, 35);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(130, 23);
            txtNome.TabIndex = 0;
            // 
            // txtMazzo
            // 
            txtMazzo.Location = new Point(32, 133);
            txtMazzo.Name = "txtMazzo";
            txtMazzo.Size = new Size(130, 23);
            txtMazzo.TabIndex = 1;
            // 
            // txtID
            // 
            txtID.Location = new Point(32, 83);
            txtID.Name = "txtID";
            txtID.Size = new Size(130, 23);
            txtID.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(181, 43);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 3;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(181, 91);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 4;
            label2.Text = "ID giocatore";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(181, 141);
            label3.Name = "label3";
            label3.Size = new Size(77, 15);
            label3.TabIndex = 5;
            label3.Text = "Nome Mazzo";
            // 
            // btnAggiungiLista
            // 
            btnAggiungiLista.Location = new Point(32, 180);
            btnAggiungiLista.Name = "btnAggiungiLista";
            btnAggiungiLista.Size = new Size(158, 54);
            btnAggiungiLista.TabIndex = 6;
            btnAggiungiLista.Text = "Aggiungi";
            btnAggiungiLista.UseVisualStyleBackColor = true;
            btnAggiungiLista.Click += btnAggiungiLista_Click;
            // 
            // lstStampa
            // 
            lstStampa.FormattingEnabled = true;
            lstStampa.ItemHeight = 15;
            lstStampa.Location = new Point(533, 12);
            lstStampa.Name = "lstStampa";
            lstStampa.Size = new Size(238, 274);
            lstStampa.TabIndex = 7;
            // 
            // btnImportaFile
            // 
            btnImportaFile.Location = new Point(430, 345);
            btnImportaFile.Name = "btnImportaFile";
            btnImportaFile.Size = new Size(158, 54);
            btnImportaFile.TabIndex = 8;
            btnImportaFile.Text = "Importa";
            btnImportaFile.UseVisualStyleBackColor = true;
            btnImportaFile.Click += btnImportaFile_Click;
            // 
            // btnSalvaFile
            // 
            btnSalvaFile.Location = new Point(613, 345);
            btnSalvaFile.Name = "btnSalvaFile";
            btnSalvaFile.Size = new Size(158, 54);
            btnSalvaFile.TabIndex = 9;
            btnSalvaFile.Text = "Salva";
            btnSalvaFile.UseVisualStyleBackColor = true;
            btnSalvaFile.Click += btnSalvaFile_Click;
            // 
            // btnStampaLista
            // 
            btnStampaLista.Location = new Point(32, 265);
            btnStampaLista.Name = "btnStampaLista";
            btnStampaLista.Size = new Size(158, 54);
            btnStampaLista.TabIndex = 10;
            btnStampaLista.Text = "Stampa";
            btnStampaLista.UseVisualStyleBackColor = true;
            btnStampaLista.Click += btnStampaLista_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStampaLista);
            Controls.Add(btnSalvaFile);
            Controls.Add(btnImportaFile);
            Controls.Add(lstStampa);
            Controls.Add(btnAggiungiLista);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtID);
            Controls.Add(txtMazzo);
            Controls.Add(txtNome);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private TextBox txtMazzo;
        private TextBox txtID;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnAggiungiLista;
        private ListBox lstStampa;
        private Button btnImportaFile;
        private Button btnSalvaFile;
        private Button btnStampaLista;
    }
}
