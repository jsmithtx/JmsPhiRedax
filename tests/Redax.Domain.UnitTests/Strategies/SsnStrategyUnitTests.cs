using Redax.Domain.Strategies;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redax.Domain.UnitTests.Strategies
{
    public class SsnStrategyUnitTests
    {
        [Theory]
        [InlineData("123-45-6789")]
        [InlineData("332-55-9983")]
        public void should_replace_ssn_with_redacted_text(string ssn)
        {
            // arrange
            var input = new StringBuilder(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: "+ssn+@"
Address: 123 Main St, Anytown, USA");
            var strategy = new SsnStrategy();

            // act
            strategy.Execute(input);

            // assert
            input.ToString().ShouldBe(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: [REDACTED]
Address: 123 Main St, Anytown, USA");
        }
    }
}
