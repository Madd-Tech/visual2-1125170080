using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace visual2_1125170080.Models
{
    public class RoleMenu
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public Guid SideMenuId { get; set; }
        public SideMenu SideMenu { get; set; } = null!;
        public Guid? AssignedBy { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
