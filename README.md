# PHI Redaction Application

This application processes text files in a certain format and redacts sensitive information as specified in the sample, outputing the sanitized files in a new directory.

## Installation and Build

* Please ensure net8 is installed on the machine. 
* Execute `dotnet build` at the command line from the root solution folder.

IMPORTANT: The application should be run *as Administrator* and a temp directory `c:\temp` should exist locally (this is the default output). You may override that output in the `appsettings.json` file for the setting `SanitizedOutputDirectory`.

## Design

The strategy pattern was used to implement the redaction on each different data type. Each data type implements the interface `IStrategy` (through the inherited `StrategyBase`) allowing the singleton `RedactorFileRunner` to scan the assembly on startup and add each of these to its strategy collection. When a file needs to be processed, the runner simply runs the redaction for every strategy in the collection. A new strategy can be added simply by adding a new class and inheriting from the `StrategyBase`, implementing the required overrides.

The developer can either use a Regular Expression or take control of the replacement, by returning <null> on the `GetRegex()` method call. Overriding the `Redact` method of the `StrategyBase` can then create a different approach.

The `AddressStrategy` is an example of an overridden approach.

## Running the application

Set the Redax.Web project as startup and run.