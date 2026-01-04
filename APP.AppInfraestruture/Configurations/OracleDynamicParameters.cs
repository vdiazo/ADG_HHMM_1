using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace APP.AppInfraestruture.Configurations
{

    public class OracleDynamicParameters : SqlMapper.IDynamicParameters
    {
        private readonly DynamicParameters dynamicParameters = new DynamicParameters();
        private readonly List<OracleParameter> oracleParameters = new List<OracleParameter>();

        public void Add(string name, object value = null, OracleDbType? dbType = null, ParameterDirection? direction = null, int? size = null)
        {
            if (dbType == OracleDbType.RefCursor && direction == ParameterDirection.Output)
            {
                var oracleParam = new OracleParameter(name, dbType.Value);
                oracleParam.Direction = direction.Value;
                oracleParameters.Add(oracleParam);
            }
            else
            {
                dynamicParameters.Add(name, value, null, direction, size);
            }
        }

        public void AddParameters(IDbCommand command, SqlMapper.Identity identity)
        {
            ((SqlMapper.IDynamicParameters)dynamicParameters).AddParameters(command, identity);

            if (command is OracleCommand oracleCommand)
            {
                oracleCommand.Parameters.AddRange(oracleParameters.ToArray());
            }
        }
    }

}



