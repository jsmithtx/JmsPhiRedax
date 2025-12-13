# PHI Redaction Application

This application processes text files in a certain format and redacts sensitive information as specified in the sample, outputing the sanitized files in a new directory.

## Assumptions

* Input files are plain text only, UTF8 encoded
* Input files must be smaller than 1KB

## Installation and Build

### Dependencies
* net8 (net6 is no longer supported)
* Directory `c:\temp` or modification of appsettings.json

### Build
* Execute `dotnet build` at the command line from the root solution folder.

IMPORTANT: The application should be run *as Administrator*. You may override the file input and output locations in the `appsettings.json` file under `InputDirectory` and `SanitizedOutputDirectory`.

## Run

1. Set the Redax.Web project as your startup project
2. Run in Debug mode
3. Use Microsoft Edge browser for debugging
4. Navigate to Process Files menu option
5. Select 'Choose' and pick one or multiple files for upload.. processing will begin when you are done
6. Check the results -- you can view the Input and Output directories for the results, or the site will display upload/process failed items.
7. Logging will appear on the Console and Debug windows (using Serilog)

## Design

The strategy pattern was used to implement the redaction on each different data type. Each data type implements the interface `IStrategy` (through the inherited `StrategyBase`) allowing the singleton `RedactorFileRunner` to scan the assembly on startup and add each of these to its strategy collection. When a file needs to be processed, the runner simply runs the redaction for every strategy in the collection. A new strategy can be added simply by adding a new class and inheriting from the `StrategyBase`, implementing the required overrides.

The developer can either use a Regular Expression or take control of the replacement, by returning <null> on the `GetRegex()` method call. Overriding the `Redact` method of the `StrategyBase` can then create a different approach.

The `AddressStrategy` is an example of an overridden approach.

## Unit Tests

Unit tests are written for most of the domain logic.

## Additional Dev Note

UI is Blazer and very rough (lots of copying) since I haven't done any UI dev in over a decade. As mentioned to James, my strengths are all back-end, DB, DevOps, and process. I had to let UI dev go years ago :).