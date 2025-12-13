using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Redax.Domain.Strategies
{
    public class NameStrategy : StrategyBase
    {
        /// <summary>
        /// Matching a name is difficult -- very open ended
        /// This matches text that follows a 'Name:' prefix
        /// </summary>
        private static Regex _name = new Regex("[Nn]ame\\:\\s?(?<match>[A-Za-z0-9]{1,}\\s[A-Za-z0-9]{1,})[\\r\\n]", RegexOptions.Compiled | RegexOptions.Multiline);
        
        protected override Regex? GetRegEx() => _name;
    }
}
