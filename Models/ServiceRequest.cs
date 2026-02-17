using System;

namespace ServiceRequestApp.Models
{
    public class ServiceRequest
    {
        public int RequestID { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string Detail { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
