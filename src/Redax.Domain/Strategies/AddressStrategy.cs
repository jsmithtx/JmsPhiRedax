using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Redax.Domain.Strategies
{
    public class AddressStrategy : StrategyBase
    {
        /// <summary>
        /// Example where we will NOT use the regex approach -- address is too open ended!
        /// </summary>
        /// <returns></returns>
        protected override Regex? GetRegEx() => null;

        // do NOT return this one; this is used by the custom replacement...
        private static Regex _addressStart = new Regex(@"[Aa]ddress\:\s", RegexOptions.Compiled | RegexOptions.Multiline);

        protected override void Redact(StringBuilder data)
        {
            var text = data.ToString();
            var addressLineMatch = _addressStart.Match(text);
            if (addressLineMatch.Success)
            {
                // get the beginning of address to the end-of-line char
                var start = addressLineMatch.Index + addressLineMatch.Length;
                var end = text.IndexOf('\r', start);
                data.Replace(text.Substring(start, end - start), Constants.Redacted);
            }
        }
    }
}
