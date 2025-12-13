using Redax.Domain.Strategies;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redax.Domain.UnitTests.Strategies
{
    public class PhoneStrategyUnitTests
    {
        [Theory]
        [InlineData("(555) 123-4567")]
        [InlineData("555-123-4567")]
        public void should_redact_phone(string value)
        {
            // arrange
            var input = new StringBuilder(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: 123-45-6789
Address: 123 Main St, Anytown, USA
Phone Number: " +value+@"
Email: john.doe@example.com
Medical Record Number: MRN-0012345");
            var strategy = new PhoneStrategy();

            // act
            strategy.Execute(input);

            // assert
            input.ToString().ShouldBe(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: 123-45-6789
Address: 123 Main St, Anytown, USA
Phone Number: [REDACTED]
Email: john.doe@example.com
Medical Record Number: MRN-0012345");
        }
    }
}
