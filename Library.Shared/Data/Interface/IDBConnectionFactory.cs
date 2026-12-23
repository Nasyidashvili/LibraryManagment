using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Library.Shared.Data.Interface
{
    public interface IDBConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
