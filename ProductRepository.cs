using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ParallelLoadData
{
    internal class ProductRepository
    {

        public ProductRepository()
        {

        }

        public static async Task OpenServerSQL(NpgsqlConnection connect, NpgsqlCommand request, NpgsqlDataReader reader)
        {
            await connect.OpenAsync();
            reader = request.ExecuteReader();
        }

        public static async Task ReaderTable(NpgsqlDataReader reader, List<Product> list)
        {
            while(await reader.ReadAsync())
            {
                var product = new Product(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetDecimal(2),
                    reader.GetString(3)
                );
                
                list.Add(product);
            }
        } 
    }
}
