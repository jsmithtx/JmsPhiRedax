using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Redax.Domain.Strategies
{
    public class SsnStrategy : StrategyBase
    {
        /// <summary>
        /// This one is a safe "wild" match -- if we find anything that matches the pattern, redact it!
        /// </summary>
        private static Regex _ssn = new Regex(@"(?<match>[0-9]{3}\-[0-9]{2}\-[0-9]{4})", RegexOptions.Compiled | RegexOptions.Multiline);

        protected override Regex? GetRegEx() => _ssn;
    }
}
