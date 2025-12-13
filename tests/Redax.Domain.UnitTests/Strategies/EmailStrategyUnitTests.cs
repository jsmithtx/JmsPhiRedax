using Redax.Domain.Strategies;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redax.Domain.UnitTests.Strategies
{
    public class EmailStrategyUnitTests
    {
        [Theory]
        [InlineData("john.doe@example.com")]
        [InlineData("Joe.The.Main@supermail.org")]
        public void should_redact_email(string value)
        {
            // arrange
            var input = new StringBuilder(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: 123-45-6789
Address: 123 Main St, Anytown, USA
Phone Number: (555) 123-4567
Email: " +value+@"
Medical Record Number: MRN-0012345");
            var strategy = new EmailStrategy();

            // act
            strategy.Execute(input);

            // assert
            input.ToString().ShouldBe(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: 123-45-6789
Address: 123 Main St, Anytown, USA
Phone Number: (555) 123-4567
Email: [REDACTED]
Medical Record Number: MRN-0012345");
        }
    }
}
