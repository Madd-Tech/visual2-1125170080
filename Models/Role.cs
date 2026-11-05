using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Microsoft.VisualBasic.ApplicationServices;
using System.Collections.Generic;

namespace visual2_1125170080.Models
{

    public class Role : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<RoleMenu> RoleMenus
        { get; set; } = new HashSet<RoleMenu>();
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public ICollection<User> Users { get; set; }
        = new HashSet<User>();
    }
}

