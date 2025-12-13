using Redax.Domain.Strategies;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redax.Domain.UnitTests.Strategies
{
    public class MedicalRecordNumberStrategyUnitTests
    {
        [Theory]
        [InlineData("MRN-0012345")]
        [InlineData("MRN-9983829")]
        public void should_redact_medical_record_number(string value)
        {
            // arrange
            var input = new StringBuilder(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: 123-45-6789
Address: 123 Main St, Anytown, USA
Phone Number: (555) 123-4567
Email: john.doe@example.com
Medical Record Number: "+value);
            var strategy = new MedicalRecordNumberStrategy();

            // act
            strategy.Execute(input);

            // assert
            input.ToString().ShouldBe(@"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: 123-45-6789
Address: 123 Main St, Anytown, USA
Phone Number: (555) 123-4567
Email: john.doe@example.com
Medical Record Number: [REDACTED]");
        }
    }
}
