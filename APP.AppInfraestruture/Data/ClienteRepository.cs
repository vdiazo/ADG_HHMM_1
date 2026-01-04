//using APP.AppDomain.Entities;
//using APP.AppDomain.Interfaces.Repositories;
//using APP.AppInfraestruture.Configuration;
//using Dapper;

//namespace APP.AppInfraestruture.Data
//{

//    public class ClienteRepository : IClienteRepository
//    {
//        private readonly DatabaseConfig _conexion;

//        public ClienteRepository(DatabaseConfig conexion)
//        {
//            _conexion = conexion;
//        }

//        public List<Cliente> GetAll()
//        {
//            using (var db = _conexion.CrearConexion())
//            {
//                return db.Query<Cliente>("SELECT Id, Nombre, Edad FROM Cliente").ToList();
//            }
//        }

//        public Cliente? GetById(int id)
//        {
//            using (var db = _conexion.CrearConexion())
//            {
//                return db.QueryFirstOrDefault<Cliente>("SELECT Id, Nombre, Edad FROM Cliente WHERE Id = @Id", new { Id = id });
//            }
//        }

//        public void Add(Cliente cliente)
//        {
//            using (var db = _conexion.CrearConexion())
//            {
//                db.Execute("INSERT INTO Cliente (Nombre, Edad) VALUES (@Nombre, @Edad)", cliente);
//            }
//        }

//        public void Update(Cliente cliente)
//        {
//            using (var db = _conexion.CrearConexion())
//            {
//                db.Execute("UPDATE Cliente SET Nombre = @Nombre, Edad = @Edad WHERE Id = @Id", cliente);
//            }
//        }

//        public void Delete(int id)
//        {
//            using (var db = _conexion.CrearConexion())
//            {
//                db.Execute("DELETE FROM Cliente WHERE Id = @Id", new { Id = id });
//            }
//        }
//    }
//}
