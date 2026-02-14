using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using global::Library.Domain.Entities;
using Library.Domain.Entities;
namespace Library.Application.Interfaces
{


    namespace Library.Application.Interfaces
    {
        public interface IJwtTokenGenerator
        {
            string GenerateToken(User user);
        }
    }
}

