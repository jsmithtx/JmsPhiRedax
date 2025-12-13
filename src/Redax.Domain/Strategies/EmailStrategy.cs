using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Redax.Domain.Strategies
{
    public class EmailStrategy : StrategyBase
    {
        private static Regex _email = new Regex(@"[Ee]mail:\s(?<match>([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+))", RegexOptions.Compiled | RegexOptions.Multiline);

        protected override Regex? GetRegEx() => _email;
    }
}
