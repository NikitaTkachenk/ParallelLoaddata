using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParallelLoadData
{
    public partial class Form1 : Form
    {

        private CancellationToken _cts;
        static string hostServer = "Host=localhost;Port=5432;Username=postgres;Password=Nik2006151984_;Database=product_db";
        static NpgsqlConnection connect = new NpgsqlConnection(hostServer);
        static NpgsqlCommand requestSQL = new NpgsqlCommand("SELECT * FROM salaries", connect);
        static NpgsqlDataReader reader;

        static List<Product> products = new List<Product>();

        Task openTask = ProductRepository.OpenServerSQL(connect, requestSQL, reader);
        Task ReaderTableTask = ProductRepository.ReaderTable(reader, products);

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await Task.WhenAll(openTask, ReaderTableTask);
        }
    }
}
