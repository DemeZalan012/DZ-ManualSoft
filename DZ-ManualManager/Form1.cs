using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using Newtonsoft.Json; 

namespace ManualManager
{
    
    public class Document
    {
        public string Id { get; set; }
        public string Nev { get; set; }
        public string Kategoria { get; set; }
        public string FájlElérésiÚt { get; set; }
        public DateTime Hozzáadva { get; set; }
    }

    public partial class Form1 : Form
    {
        
        private DataGridView dgv;
        private TextBox txtSearch;
        private Button btnAdd, btnDelete, btnOpen;
        private Panel headerPanel;

        private List<Document> documents = new List<Document>();
        private string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");
        private string dbFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database.json");

        public Form1()
        {
            
            this.Text = "Kézikönyv és Számla Kezelő";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245); 
            this.Font = new Font("Segoe UI", 10);

            if (!Directory.Exists(dataFolder)) Directory.CreateDirectory(dataFolder);

            InitializeCustomUI(); 
            LoadData();          
            RefreshGrid(documents);
        }

        private void InitializeCustomUI()
        {
            
            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 60;
            headerPanel.BackColor = Color.FromArgb(45, 45, 48);
            headerPanel.Padding = new Padding(10);


            txtSearch = new TextBox();
            txtSearch.Location = new Point(15, 18);
            txtSearch.Width = 250;
            txtSearch.BackColor = Color.White;
            
            txtSearch.TextChanged += TxtSearch_TextChanged;

            
            btnAdd = CreateStyledButton("Új dokumentum", new Point(280, 12), Color.FromArgb(0, 120, 215));
            btnAdd.Click += BtnAdd_Click;

            btnDelete = CreateStyledButton("Törlés", new Point(410, 12), Color.FromArgb(200, 40, 40));
            btnDelete.Click += BtnDelete_Click;

            btnOpen = CreateStyledButton("Megnyitás", new Point(540, 12), Color.FromArgb(60, 60, 60));
            btnOpen.Click += (s, e) => OpenSelectedFile();

            
            headerPanel.Controls.Add(txtSearch);
            headerPanel.Controls.Add(btnAdd);
            headerPanel.Controls.Add(btnDelete);
            headerPanel.Controls.Add(btnOpen);

            
            dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
            dgv.RowTemplate.Height = 35;
            dgv.CellDoubleClick += (s, e) => OpenSelectedFile();

            
            this.Controls.Add(dgv);
            this.Controls.Add(headerPanel);
        }
        private Button CreateStyledButton(string text, Point loc, Color color)
        {
            return new Button
            {
                Text = text,
                Location = loc,
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
        }

        

        private void LoadData()
        {
            if (File.Exists(dbFile))
            {
                string json = File.ReadAllText(dbFile);
                documents = JsonConvert.DeserializeObject<List<Document>>(json) ?? new List<Document>();
            }
        }

        private void SaveData()
        {
            string json = JsonConvert.SerializeObject(documents, Formatting.Indented);
            File.WriteAllText(dbFile, json);
        }

        private void RefreshGrid(List<Document> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            if (dgv.Columns["Id"] != null) dgv.Columns["Id"].Visible = false;
            if (dgv.Columns["FájlElérésiÚt"] != null) dgv.Columns["FájlElérésiÚt"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Minden fájl (*.*)|*.*" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string safeFileName = Path.GetFileName(ofd.FileName);
                    string destPath = Path.Combine(dataFolder, Guid.NewGuid().ToString() + "_" + safeFileName);

                    File.Copy(ofd.FileName, destPath);

                    documents.Add(new Document
                    {
                        Id = Guid.NewGuid().ToString(),
                        Nev = safeFileName,
                        Kategoria = safeFileName.ToLower().Contains("számla") ? "Számla" : "Kézikönyv",
                        FájlElérésiÚt = destPath,
                        Hozzáadva = DateTime.Now
                    });

                    SaveData();
                    RefreshGrid(documents);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string query = txtSearch.Text.ToLower();
            var filtered = documents.Where(d =>
                d.Nev.ToLower().Contains(query) ||
                d.Kategoria.ToLower().Contains(query)
            ).ToList();
            RefreshGrid(filtered);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count > 0)
            {
                var doc = (Document)dgv.SelectedRows[0].DataBoundItem;
                if (MessageBox.Show($"Biztosan törlöd: {doc.Nev}?", "Törlés", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (File.Exists(doc.FájlElérésiÚt)) File.Delete(doc.FájlElérésiÚt);
                    documents.Remove(doc);
                    SaveData();
                    RefreshGrid(documents);
                }
            }
        }

        private void OpenSelectedFile()
        {
            if (dgv.SelectedRows.Count > 0)
            {
                var doc = (Document)dgv.SelectedRows[0].DataBoundItem;
                Process.Start(new ProcessStartInfo(doc.FájlElérésiÚt) { UseShellExecute = true });
            }
        }
    }
}