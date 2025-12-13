using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redax.Domain.Strategies
{
    public interface IStrategy
    {
        void Execute(StringBuilder data);
    }
}
