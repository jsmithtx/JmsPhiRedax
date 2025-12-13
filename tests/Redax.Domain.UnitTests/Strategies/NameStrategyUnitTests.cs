using Redax.Domain.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shouldly;

namespace Redax.Domain.UnitTests.Strategies
{
    public class NameStrategyUnitTests
    {
        [Fact]
        public void should_replace_name_with_redacted_text()
        {
            // arrange
            var input = new StringBuilder(@"Patient Name: John Doe
Date of Birth: 01/23/1980");
            var strategy = new NameStrategy();

            // act
            strategy.Execute(input);

            // assert
            input.ToString().ShouldBe(@"Patient Name: [REDACTED]
Date of Birth: 01/23/1980");
        }
    }
}
