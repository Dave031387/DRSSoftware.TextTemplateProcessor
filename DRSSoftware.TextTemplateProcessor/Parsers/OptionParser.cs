namespace DRSSoftware.TextTemplateProcessor.Parsers;

/// <summary>
/// The <see cref="OptionParser"/> class is used for parsing the options on the file header or
/// segment header lines of the text template file.
/// </summary>
internal class OptionParser : DependencyCheckerBase, IOptionParser
{
    /// <summary>
    /// Creates a new instance of the <see cref="OptionParser"/> class.
    /// </summary>
    /// <param name="logger">
    /// A reference to the logger service.
    /// </param>
    internal OptionParser(ILogger logger) => Logger = NullDependencyCheck(logger, nameof(logger));

    /// <summary>
    /// A delegate that validates that the given <paramref name="optionName"/> is a valid option name.
    /// </summary>
    /// <param name="optionName">
    /// The option name to be validated.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the given <paramref name="optionName"/> is a valid option name;
    /// otherwise <see langword="false"/>
    /// </returns>
    internal delegate bool OptionValidator(string optionName);

    /// <summary>
    /// Gets a reference to the logger service.
    /// </summary>
    private ILogger Logger
    {
        get;
        init;
    }

    /// <summary>
    /// Gets a string array of option strings that are contained on the given template line.
    /// </summary>
    /// <param name="templateLine">
    /// A template line containing zero or more option strings of the form "OPTION=VALUE".
    /// </param>
    /// <returns>
    /// An array of option strings.
    /// </returns>
    public string[] GetOptionStrings(string templateLine) => templateLine.Length < SegmentNameStartColumn
        ? []
        : templateLine[MinTemplateLineLength..].Split(OptionSeparatorChars, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    /// <summary>
    /// Parse the given option string and return the option name and value if they are valid.
    /// </summary>
    /// <param name="optionString">
    /// The option string to be parsed and validated.
    /// </param>
    /// <param name="validator">
    /// The validator delegate used to validate the option name contained with the option string.
    /// </param>
    /// <param name="optionGroupName">
    /// A name that gives the option group currently being parsed. Valid values are "file header"
    /// and "segment header".
    /// </param>
    /// <param name="identifier">
    /// An optional identifier name. (Currently used to pass in the segment name found on the
    /// segment header being parsed.)
    /// </param>
    /// <returns>
    /// An <see cref="Option"/> instance containing the option name and option value that was found
    /// in the given option string.
    /// </returns>
    public Option Parse(string optionString, OptionValidator validator, string optionGroupName, string? identifier = null)
    {
        Option option = new();
        string identifierString = identifier is null
            ? optionGroupName
            : $"{identifier} {optionGroupName}";
        int optionIndex = GetOptionValueSeparatorIndex(optionString, identifierString);

        if (optionIndex is > 0)
        {
            string? optionName = GetOptionName(optionString, optionIndex, validator, identifierString);

            if (optionName is not null)
            {
                string? optionValue = GetOptionValue(optionString, optionIndex, optionName, identifierString);

                if (optionValue is not null)
                {
                    option.Name = optionName;
                    option.Value = optionValue;
                }
            }
        }

        return option;
    }

    /// <summary>
    /// Gets the option name from the given option string.
    /// </summary>
    /// <param name="optionString">
    /// The option string that is being parsed.
    /// </param>
    /// <param name="optionIndex">
    /// The index of the first operation value separator character within the given option string.
    /// </param>
    /// <param name="validator">
    /// The validator delegate used to validate the option name contained with the option string.
    /// </param>
    /// <param name="identifierString">
    /// The identifier string used when formatting log messages.
    /// </param>
    /// <returns>
    /// The option name if it is found to be valid; otherwise, <see langword="null"/>.
    /// </returns>
    private string? GetOptionName(string optionString, int optionIndex, OptionValidator validator, string identifierString)
    {
        string optionName = optionString[..optionIndex].ToUpperInvariant();

        if (!validator(optionName))
        {
            string message = GetMessage(MsgUnknownHeaderOptionFound,
                                        identifierString,
                                        optionString);
            Logger.Log(LogSeverity.Error, message);
            return null;
        }

        return optionName;
    }

    /// <summary>
    /// Gets the option value from the given option string.
    /// </summary>
    /// <param name="optionString">
    /// The option string that is being parsed.
    /// </param>
    /// <param name="optionIndex">
    /// The index of the first option value separator character within the given option string.
    /// </param>
    /// <param name="optionName">
    /// The option name that was extracted from the given option string.
    /// </param>
    /// <param name="identifierString">
    /// The identifier string used when formatting log messages.
    /// </param>
    /// <returns>
    /// The option value if it is found to be valid; otherwise, <see langword="null"/>.
    /// </returns>
    private string? GetOptionValue(string optionString, int optionIndex, string optionName, string identifierString)
    {
        optionIndex++;

        if (optionIndex == optionString.Length)
        {
            string message = GetMessage(MsgOptionValueMustFollowEqualsSign,
                                        identifierString,
                                        optionName);
            Logger.Log(LogSeverity.Error, message);
            return null;
        }

        return optionString[optionIndex..];
    }

    /// <summary>
    /// Gets the index of the first occurrence of the option value separator character within the
    /// given option string.
    /// </summary>
    /// <param name="optionString">
    /// The option string that is being parsed.
    /// </param>
    /// <param name="identifierString">
    /// The identifier string used when formatting log messages.
    /// </param>
    /// <returns>
    /// The index position of the option value separator character, or -1 if it is not found or invalid.
    /// </returns>
    private int GetOptionValueSeparatorIndex(string optionString, string identifierString)
    {
        int optionIndex = NotFound;

        if (optionString.Contains(OptionValueSeparator))
        {
            optionIndex = optionString.IndexOf(OptionValueSeparator);

            if (optionIndex < 1)
            {
                string message = GetMessage(MsgOptionNameMustPrecedeEqualsSign,
                                            identifierString);
                Logger.Log(LogSeverity.Error, message);
            }
        }
        else
        {
            string message = GetMessage(MsgInvalidFormOfOption,
                                        identifierString,
                                        optionString);
            Logger.Log(LogSeverity.Error, message);
        }

        return optionIndex;
    }
}