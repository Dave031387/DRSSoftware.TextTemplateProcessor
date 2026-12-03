namespace DRSSoftware.TextTemplateProcessor.Parsers;

/// <summary>
/// The <see cref="FileHeaderParser"/> class is used for parsing the file header line of a text
/// template file to extract the file header options.
/// </summary>
internal class FileHeaderParser : DependencyCheckerBase, IFileHeaderParser
{
    /// <summary>
    /// Creates a new instance of the <see cref="FileHeaderParser"/> class.
    /// </summary>
    /// <param name="delimiterService">
    /// A reference to the token delimiter service.
    /// </param>
    /// <param name="indentProcessor">
    /// A reference to the indent processor service.
    /// </param>
    /// <param name="logger">
    /// A reference to the logger service.
    /// </param>
    /// <param name="optionParser">
    /// A reference to the option parser service.
    /// </param>
    internal FileHeaderParser(IDelimiterService delimiterService, IIndentProcessor indentProcessor, ILogger logger, IOptionParser optionParser)
    {
        DelimiterService = NullDependencyCheck(delimiterService, nameof(delimiterService));
        IndentProcessor = NullDependencyCheck(indentProcessor, nameof(indentProcessor));
        Logger = NullDependencyCheck(logger, nameof(logger));
        OptionParser = NullDependencyCheck(optionParser, nameof(optionParser));
        DelimiterEscapeCharacter = DefaultDelimiterEscapeCharacter;
        TabSize = DefaultTabSize;
        TokenEndDelimiter = DefaultTokenEndDelimiter;
        TokenStartDelimiter = DefaultTokenStartDelimiter;
    }

    /// <summary>
    /// Gets or sets the delimiter escape character that was specified on the template file header.
    /// </summary>
    /// <remarks>
    /// The default delimiter escape character will be returned if no escape character was specified
    /// on the file header.
    /// </remarks>
    private char DelimiterEscapeCharacter
    {
        get;
        set;
    }

    /// <summary>
    /// Gets a reference to the token delimiter service.
    /// </summary>
    private IDelimiterService DelimiterService
    {
        get;
        init;
    }

    /// <summary>
    /// Gets a reference to the indent processor service.
    /// </summary>
    private IIndentProcessor IndentProcessor
    {
        get;
        init;
    }

    /// <summary>
    /// Gets a reference to the logger service.
    /// </summary>
    private ILogger Logger
    {
        get;
        init;
    }

    /// <summary>
    /// Gets a reference to the option parser service.
    /// </summary>
    private IOptionParser OptionParser
    {
        get;
        init;
    }

    /// <summary>
    /// Gets or sets the tab size that was specified on the template file header.
    /// </summary>
    /// <remarks>
    /// The default tab size will be returned if no tab size was specified on the file header.
    /// </remarks>
    private int TabSize
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the token end delimiter value that was specified on the template file header.
    /// </summary>
    /// <remarks>
    /// The default token end delimiter will be returned if no end delimiter was specified on the
    /// file header.
    /// </remarks>
    private string TokenEndDelimiter
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the token start delimiter value that was specified on the template file header.
    /// </summary>
    /// <remarks>
    /// The default token start delimiter will be returned if no start delimiter was specified on
    /// the file header.
    /// </remarks>
    private string TokenStartDelimiter
    {
        get;
        set;
    }

    /// <summary>
    /// Initializes the state of the <see cref="IDelimiterService"/> and <see
    /// cref="IIndentProcessor"/> objects used by this <see cref="FileHeaderParser"/> object.
    /// </summary>
    public void Initialize()
    {
        DelimiterService.Initialize(TokenStartDelimiter, TokenEndDelimiter, DelimiterEscapeCharacter);
        IndentProcessor.Initialize(TabSize);
    }

    /// <summary>
    /// Parses the file header line from the text template file and handles any file options that
    /// are found.
    /// </summary>
    /// <param name="headerLine">
    /// The file header line from the text template file.
    /// </param>
    public void Parse(string headerLine)
    {
        string[] args = OptionParser.GetOptionStrings(headerLine);

        if (args.Length is 0)
        {
            string message = GetMessage(MsgFileHeaderHasNoOptions);
            Logger.Log(LogSeverity.Warning, message);
        }
        else
        {
            ParseFileOptions(args);
        }
    }

    /// <summary>
    /// Parses the options on the given file header line and sets the corresponding properties if
    /// the values are valid.
    /// </summary>
    /// <remarks>
    /// Because the entire file header line is parsed, the first argument found will be the file
    /// header code. Therefore, the first file header option will be the second argument found.
    /// </remarks>
    /// <param name="args">
    /// The option arguments from the file header line.
    /// </param>
    private void ParseFileOptions(string[] args)
    {
        bool tabOptionFound = false;
        bool startDelimiterOptionFound = false;
        bool endDelimiterOptionFound = false;
        bool delimiterEscapeOptionFound = false;
        string startDelimiterValue = TokenStartDelimiter;
        string endDelimiterValue = TokenEndDelimiter;
        string delimiterEscapeValue = DelimiterEscapeCharacter.ToString();

        foreach (string arg in args)
        {
            Option option = OptionParser.Parse(arg, IsValidFileHeaderOption, FileHeaderOptionGroup);

            if (option.IsEmpty)
            {
                continue;
            }

            if ((option.Name is TabSizeOption && tabOptionFound)
                || (option.Name is EndDelimiterOption && endDelimiterOptionFound)
                || (option.Name is StartDelimiterOption && startDelimiterOptionFound)
                || (option.Name is DelimiterEscapeOption && delimiterEscapeOptionFound))
            {
                string message = GetMessage(MsgFoundDuplicateFileHeaderOption,
                                            option.Name);
                Logger.Log(LogSeverity.Warning, message);
                continue;
            }

            switch (option.Name)
            {
                case TabSizeOption:
                    SetTabSizeOption(option.Value);
                    tabOptionFound = true;
                    break;

                case EndDelimiterOption:
                    endDelimiterValue = option.Value;
                    endDelimiterOptionFound = true;
                    break;

                case StartDelimiterOption:
                    startDelimiterValue = option.Value;
                    startDelimiterOptionFound = true;
                    break;

                case DelimiterEscapeOption:
                    delimiterEscapeValue = option.Value;
                    delimiterEscapeOptionFound = true;
                    break;

                default:
                    // This case should never be reached because the option name is validated by the
                    // OptionParser class.
                    break;
            }
        }

        if (startDelimiterOptionFound || endDelimiterOptionFound || delimiterEscapeOptionFound)
        {
            SetTokenDelimiterValues(startDelimiterValue, endDelimiterValue, delimiterEscapeValue);
        }
    }

    /// <summary>
    /// Validates the tab size option value and sets the tab size to that value if it is valid.
    /// </summary>
    /// <param name="optionValue">
    /// The value of the option to validate.
    /// </param>
    private void SetTabSizeOption(string optionValue)
    {
        if (IndentProcessor.IsValidTabSizeValue(optionValue, out int tabValue))
        {
            TabSize = tabValue;
            IndentProcessor.SetTabSize(TabSize);
        }
        else
        {
            string message = GetMessage(MsgInvalidFileHeaderTabSizeOption,
                                        optionValue,
                                        DefaultTabSize);
            Logger.Log(LogSeverity.Error, message);
        }
    }

    /// <summary>
    /// Validates the token delimiter values that were entered on the file header line and sets the
    /// token delimiters to those values if they are valid.
    /// </summary>
    /// <param name="startDelimiterValue">
    /// The new token start delimiter value.
    /// </param>
    /// <param name="endDelimiterValue">
    /// The new token end delimiter value.
    /// </param>
    /// <param name="delimiterEscapeValue">
    /// The new delimiter escape value.
    /// </param>
    private void SetTokenDelimiterValues(string startDelimiterValue, string endDelimiterValue, string delimiterEscapeValue)
    {
        if (delimiterEscapeValue.Length > 1)
        {
            string msg = GetMessage(MsgDelimiterEscapeMustBeSingleCharacter);
            Logger.Log(LogSeverity.Error, msg);
        }
        else if (DelimiterService.SetTokenDelimiters(startDelimiterValue, endDelimiterValue, delimiterEscapeValue[0]))
        {
            DelimiterEscapeCharacter = delimiterEscapeValue[0];
            TokenEndDelimiter = endDelimiterValue;
            TokenStartDelimiter = startDelimiterValue;
        }
        else
        {
            string message = GetMessage(MsgInvalidTokenDelimitersSpecifiedOnFileHeader);
            Logger.Log(LogSeverity.Error, message);
        }
    }
}