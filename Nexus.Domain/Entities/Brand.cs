using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Nexus.Domain.Common;

namespace Nexus.Domain.Entities;

public class Brand : BaseEntity
{
    public string Name { get; set; } = null!;
}