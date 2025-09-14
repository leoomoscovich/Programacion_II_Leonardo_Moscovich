using System;
using System.Data;
using System.Data.SqlClient;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Services
{
    public class UnitOfWork : IDisposable
    {
        public SqlConnection Connection { get; }
        public SqlTransaction Transaction { get; private set; }

        public UnitOfWork(string cs)
        {
            Connection = new SqlConnection(cs);
            Connection.Open();
        }

        public void Begin()
        {
            Transaction = Connection.BeginTransaction(IsolationLevel.ReadCommitted);
        }
        public void Commit() 
        { Transaction?.Commit(); Transaction = null; }
        public void Rollback()
        { Transaction?.Rollback(); Transaction = null; }

        public void Dispose()
        {
            if (Transaction != null) Transaction.Rollback();
            if (Connection.State != ConnectionState.Closed) Connection.Close();
        }
    }
}

