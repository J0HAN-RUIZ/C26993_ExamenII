using Microsoft.Data.SqlClient;
using C26993_ExamenII.Model;

namespace C26993_ExamenII.DA
{
    public class MembresiaDA
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Examen2;Integrated Security=True";

        public List<Membresia> ObtenerTodas(string identificacion = "")
        {
            var lista = new List<Membresia>();
            using (var con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM Membresias WHERE 1=1";
                if (!string.IsNullOrEmpty(identificacion))
                    query += " AND Identificacion LIKE @Id";
                using (var cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(identificacion))
                        cmd.Parameters.AddWithValue("@Id", "%" + identificacion + "%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            lista.Add(Mapear(reader));
                    }
                }
            }
            return lista;
        }

        public Membresia ObtenerPorId(int id)
        {
            using (var con = new SqlConnection(connectionString))
            {
                con.Open();
                using (var cmd = new SqlCommand("SELECT * FROM Membresias WHERE Id = @Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) return Mapear(reader);
                    }
                }
            }
            return null;
        }

        public void Agregar(Membresia m)
        {
            using (var con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"INSERT INTO Membresias 
                    (Identificacion, Nombre, Apellidos, Telefono, PrecioBaseMensual, TipoDePlan, FechaDeInicio, FechaDeVencimiento, MontoTotal, Estado)
                    VALUES (@Identificacion, @Nombre, @Apellidos, @Telefono, @PrecioBaseMensual, @TipoDePlan, @FechaDeInicio, @FechaDeVencimiento, @MontoTotal, @Estado)";
                using (var cmd = new SqlCommand(query, con))
                {
                    AgregarParametros(cmd, m);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Editar(Membresia m)
        {
            using (var con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"UPDATE Membresias SET 
                    Nombre=@Nombre, Apellidos=@Apellidos, Telefono=@Telefono,
                    PrecioBaseMensual=@PrecioBaseMensual, TipoDePlan=@TipoDePlan,
                    FechaDeVencimiento=@FechaDeVencimiento, MontoTotal=@MontoTotal
                    WHERE Id=@Id";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", m.Nombre);
                    cmd.Parameters.AddWithValue("@Apellidos", m.Apellidos);
                    cmd.Parameters.AddWithValue("@Telefono", m.Telefono);
                    cmd.Parameters.AddWithValue("@PrecioBaseMensual", m.PrecioBaseMensual);
                    cmd.Parameters.AddWithValue("@TipoDePlan", m.TipoDePlan);
                    cmd.Parameters.AddWithValue("@FechaDeVencimiento", m.FechaDeVencimiento);
                    cmd.Parameters.AddWithValue("@MontoTotal", m.MontoTotal);
                    cmd.Parameters.AddWithValue("@Id", m.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Membresia> ObtenerActivas(string identificacion = "")
        {
            return ObtenerPorEstado(1, identificacion);
        }

        public List<Membresia> ObtenerVencidas(string identificacion = "")
        {
            return ObtenerPorEstado(2, identificacion);
        }

        private List<Membresia> ObtenerPorEstado(int estado, string identificacion = "")
        {
            var lista = new List<Membresia>();
            using (var con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM Membresias WHERE Estado = @Estado";
                if (!string.IsNullOrEmpty(identificacion))
                    query += " AND Identificacion LIKE @Id";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    if (!string.IsNullOrEmpty(identificacion))
                        cmd.Parameters.AddWithValue("@Id", "%" + identificacion + "%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            lista.Add(Mapear(reader));
                    }
                }
            }
            return lista;
        }

        private Membresia Mapear(SqlDataReader reader)
        {
            return new Membresia
            {
                Id = (int)reader["Id"],
                Identificacion = reader["Identificacion"].ToString(),
                Nombre = reader["Nombre"].ToString(),
                Apellidos = reader["Apellidos"].ToString(),
                Telefono = reader["Telefono"].ToString(),
                PrecioBaseMensual = (decimal)reader["PrecioBaseMensual"],
                TipoDePlan = (int)reader["TipoDePlan"],
                FechaDeInicio = (DateTime)reader["FechaDeInicio"],
                FechaDeVencimiento = (DateTime)reader["FechaDeVencimiento"],
                MontoTotal = (decimal)reader["MontoTotal"],
                Estado = (int)reader["Estado"]
            };
        }

        private void AgregarParametros(SqlCommand cmd, Membresia m)
        {
            cmd.Parameters.AddWithValue("@Identificacion", m.Identificacion);
            cmd.Parameters.AddWithValue("@Nombre", m.Nombre);
            cmd.Parameters.AddWithValue("@Apellidos", m.Apellidos);
            cmd.Parameters.AddWithValue("@Telefono", m.Telefono);
            cmd.Parameters.AddWithValue("@PrecioBaseMensual", m.PrecioBaseMensual);
            cmd.Parameters.AddWithValue("@TipoDePlan", m.TipoDePlan);
            cmd.Parameters.AddWithValue("@FechaDeInicio", m.FechaDeInicio);
            cmd.Parameters.AddWithValue("@FechaDeVencimiento", m.FechaDeVencimiento);
            cmd.Parameters.AddWithValue("@MontoTotal", m.MontoTotal);
            cmd.Parameters.AddWithValue("@Estado", m.Estado);
        }
    }
}