using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// explicit for WebAPi backend Create Uer
namespace HMS_EntityLayer.DtoModels
{
    public class userCreateDto
    {
        public string userName { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string role { get; set; } = string.Empty;

    }
}
