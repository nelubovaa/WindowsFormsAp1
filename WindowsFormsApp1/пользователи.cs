namespace WindowsFormsApp1
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class пользователи
    {
        [Key]
        [StringLength(50)]
        public string логин { get; set; }

        [Required]
        [StringLength(50)]
        public string пароль { get; set; }

        public int роль { get; set; }
    }
}
