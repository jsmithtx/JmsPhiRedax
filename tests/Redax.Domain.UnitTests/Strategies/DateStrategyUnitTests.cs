using Redax.Domain.Strategies;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redax.Domain.UnitTests.Strategies
{
    public class DateStrategyUnitTests
    {
        [Theory]
        [InlineData("01/23/1981")]
        [InlineData("07/23/1991")]
        public void should_redact_birthdate(string date)
        {
            // arrange
            var input = new StringBuilder(@"Patient Name: John Doe
Date of Birth: " + date);
            var strategy = new DateStrategy();

            // act
            strategy.Execute(input);

            // assert
            input.ToString().ShouldBe(@"Patient Name: John Doe
Date of Birth: [REDACTED]");
        }
    }
}
