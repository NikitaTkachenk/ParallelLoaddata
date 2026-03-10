using Npgsql;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ParallelLoadData
{
    internal class ProductRepository
    {

        public ProductRepository()
        {

        }

        public static async Task ConnectTableSQL(List<Product> list, System.Windows.Forms.ProgressBar progressBar, CancellationToken token, System.Windows.Forms.Label status)
        {
            var countRows = 0;
            int defaultMinValue = 0;

            string hostServer = "Host=localhost;Port=5432;Username=postgres;Password=Nik2006151984_;Database=product_db";
            var connect = new NpgsqlConnection(hostServer);
            await connect.OpenAsync(token);

            var countCmd = new NpgsqlCommand("SELECT COUNT(*) FROM products", connect);
            int totalRows = Convert.ToInt32(await countCmd.ExecuteScalarAsync(token));

            progressBar.Maximum = totalRows;
            progressBar.Minimum = defaultMinValue;

            var requestSQL = new NpgsqlCommand("SELECT * FROM products", connect);
            var reader = requestSQL.ExecuteReader();

            while (await reader.ReadAsync())
            {
                if (token.IsCancellationRequested)
                {
                    status.Text = "Status: load was stoped!";
                    progressBar.Value = defaultMinValue;
                    return;
                }

                countRows += 1;

                var product = new Product(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetInt32(2),
                    reader.GetString(3)
                );

                list.Add(product);
                progressBar.Value = countRows;

                if (progressBar.Value == 100)
                {
                    status.Text = "Status: Load is successful!";
                }
                await Task.Delay(150);
            }
        }

        public static IEnumerable<Product> SearchByName(List<Product> list, string nameProduct)
        {
            if(list is null)
                throw new ArgumentNullException(nameof(list));
            
            var result = list.Where(p => p.Name == nameProduct);
            return result;
        }
    }
}
