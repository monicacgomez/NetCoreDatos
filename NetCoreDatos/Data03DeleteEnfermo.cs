using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace NetCoreDatos
{
    public class Data03DeleteEnfermo
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;
        public Data03DeleteEnfermo()
        {
            this.connectionString = @"Data Source=""LOCALHOST \DEVELOPER"";Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
        }

        public async Task DeleteEnfermoAsync(int inscripcion)
        {
            string sql = "DELETE FROM ENFERMO WHERE INSCRIPCION=@inscripcion";
            this.com.Parameters.AddWithValue("@inscripcion", inscripcion);
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            int filasAfectadas = await this.com.ExecuteNonQueryAsync();
            Console.WriteLine($"Filas afectadas: {filasAfectadas}");
            this.com.Parameters.Clear();
            await this.cn.CloseAsync();
        }

        public async Task ReadEnfermosAsync()
        {
            string sql = "SELECT * FROM ENFERMO";
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                string inscripcion = this.reader["INSCRIPCION"].ToString();
                string apellido = this.reader["APELLIDO"].ToString();
                Console.WriteLine($"Inscripcion: {inscripcion} - Apellido: {apellido}");
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
        }
    }
}