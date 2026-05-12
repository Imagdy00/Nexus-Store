using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Nexus.Domain.Entities;

namespace Nexus.Domain.Interfaces;

public interface ITokenService
{
    Task<string> CreateToken(AppUser user);

}