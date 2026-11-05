using System;
using System.Collections.Generic;
using System.Text;

namespace visual2_1125170080.Models
{
    public class SideMenu:BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Path { get; set; }
        public int Order { get; set; }
        public Guid? ParentSideMenuId { get; set; }
        public SideMenu? ParentSideMenu { get; set; }
        public ICollection<SideMenu> Children { get; set; } = new HashSet<SideMenu>();
        public ICollection<RoleMenu> RoleMenus { get; set; } = new HashSet<RoleMenu>();
    }
    }

