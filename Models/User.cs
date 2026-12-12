using System;

namespace visual2_1125170080.Models
{
    public class User : BaseEntity
    {
        public string Username{ get; set; } = string.Empty;
        public byte[]? PasswordHash { get; set; }
        public byte[]? PasswordSalt { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public Guid RoleId { get; set; }
        public Role? Role { get; set; } 
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public bool IsSystemMaster { get; set; } = false;

        public string CoopName { get; set; } = string.Empty;
        public string CoopCode { get; set; } = string.Empty;
        public ICollection<FinanceSetting> FinanceSettings { get; set; } = new HashSet<FinanceSetting>();
        public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();

    }
    }
