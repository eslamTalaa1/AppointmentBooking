using AppointmentBooking.DAL.Interfaces;
using AppointmentBooking.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace AppointmentBooking.DAL.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        public List<CustomerDto> GetActiveCustomers()
        {
            var list = new List<CustomerDto>();

            try
            {
                using (var con = SqlHelper.GetConnection())
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction(IsolationLevel.ReadCommitted))
                    using (var cmd = new SqlCommand("sp_GetActiveCustomers", con, transaction))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new CustomerDto
                                {
                                    CustomerId = (int)reader["CustomerId"],
                                    FullName = reader["FullName"].ToString()
                                });
                            }
                        }

                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                throw;
            }

            return list;
        }
    }
}
