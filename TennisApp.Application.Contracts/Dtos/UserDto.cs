using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TennisApp.Application.Contracts.Dtos;

namespace TennisApp.Application.Commands.Users
{
    public class UserDto: BaseDto
    {
        public string Email { get; set; }
        public bool IsLinkedToPlayer { get; set; }
    }
}
