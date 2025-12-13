using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Redax.Domain.Strategies
{
    public class DateStrategy : StrategyBase
    {
        /// <summary>
        /// Match only dates that are prefixed with 'Birth: ' text. (there might be an Order Date, etc.)
        /// </summary>
        private static Regex _date = new Regex(@"[Bb]irth\:\s(?<match>(0[1-9]|1[1,2])(\/|-)(0[1-9]|[12][0-9]|3[01])(\/|-)(19|20)\d{2})", RegexOptions.Compiled | RegexOptions.Multiline);

        protected override Regex? GetRegEx() => _date;
    }
}
