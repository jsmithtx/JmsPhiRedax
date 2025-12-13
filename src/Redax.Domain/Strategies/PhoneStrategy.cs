using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Redax.Domain.Strategies
{
    public class PhoneStrategy : StrategyBase
    {
        /// <summary>
        /// Will match with the prefix 'Number: ' 
        /// </summary>
        private static Regex _phone = new Regex(@"[Nn]umber\:\s(?<match>\(?\d{3}\)?-? *\d{3}-? *-?\d{4})", RegexOptions.Compiled | RegexOptions.Multiline);

        protected override Regex? GetRegEx() => _phone;
    }
}
