using AppointmentBooking.DAL.Interfaces;
using AppointmentBooking.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace AppointmentBooking.DAL.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        public void CreateAppointment(int customerId, int serviceId, DateTime dateTime, string notes)
        {
            try
            {
                using (var con = SqlHelper.GetConnection())
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction())
                    using (var cmd = new SqlCommand("sp_CreateAppointment", con, transaction))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CustomerId", customerId);
                        cmd.Parameters.AddWithValue("@ServiceId", serviceId);
                        cmd.Parameters.AddWithValue("@AppointmentDateTime", dateTime);
                        cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);

                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                throw;
            }
        }

        public void UpdateStatus(int appointmentId, byte status)
        {
            try
            {
                using (var con = SqlHelper.GetConnection())
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction())
                    using (var cmd = new SqlCommand("sp_UpdateAppointmentStatus", con, transaction))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);
                        cmd.Parameters.AddWithValue("@Status", status);

                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                throw;
            }
        }

        public List<AppointmentListDto> GetAppointments(int? customerId, int? serviceId, byte? status, DateTime? fromDate, DateTime? toDate)
        {
            var list = new List<AppointmentListDto>();
            try
            {
                using (var con = SqlHelper.GetConnection())
                using (var cmd = new SqlCommand("sp_GetAppointments", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerId", (object)customerId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ServiceId", (object)serviceId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", (object)status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FromDate", (object)fromDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ToDate", (object)toDate ?? DBNull.Value);

                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AppointmentListDto
                            {
                                AppointmentId = (int)reader["AppointmentId"],
                                CustomerName = reader["CustomerName"].ToString(),
                                ServiceTitle = reader["ServiceTitle"].ToString(),
                                AppointmentDateTime = (DateTime)reader["AppointmentDateTime"],
                                Status = (byte)reader["Status"],
                                CreatedDate = (DateTime)reader["CreatedDate"]
                            });
                        }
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

        public AppointmentDetailsDto GetAppointmentById(int appointmentId)
        {
            try
            {
                using (var con = SqlHelper.GetConnection())
                using (var cmd = new SqlCommand("sp_GetAppointmentById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);

                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return new AppointmentDetailsDto
                        {
                            AppointmentId = appointmentId,
                            FullName = reader["FullName"].ToString(),
                            Mobile = reader["Mobile"].ToString(),
                            Email = reader["Email"].ToString(),
                            Title = reader["Title"].ToString(),
                            DurationMinutes = (int)reader["DurationMinutes"],
                            Price = (decimal)reader["Price"],
                            AppointmentDateTime = (DateTime)reader["AppointmentDateTime"],
                            Status = (byte)reader["Status"],
                            Notes = reader["Notes"]?.ToString(),
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            UpdatedDate = reader["UpdatedDate"] as DateTime?
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                throw;
            }
        }
    }
}
