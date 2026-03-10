using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParallelLoadData
{
    public partial class Form1 : Form
    {
        private CancellationTokenSource _cts;
        List<Product> products = new List<Product>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "Enter product name...";
            textBox1.ForeColor = Color.Gray;
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            products.Clear();
            dataGridView1.DataSource = null;

            _cts = new CancellationTokenSource();
            var connectTask_SQL = ProductRepository.ConnectTableSQL(products, progressBar1, _cts.Token, label1);

            label1.Text = "Status: Loading...";

            try
            {
                await connectTask_SQL;
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("Loading was be stoped!");
            }

            if (connectTask_SQL.IsCompleted)
            {
                dataGridView1.DataSource = products;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            _cts.Cancel();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            var foundItem = textBox1.Text;
            var tempList = new List<Product>();
            tempList = null;

            if (products is null)
            {
                label1.Text = "Status: List is empty!";
                return;
            }
                
            var resultSearch = ProductRepository.SearchByName(products, textBox1.Text);
            
            dataGridView1.DataSource = resultSearch.ToList();

            if(tempList is null)
            {
                label1.Text = "Status: Search is not successful";
            }
            else
            {
                label1.Text = "Status: Search is successful";
            }

            resultSearch = null;
        }
    }
}
