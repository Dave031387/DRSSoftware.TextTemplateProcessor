using System.Text;
using FileHeaderOption = (string Name, string Value);

namespace DRSSoftware.TextTemplateProcessor.Parsers;

[ExcludeFromCodeCoverage]
public class FileHeaderParserTests : MoqUnitTestBase
{
    [Fact]
    public void CreateFileHeaderParserWithNullDelimiterService_ShouldThrowException()
    {
        // Arrange
        IDelimiterService delimiterService = null!;
        string expected = GetNullDependencyMessage(nameof(FileHeaderParser),
                                                   nameof(IDelimiterService),
                                                   nameof(delimiterService));

        // Act
        void action() => _ = new FileHeaderParser(delimiterService,
                                                  GetMock<IIndentProcessor>().Object,
                                                  GetMock<ILogger>().Object,
                                                  GetMock<IOptionParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateFileHeaderParserWithNullIndentProcessor_ShouldThrowException()
    {
        // Arrange
        IIndentProcessor indentProcessor = null!;
        string expected = GetNullDependencyMessage(nameof(FileHeaderParser),
                                                   nameof(IIndentProcessor),
                                                   nameof(indentProcessor));

        // Act
        void action() => _ = new FileHeaderParser(GetMock<IDelimiterService>().Object,
                                                  indentProcessor,
                                                  GetMock<ILogger>().Object,
                                                  GetMock<IOptionParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateFileHeaderParserWithNullLogger_ShouldThrowException()
    {
        // Arrange
        ILogger logger = null!;
        string expected = GetNullDependencyMessage(nameof(FileHeaderParser),
                                                   nameof(ILogger),
                                                   nameof(logger));

        // Act
        void action() => _ = new FileHeaderParser(GetMock<IDelimiterService>().Object,
                                                  GetMock<IIndentProcessor>().Object,
                                                  logger,
                                                  GetMock<IOptionParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateFileHeaderParserWithNullOptionParser_ShouldThrowException()
    {
        // Arrange
        IOptionParser optionParser = null!;
        string expected = GetNullDependencyMessage(nameof(FileHeaderParser),
                                                   nameof(IOptionParser),
                                                   nameof(optionParser));

        // Act
        void action() => _ = new FileHeaderParser(GetMock<IDelimiterService>().Object,
                                                  GetMock<IIndentProcessor>().Object,
                                                  GetMock<ILogger>().Object,
                                                  optionParser);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateFileHeaderParserWithValidDependencies_ShouldSucceed()
    {
        // Act
        FileHeaderParser actual = GetFileHeaderParser();

        // Assert
        actual
            .Should()
            .NotBeNull();
    }

    [Fact]
    public void Initialize_ShouldInitializeDelimiterServiceAndIndentProcessor()
    {
        // Arrange
        int tabSize = DefaultTabSize - 1;
        string tabSizeString = tabSize.ToString();
        string startDelimiter = "{{";
        string endDelimiter = "}}";
        char escapeCharacter = '!';
        string escapeCharacterString = escapeCharacter.ToString();
        FileHeaderOption tabSizeOption = (TabSizeOption, tabSizeString);
        FileHeaderOption startDelimiterOption = (StartDelimiterOption, startDelimiter);
        FileHeaderOption endDelimiterOption = (EndDelimiterOption, endDelimiter);
        FileHeaderOption delimiterEscapeOption = (DelimiterEscapeOption, escapeCharacterString);
        string fileHeader = SetupOptionParserGet(tabSizeOption,
                                                 startDelimiterOption,
                                                 endDelimiterOption,
                                                 delimiterEscapeOption);
        SetupOptionParserParse(TabSizeOption, tabSizeString, true);
        SetupOptionParserParse(StartDelimiterOption, startDelimiter, true);
        SetupOptionParserParse(EndDelimiterOption, endDelimiter, true);
        SetupOptionParserParse(DelimiterEscapeOption, escapeCharacterString, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.Initialize(startDelimiter, endDelimiter, escapeCharacter))
            .Verifiable(Times.Once);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(startDelimiter, endDelimiter, escapeCharacter))
            .Returns(true)
            .Verifiable(Times.Once);
        GetMock<IIndentProcessor>()
            .Setup(x => x.Initialize(tabSize))
            .Verifiable(Times.Once);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidTabSizeValue(tabSizeString, out tabSize))
            .Returns(true)
            .Verifiable(Times.Once);
        GetMock<IIndentProcessor>()
            .Setup(x => x.SetTabSize(tabSize))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();
        parser.Parse(fileHeader);

        // Act
        parser.Initialize();

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithDelimiterEscapeLongerThanOneCharacter_ShouldLogErrorMessage()
    {
        // Arrange
        string invalidValue = "xx";
        FileHeaderOption delimiterEscapeOption = (DelimiterEscapeOption, invalidValue);
        string fileHeaderText = SetupOptionParserGet(delimiterEscapeOption);
        string message1 = GetMessage(MsgDelimiterEscapeMustBeSingleCharacter);
        SetupOptionParserParse(DelimiterEscapeOption, invalidValue, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message1))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithInvalidDelimiterEscapeOption_ShouldLogErrorMessage()
    {
        // Arrange
        string invalidValue = "x";
        char delimiterEscape = invalidValue[0];
        FileHeaderOption delimiterEscapeOption = (DelimiterEscapeOption, invalidValue);
        string fileHeaderText = SetupOptionParserGet(delimiterEscapeOption);
        string message = GetMessage(MsgInvalidTokenDelimitersSpecifiedOnFileHeader);
        SetupOptionParserParse(DelimiterEscapeOption, invalidValue, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(DefaultTokenStartDelimiter, DefaultTokenEndDelimiter, delimiterEscape))
            .Returns(false)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithInvalidEndDelimiterOption_ShouldLogErrorMessage()
    {
        // Arrange
        string invalidValue = "x";
        FileHeaderOption endDelimiterOption = (EndDelimiterOption, invalidValue);
        string fileHeaderText = SetupOptionParserGet(endDelimiterOption);
        string message = GetMessage(MsgInvalidTokenDelimitersSpecifiedOnFileHeader);
        SetupOptionParserParse(EndDelimiterOption, invalidValue, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(DefaultTokenStartDelimiter, invalidValue, DefaultDelimiterEscapeCharacter))
            .Returns(false)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithInvalidOption_ShouldDoNothing()
    {
        // Arrange
        string optionName = "Invalid";
        string optionValue = "value";
        FileHeaderOption invalidOption = (optionName, optionValue);
        string fileHeaderText = SetupOptionParserGet(invalidOption);
        SetupOptionParserParse(optionName, optionValue);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithInvalidStartDelimiterOption_ShouldLogErrorMessage()
    {
        // Arrange
        string invalidValue = "x";
        FileHeaderOption startDelimiterOption = (StartDelimiterOption, invalidValue);
        string fileHeaderText = SetupOptionParserGet(startDelimiterOption);
        string message = GetMessage(MsgInvalidTokenDelimitersSpecifiedOnFileHeader);
        SetupOptionParserParse(StartDelimiterOption, invalidValue, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(invalidValue, DefaultTokenEndDelimiter, DefaultDelimiterEscapeCharacter))
            .Returns(false)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithInvalidTabSizeOption_ShouldLogErrorMessage()
    {
        // Arrange
        string invalidValue = "invalid";
        int intValue = It.IsAny<int>();
        FileHeaderOption tabSizeOption = (TabSizeOption, invalidValue);
        string fileHeaderText = SetupOptionParserGet(tabSizeOption);
        string message = GetMessage(MsgInvalidFileHeaderTabSizeOption, invalidValue, DefaultTabSize);
        SetupOptionParserParse(TabSizeOption, invalidValue, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidTabSizeValue(invalidValue, out intValue))
            .Returns(false)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithMultipleDelimiterEscapeOptions_ShouldUseTheFirstAndIgnoreRest()
    {
        // Arrange
        string value1 = "!";
        string value2 = "^";
        char delimiterEscape = value1[0];
        FileHeaderOption delimiterEscapeOption1 = (DelimiterEscapeOption, value1);
        FileHeaderOption delimiterEscapeOption2 = (DelimiterEscapeOption, value2);
        string fileHeaderText = SetupOptionParserGet(delimiterEscapeOption1, delimiterEscapeOption2);
        string message = GetMessage(MsgFoundDuplicateFileHeaderOption, DelimiterEscapeOption);
        SetupOptionParserParse(DelimiterEscapeOption, value1, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(DefaultTokenStartDelimiter, DefaultTokenEndDelimiter, delimiterEscape))
            .Returns(true)
            .Verifiable(Times.Once);
        SetupOptionParserParse(DelimiterEscapeOption, value2, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, message))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithMultipleEndDelimiterOptions_ShouldUseTheFirstAndIgnoreRest()
    {
        // Arrange
        string value1 = "=)";
        string value2 = ")]";
        FileHeaderOption endDelimiterOption1 = (EndDelimiterOption, value1);
        FileHeaderOption endDelimiterOption2 = (EndDelimiterOption, value2);
        string fileHeaderText = SetupOptionParserGet(endDelimiterOption1, endDelimiterOption2);
        string message = GetMessage(MsgFoundDuplicateFileHeaderOption, EndDelimiterOption);
        SetupOptionParserParse(EndDelimiterOption, value1, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(DefaultTokenStartDelimiter, value1, DefaultDelimiterEscapeCharacter))
            .Returns(true)
            .Verifiable(Times.Once);
        SetupOptionParserParse(EndDelimiterOption, value2, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, message))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithMultipleStartDelimiterOptions_ShouldUseTheFirstAndIgnoreRest()
    {
        // Arrange
        string value1 = "(=";
        string value2 = "[(";
        FileHeaderOption startDelimiterOption1 = (StartDelimiterOption, value1);
        FileHeaderOption startDelimiterOption2 = (StartDelimiterOption, value2);
        string fileHeaderText = SetupOptionParserGet(startDelimiterOption1, startDelimiterOption2);
        string message = GetMessage(MsgFoundDuplicateFileHeaderOption, StartDelimiterOption);
        SetupOptionParserParse(StartDelimiterOption, value1, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(value1, DefaultTokenEndDelimiter, DefaultDelimiterEscapeCharacter))
            .Returns(true)
            .Verifiable(Times.Once);
        SetupOptionParserParse(StartDelimiterOption, value2, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, message))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithMultipleTabSizeOptions_ShouldUseTheFirstAndIgnoreRest()
    {
        // Arrange
        int intValue1 = 3;
        int intValue2 = 5;
        string stringValue1 = intValue1.ToString();
        string stringValue2 = intValue2.ToString();
        FileHeaderOption tabSizeOption1 = (TabSizeOption, stringValue1);
        FileHeaderOption tabSizeOption2 = (TabSizeOption, stringValue2);
        string fileHeaderText = SetupOptionParserGet(tabSizeOption1, tabSizeOption2);
        string message = GetMessage(MsgFoundDuplicateFileHeaderOption, TabSizeOption);
        SetupOptionParserParse(TabSizeOption, stringValue1, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidTabSizeValue(stringValue1, out intValue1))
            .Returns(true)
            .Verifiable(Times.Once);
        GetMock<IIndentProcessor>()
            .Setup(x => x.SetTabSize(intValue1))
            .Verifiable(Times.Once);
        SetupOptionParserParse(TabSizeOption, stringValue2, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, message))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithNoOptionsSpecified_ShouldLogWarningMessage()
    {
        // Arrange
        string fileHeaderText = SetupOptionParserGet();
        string message = GetMessage(MsgFileHeaderHasNoOptions);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, message))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithValidDelimiterEscapeOption_ShouldSetDelimiterValues()
    {
        // Arrange
        string optionValue = "!";
        char delimiterEscape = optionValue[0];
        FileHeaderOption delimiterEscapeOption = (DelimiterEscapeOption, optionValue);
        string fileHeaderText = SetupOptionParserGet(delimiterEscapeOption);
        SetupOptionParserParse(DelimiterEscapeOption, optionValue, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(DefaultTokenStartDelimiter, DefaultTokenEndDelimiter, delimiterEscape))
            .Returns(true)
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithValidEndDelimiterOption_ShouldSetDelimiterValues()
    {
        // Arrange
        string endDelimiter = "=]";
        FileHeaderOption endDelimiterOption = (EndDelimiterOption, endDelimiter);
        string fileHeaderText = SetupOptionParserGet(endDelimiterOption);
        SetupOptionParserParse(EndDelimiterOption, endDelimiter, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(DefaultTokenStartDelimiter, endDelimiter, DefaultDelimiterEscapeCharacter))
            .Returns(true)
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithValidStartDelimiterOption_ShouldSetDelimiterValues()
    {
        // Arrange
        string startDelimiter = "[=";
        FileHeaderOption startDelimiterOption = (StartDelimiterOption, startDelimiter);
        string fileHeaderText = SetupOptionParserGet(startDelimiterOption);
        SetupOptionParserParse(StartDelimiterOption, startDelimiter, true);
        GetMock<IDelimiterService>()
            .Setup(x => x.SetTokenDelimiters(startDelimiter, DefaultTokenEndDelimiter, DefaultDelimiterEscapeCharacter))
            .Returns(true)
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseFileHeaderWithValidTabSizeOption_ShouldSetTabSize()
    {
        // Arrange
        int intValue = 2;
        string stringValue = intValue.ToString();
        FileHeaderOption tabSizeOption = (TabSizeOption, stringValue);
        string fileHeaderText = SetupOptionParserGet(tabSizeOption);
        SetupOptionParserParse(TabSizeOption, stringValue, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidTabSizeValue(stringValue, out intValue))
            .Returns(true)
            .Verifiable(Times.Once);
        GetMock<IIndentProcessor>()
            .Setup(x => x.SetTabSize(intValue))
            .Verifiable(Times.Once);
        FileHeaderParser parser = GetFileHeaderParser();

        // Act
        parser.Parse(fileHeaderText);

        // Assert
        VerifyMocks();
    }

    private FileHeaderParser GetFileHeaderParser()
        => new(GetMock<IDelimiterService>().Object,
               GetMock<IIndentProcessor>().Object,
               GetMock<ILogger>().Object,
               GetMock<IOptionParser>().Object);

    private string SetupOptionParserGet(params FileHeaderOption[] options)
    {
        StringBuilder textBuffer = new($"{FileHeaderCode} ", 100);
        List<string> optionStrings = [];

        foreach (FileHeaderOption option in options)
        {
            string optionString = $"{option.Name}={option.Value}";
            textBuffer.Append($"{optionString} ");
            optionStrings.Add(optionString);
        }

        string fileHeaderLine = textBuffer.ToString();
        GetMock<IOptionParser>()
            .Setup(x => x.GetOptionStrings(fileHeaderLine))
            .Returns([.. optionStrings])
            .Verifiable(Times.Once);

        return fileHeaderLine;
    }

    private void SetupOptionParserParse(string optionName, string optionValue, bool isValid = false)
    {
        string optionString = $"{optionName}={optionValue}";
        Option expected = new();

        if (isValid)
        {
            expected.Name = optionName;
            expected.Value = optionValue;
        }
        else
        {
            expected.Name = EmptyString;
            expected.Value = EmptyString;
        }

        GetMock<IOptionParser>()
            .Setup(x => x.Parse(optionString, IsValidFileHeaderOption, FileHeaderOptionGroup, null))
            .Returns(expected)
            .Verifiable(Times.Once);
    }
}