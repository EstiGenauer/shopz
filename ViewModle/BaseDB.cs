using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModle
{
    public abstract class BaseDB
    {
        public SqlConnection connection;
        public SqlCommand command;
        public SqlDataReader reader;

        public BaseDB()
        {
            connection = new SqlConnection(@"Server=(LocalDB)\MSSQLLocalDB;Database=C:\USERS\GENAU_LGO0YT5\DOCUMENTS\DATABASEZEHAVA.MDF;Integrated Security=True;Connect Timeout=30");

            command = new SqlCommand();
            command.Connection = connection;
        }

        public int SaveChanges(string sqlStr)
        {

            int record = 0;

            command.CommandText = sqlStr;
            try
            {

                command.Connection = this.connection;
                this.connection.Open();
                record = command.ExecuteNonQuery();
                command.CommandText = "Select @@Identity";
                lastId = (int)command.ExecuteScalar();


            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message + command.CommandText);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
            return record;
        }


        public List<Dictionary<string, object>> Select()
        {
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();


            connection.Open();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Dictionary<string, object> row = new Dictionary<string, object>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row.Add(reader.GetName(i), reader.GetValue(i));
                    }
                    rows.Add(row);
                }
            }

            return rows;
        }


        public int ExecuteCommand()
        {
            connection.Open();
            int rows = command.ExecuteNonQuery();
            connection.Close();
            return rows;
        }



        public void Open()
        {
            connection.Open();
        }

        protected void Close()
        {
            if (reader != null) reader.Close();
            connection.Close();
        }


        public abstract BaseEntity CreateModel(BaseEntity be);

        public abstract BaseEntity CreateEntity();
    }



}

