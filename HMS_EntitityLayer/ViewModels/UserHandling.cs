using HMS_EntityLayer.DtoModels;
using HMS_EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_EntityLayer.ViewModels
{
    public class UserHandling 
    {
        public User User { get; set; } = new User();
        public UserDto UserDto { get; set; } = new UserDto();
    }
}
