using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
namespace DataBase_form_project
{
    internal class DATABASE_connectioncs
    {
            private static string connectionString =
                @"Data Source=DESKTOP-V0C2AKN\SQLEXPRESS;
              Initial Catalog=LibraryDB;
              Integrated Security=True;
              TrustServerCertificate=True;";

            public static SqlConnection GetConnection()
            {
                SqlConnection con =
                    new SqlConnection(connectionString);

                return con;
            }
        }
    }
