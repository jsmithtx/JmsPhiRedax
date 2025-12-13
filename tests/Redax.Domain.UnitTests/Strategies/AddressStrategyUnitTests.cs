using Redax.Domain.Strategies;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redax.Domain.UnitTests.Strategies
{
    public class AddressStrategyUnitTests
    {
        [Theory]
        [InlineData("123 Main St, Anytown, USA")]
        [InlineData("456 Some Main St E. CityName, TX")]
        public void should_redact_address(string value)
        {
            // arrange
            var input = new StringBuilder(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: 123-45-6789
Address: "+value+@"
Phone Number: (555) 123-4567
Email: john.doe@example.com
Medical Record Number: MRN-0012345");
            var strategy = new AddressStrategy();

            // act
            strategy.Execute(input);

            // assert
            input.ToString().ShouldBe(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: 123-45-6789
Address: [REDACTED]
Phone Number: (555) 123-4567
Email: john.doe@example.com
Medical Record Number: MRN-0012345");
        }
    }
}
