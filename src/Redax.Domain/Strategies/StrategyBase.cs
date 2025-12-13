using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Redax.Domain.Strategies
{
    public abstract class StrategyBase : IStrategy
    {
        protected abstract Regex? GetRegEx();

        public virtual void Execute(StringBuilder data)
        {
            var regexApproach = GetRegEx();

            // if we have a regex approach returned, then do it
            if (regexApproach != null)
            {
                var match = regexApproach.Match(data.ToString());
                if (match.Success)
                    data.Replace(match.Groups["match"].Value, Constants.Redacted);

            }
            else
            {
                Redact(data);
            }
        }

        protected virtual void Redact(StringBuilder data) { }
    }
}
