using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Redax.Domain.Strategies
{
    public class MedicalRecordNumberStrategy : StrategyBase
    {
        /// <summary>
        /// MRN is an exact match
        /// </summary>
        private static Regex _mrn = new Regex(@"(?<match>MRN\-[0-9]{5,7})", RegexOptions.Compiled | RegexOptions.Multiline);

        protected override Regex? GetRegEx() => _mrn;
    }
}
