using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using ServiceRequestApp.Models;
using System.Linq;
using System.Text.RegularExpressions;

namespace ServiceRequestApp.Data
{
    public class Database
    {
        private readonly string _dbPath;
        private readonly string _connString;

        public Database(string? dbFileName = null)
        {
            _dbPath = dbFileName ?? "ServiceRequest.db";
            _connString = $"Data Source={_dbPath};Version=3;";
            EnsureDatabase();
        }

        private void EnsureDatabase()
        {
            try
            {
                if (!File.Exists(_dbPath))
                {
                    SQLiteConnection.CreateFile(_dbPath);
                }

                using var conn = new SQLiteConnection(_connString);
                conn.Open();

                string createTable = @"CREATE TABLE IF NOT EXISTS ServiceRequests (
                    RequestID INTEGER PRIMARY KEY AUTOINCREMENT,
                    RequesterName TEXT NOT NULL,
                    ServiceType TEXT NOT NULL,
                    RequestDate TEXT NOT NULL,
                    Detail TEXT,
                    Contact TEXT NOT NULL,
                    Status TEXT NOT NULL
                );";

                using var cmd = new SQLiteCommand(createTable, conn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error initializing database: {ex.Message}");
            }
        }

        public bool ValidateInput(ServiceRequest req, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(req.RequesterName))
            {
                error = "Requester name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(req.ServiceType))
            {
                error = "Service type is required.";
                return false;
            }

            if (req.RequestDate == default)
            {
                error = "Request date is invalid.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(req.Contact))
            {
                error = "Contact is required.";
                return false;
            }

            // Simple contact format check (phone or email)
            var phoneRegex = new Regex(@"^[0-9\-\+\s()]{6,20}$");
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

            if (!phoneRegex.IsMatch(req.Contact) && !emailRegex.IsMatch(req.Contact))
            {
                error = "Contact must be a valid phone number or email.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(req.Status))
            {
                error = "Status is required.";
                return false;
            }

            return true;
        }

        public bool Save(ServiceRequest req, out string error)
        {
            error = string.Empty;
            try
            {
                if (!ValidateInput(req, out error))
                    return false;

                using var conn = new SQLiteConnection(_connString);
                conn.Open();

                string insert = @"INSERT INTO ServiceRequests (RequesterName, ServiceType, RequestDate, Detail, Contact, Status)
                                  VALUES (@RequesterName, @ServiceType, @RequestDate, @Detail, @Contact, @Status);";

                using var cmd = new SQLiteCommand(insert, conn);
                cmd.Parameters.AddWithValue("@RequesterName", req.RequesterName);
                cmd.Parameters.AddWithValue("@ServiceType", req.ServiceType);
                cmd.Parameters.AddWithValue("@RequestDate", req.RequestDate.ToString("o"));
                cmd.Parameters.AddWithValue("@Detail", req.Detail);
                cmd.Parameters.AddWithValue("@Contact", req.Contact);
                cmd.Parameters.AddWithValue("@Status", req.Status);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                System.Windows.Forms.MessageBox.Show($"Error saving record: {ex.Message}");
                return false;
            }
        }

        public bool Update(ServiceRequest req, out string error)
        {
            error = string.Empty;
            try
            {
                if (req.RequestID <= 0)
                {
                    error = "Invalid RequestID.";
                    return false;
                }

                if (!ValidateInput(req, out error))
                    return false;

                using var conn = new SQLiteConnection(_connString);
                conn.Open();

                string update = @"UPDATE ServiceRequests SET
                                    RequesterName=@RequesterName,
                                    ServiceType=@ServiceType,
                                    RequestDate=@RequestDate,
                                    Detail=@Detail,
                                    Contact=@Contact,
                                    Status=@Status
                                  WHERE RequestID=@RequestID;";

                using var cmd = new SQLiteCommand(update, conn);
                cmd.Parameters.AddWithValue("@RequesterName", req.RequesterName);
                cmd.Parameters.AddWithValue("@ServiceType", req.ServiceType);
                cmd.Parameters.AddWithValue("@RequestDate", req.RequestDate.ToString("o"));
                cmd.Parameters.AddWithValue("@Detail", req.Detail);
                cmd.Parameters.AddWithValue("@Contact", req.Contact);
                cmd.Parameters.AddWithValue("@Status", req.Status);
                cmd.Parameters.AddWithValue("@RequestID", req.RequestID);

                var rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                System.Windows.Forms.MessageBox.Show($"Error updating record: {ex.Message}");
                return false;
            }
        }

        public bool Delete(int requestId, out string error)
        {
            error = string.Empty;
            try
            {
                if (requestId <= 0)
                {
                    error = "Invalid RequestID.";
                    return false;
                }

                using var conn = new SQLiteConnection(_connString);
                conn.Open();

                string del = "DELETE FROM ServiceRequests WHERE RequestID=@RequestID;";
                using var cmd = new SQLiteCommand(del, conn);
                cmd.Parameters.AddWithValue("@RequestID", requestId);

                var rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                System.Windows.Forms.MessageBox.Show($"Error deleting record: {ex.Message}");
                return false;
            }
        }

        public List<ServiceRequest> ListAll()
        {
            var list = new List<ServiceRequest>();
            try
            {
                using var conn = new SQLiteConnection(_connString);
                conn.Open();

                string q = "SELECT RequestID, RequesterName, ServiceType, RequestDate, Detail, Contact, Status FROM ServiceRequests ORDER BY RequestDate DESC;";
                using var cmd = new SQLiteCommand(q, conn);
                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    var sr = new ServiceRequest
                    {
                        RequestID = rdr.GetInt32(0),
                        RequesterName = rdr.IsDBNull(1) ? string.Empty : rdr.GetString(1),
                        ServiceType = rdr.IsDBNull(2) ? string.Empty : rdr.GetString(2),
                        RequestDate = DateTime.TryParse(rdr.IsDBNull(3) ? string.Empty : rdr.GetString(3), out var dt) ? dt : DateTime.MinValue,
                        Detail = rdr.IsDBNull(4) ? string.Empty : rdr.GetString(4),
                        Contact = rdr.IsDBNull(5) ? string.Empty : rdr.GetString(5),
                        Status = rdr.IsDBNull(6) ? string.Empty : rdr.GetString(6)
                    };
                    list.Add(sr);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error listing records: {ex.Message}");
            }

            return list;
        }
    }
}
