using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DepEdLLC.Models
{
    [Keyless]
    public class UACSDropDownDapper
    {
        public int Id { get; set; }
        public string UacsCode { get; set; } = string.Empty;
        public DateTime? DateCreated { get; set; }
    }
}

