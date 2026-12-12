using System;
using System.Collections.Generic;
using System.Text;

namespace visual2_1125170080.Models
{
    public class ApiSetting : BaseEntity
    {
        public string CoopCode { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public string CoopName { get; set; } = string.Empty; 
        public int TimeoutSeconds { get; set; } = 30;
    }
}
