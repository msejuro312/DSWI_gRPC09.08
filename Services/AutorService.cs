using Grpc.Core;
using Microsoft.Data.SqlClient;
using Servicio_GRPC.Protos;

namespace Servicio_GRPC.Services
{
    public class AutorService:AutorS.AutorSBase
    {
        private readonly ILogger <AutorService> _logger;

        private List<Autor> autores;
        public AutorService(ILogger<AutorService> logger) 
        {
            _logger = logger;
            autores = listarAutores();
        }
        
        string conexion = "Server=.;Database=DB_BIBLIOTECA;Integrated Security=True;TrustServerCertificate=True";
        //"conexion": "server=.;database=DB_BIBLIOTECA;user=sa;password=sql;TrustServerCertificate=True;"

        List<Autor> listarAutores()
        {
            List<Autor> temporal = new List<Autor>();

            using (SqlConnection con = new SqlConnection(conexion))
            { 
                con.Open();
                using(SqlCommand command = new SqlCommand("sp_list_autores", con)) 
                {
                   command.CommandType = System.Data.CommandType.StoredProcedure;
                    using (SqlDataReader reader = command.ExecuteReader()) 
                    { 
                        while (reader.Read())
                        {
                            Autor autor = new Autor
                            {
                                AutorId = reader.GetString(0),
                                Nombre = reader.GetString(1),
                                Nacionalidad = reader.GetString(2),
                            };

                        }
                    }
                }
            }


            return temporal;
        }

        public override Task<Autores> GetAll(Empty request,ServerCallContext context)
        { 
            Autores response = new Autores();
            response.Items.AddRange(autores);
            return Task.FromResult(response);
        }
    }
}
