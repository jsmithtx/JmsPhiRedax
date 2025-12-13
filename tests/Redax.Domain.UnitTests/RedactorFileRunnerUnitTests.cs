using Microsoft.Extensions.Logging;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Redax.Domain.UnitTests
{
    public class RedactorFileRunnerUnitTests
    {
        [Fact]
        public void should_redact_all_important_data()
        {
            // arrange
            var runner =new RedactorFileRunner(new LoggerFactory().CreateLogger<IRedactorFileRunner>());
            var data = @"Patient Name: John Doe
Date of Birth: 01/23/1980
Social Security Number: 123-45-6789
Address: 123 Main St, Anytown, USA
Phone Number: (555) 123-4567
Email: john.doe@example.com
Medical Record Number: MRN-0012345

Order Details:
- Complete Blood Count (CBC)
- Comprehensive Metabolic Panel (CMP)";

            // act
            var result = runner.RedactData(data);

            // assert
            result.ShouldBe(@"Patient Name: [REDACTED]
Date of Birth: [REDACTED]
Social Security Number: [REDACTED]
Address: [REDACTED]
Phone Number: [REDACTED]
Email: [REDACTED]
Medical Record Number: [REDACTED]

Order Details:
- Complete Blood Count (CBC)
- Comprehensive Metabolic Panel (CMP)");
        }
    }
}
