using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Redax.Domain.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redax.Domain
{
    public class RedactorFileRunner : IRedactorFileRunner
    {
        private readonly List<IStrategy> _strategies;
        private readonly ILogger<IRedactorFileRunner> _logger;
        public RedactorFileRunner(ILogger<IRedactorFileRunner> logger)
        {
            _logger = logger;

            // scan assembly for all the strategies and register
            var interfaceType = typeof(IStrategy);
            var strategies = typeof(RedactorFileRunner).Assembly.GetTypes().Where(t => interfaceType.IsAssignableFrom(t) && !t.IsAbstract)
                .Select(t => t);

            _strategies = new List<IStrategy>();
            foreach (var strategyType in strategies)
                _strategies.Add((IStrategy)Activator.CreateInstance(strategyType)!);

            _logger.LogWarning("Registration of redaction strategies found {count}", _strategies.Count);
        }
        public string RedactData(string data)
        {
            var builder = new StringBuilder(data);

            // go through all our strategies and run them!
            foreach (var strategy in _strategies)
                strategy.Execute(builder);

            return builder.ToString();
        }
    }
}
