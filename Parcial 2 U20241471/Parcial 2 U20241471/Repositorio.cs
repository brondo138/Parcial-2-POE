using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Microsoft.Data.SqlClient;
using RepoDb;

namespace Parcial_2_U20241471.Repositorios
{
    public class Repositorio<T> where T : class
    {
        private readonly string _conexion;

        public Repositorio()
        {
            GlobalConfiguration.Setup().UseSqlServer();

            _conexion = ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
        }

        public void Insertar(T entidad)
        {
            using (var connection = new SqlConnection(_conexion))
            {
                connection.Insert(entidad);
            }
        }

        public List<T> ObtenerTodo()
        {
            using (var connection = new SqlConnection(_conexion))
            {
                return connection.QueryAll<T>().ToList();
            }
        }

        public void Actualizar(T entidad)
        {
            using (var connection = new SqlConnection(_conexion))
            {
                connection.Update(entidad);
            }
        }

        public void Eliminar(int id)
        {
            using (var connection = new SqlConnection(_conexion))
            {
                connection.Delete<T>(id);
            }
        }
    }
}
