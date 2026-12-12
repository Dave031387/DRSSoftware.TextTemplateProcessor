using Moq.Language;

namespace DRSSoftware.TextTemplateProcessor.Parsers;

[ExcludeFromCodeCoverage]
public class TemplateParserTests : MoqUnitTestBase
{
    private const string CommentLine1 = $"{CommentCode} Comment Line 1";
    private const string CommentLine2 = $"{CommentCode} Comment Line 2";
    private const string CommentLine3 = $"{CommentCode} Comment Line 3";
    private const string FileHeader1 = $"{FileHeaderCode} File Header 1";
    private const string FileHeader2 = $"{FileHeaderCode} File Header 2";
    private const string FileName = "file name";
    private const string FilePath = "file path";
    private const string SegmentHeader1 = $"{SegmentHeaderCode} {SegmentName1}";
    private const string SegmentHeader2 = $"{SegmentHeaderCode} {SegmentName2}";
    private const string SegmentName1 = "Segment1";
    private const string SegmentName2 = "Segment2";
    private const string TextLine1 = $"{NormalIndentString}{RelativeRightIndentString}1 Text Line 1";
    private const string TextLine2 = $"{NoControlCode} Text Line 2";
    private const string TextLine3 = $"{OneTimeIndentString}{AbsoluteIndexString}4 Text Line 3";

    [Fact]
    public void CreateTemplateParserWithNullFileHeaderParser_ShouldThrowException()
    {
        // Arrange
        IFileHeaderParser fileHeaderParser = null!;
        string expected = GetNullDependencyMessage(nameof(TemplateParser), nameof(IFileHeaderParser), nameof(fileHeaderParser));

        // Act
        void action() => _ = new TemplateParser(fileHeaderParser,
                                                GetMock<ILocater>().Object,
                                                GetMock<ILogger>().Object,
                                                GetMock<ISegmentHeaderParser>().Object,
                                                GetMock<ISegmentManager>().Object,
                                                GetMock<ITemplateFileService>().Object,
                                                GetMock<ITextLineParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateTemplateParserWithNullLocater_ShouldThrowException()
    {
        // Arrange
        ILocater locater = null!;
        string expected = GetNullDependencyMessage(nameof(TemplateParser), nameof(ILocater), nameof(locater));

        // Act
        void action() => _ = new TemplateParser(GetMock<IFileHeaderParser>().Object,
                                                locater,
                                                GetMock<ILogger>().Object,
                                                GetMock<ISegmentHeaderParser>().Object,
                                                GetMock<ISegmentManager>().Object,
                                                GetMock<ITemplateFileService>().Object,
                                                GetMock<ITextLineParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateTemplateParserWithNullLogger_ShouldThrowException()
    {
        // Arrange
        ILogger logger = null!;
        string expected = GetNullDependencyMessage(nameof(TemplateParser), nameof(ILogger), nameof(logger));

        // Act
        void action() => _ = new TemplateParser(GetMock<IFileHeaderParser>().Object,
                                                GetMock<ILocater>().Object,
                                                logger,
                                                GetMock<ISegmentHeaderParser>().Object,
                                                GetMock<ISegmentManager>().Object,
                                                GetMock<ITemplateFileService>().Object,
                                                GetMock<ITextLineParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateTemplateParserWithNullSegmentHeaderParser_ShouldThrowException()
    {
        // Arrange
        ISegmentHeaderParser segmentHeaderParser = null!;
        string expected = GetNullDependencyMessage(nameof(TemplateParser), nameof(ISegmentHeaderParser), nameof(segmentHeaderParser));

        // Act
        void action() => _ = new TemplateParser(GetMock<IFileHeaderParser>().Object,
                                                GetMock<ILocater>().Object,
                                                GetMock<ILogger>().Object,
                                                segmentHeaderParser,
                                                GetMock<ISegmentManager>().Object,
                                                GetMock<ITemplateFileService>().Object,
                                                GetMock<ITextLineParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateTemplateParserWithNullSegmentManager_ShouldThrowException()
    {
        // Arrange
        ISegmentManager segmentManager = null!;
        string expected = GetNullDependencyMessage(nameof(TemplateParser), nameof(ISegmentManager), nameof(segmentManager));

        // Act
        void action() => _ = new TemplateParser(GetMock<IFileHeaderParser>().Object,
                                                GetMock<ILocater>().Object,
                                                GetMock<ILogger>().Object,
                                                GetMock<ISegmentHeaderParser>().Object,
                                                segmentManager,
                                                GetMock<ITemplateFileService>().Object,
                                                GetMock<ITextLineParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateTemplateParserWithNullTemplateFileService_ShouldThrowException()
    {
        // Arrange
        ITemplateFileService templateFileService = null!;
        string expected = GetNullDependencyMessage(nameof(TemplateParser), nameof(ITemplateFileService), nameof(templateFileService));

        // Act
        void action() => _ = new TemplateParser(GetMock<IFileHeaderParser>().Object,
                                                GetMock<ILocater>().Object,
                                                GetMock<ILogger>().Object,
                                                GetMock<ISegmentHeaderParser>().Object,
                                                GetMock<ISegmentManager>().Object,
                                                templateFileService,
                                                GetMock<ITextLineParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateTemplateParserWithNullTextLineParser_ShouldThrowException()
    {
        // Arrange
        ITextLineParser textLineParser = null!;
        string expected = GetNullDependencyMessage(nameof(TemplateParser), nameof(ITextLineParser), nameof(textLineParser));

        // Act
        void action() => _ = new TemplateParser(GetMock<IFileHeaderParser>().Object,
                                                GetMock<ILocater>().Object,
                                                GetMock<ILogger>().Object,
                                                GetMock<ISegmentHeaderParser>().Object,
                                                GetMock<ISegmentManager>().Object,
                                                GetMock<ITemplateFileService>().Object,
                                                textLineParser);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateTemplateParserWithValidDependencies_ShouldSucceedAndInitializeState()
    {
        // Act
        GetMock<IFileHeaderParser>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Once);
        GetMock<ILocater>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Once);
        GetMock<ISegmentManager>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Once);
        GetMock<ITemplateFileService>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Once);
        GetMock<ITextLineParser>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Once);
        TemplateParser parser = GetTemplateParser();

        // Assert
        parser
            .Should()
            .NotBeNull();
        VerifyMocks();
    }

    [Fact]
    public void Initialize_ShouldInitializeDependencies()
    {
        // Arrange
        SetupInitialize();
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Initialize();

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseTextLinesWhenSegmentHeaderIsInvalid_ShouldLogErrorMessage()
    {
        // Arrange
        List<string> templateLines = [SegmentHeader1, TextLine1, TextLine2];
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, false, EmptyString);
        SetupTextLineParse(TextLine1, SegmentName1, false);
        SetupTextLineParse(TextLine2, SegmentName1, false);
        SetupEndOfFileCheck(false, UnknownSegmentName, false);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenAllTemplateLinesAreValid_ShouldSucceed()
    {
        // Arrange
        List<string> templateLines = [CommentLine1, FileHeader1, CommentLine2, SegmentHeader1, TextLine1, TextLine2, SegmentHeader2, TextLine3, CommentLine3];
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupFileHeaderParse(FileHeader1);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, true, EmptyString);
        SetupTextLineParse(TextLine1, SegmentName1);
        SetupTextLineParse(TextLine2, SegmentName1);
        SetupEmptySegmentCheck(SegmentName1);
        SetupSegmentHeaderParse(SegmentName2, SegmentHeader2, true, SegmentName1);
        SetupTextLineParse(TextLine3, SegmentName2);
        SetupEndOfFileCheck(false, SegmentName2);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenDuplicateFileHeaderFound_ShouldLogErrorMessage()
    {
        // Arrange
        List<string> templateLines = [FileHeader1, SegmentHeader1, TextLine1, FileHeader2, TextLine2];
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupFileHeaderParse(FileHeader1);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, true, EmptyString);
        SetupTextLineParse(TextLine1, SegmentName1);
        SetupFileHeaderParse(FileHeader2, true);
        SetupTextLineParse(TextLine2, SegmentName1);
        SetupEndOfFileCheck(false, SegmentName1);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenExceptionIsThrownWhileReadingTemplateFile_ShouldLogErrorMessage()
    {
        // Arrange
        string message1 = "Template file service exception";
        string message2 = GetMessage(MsgUnexpectedExceptionWhileParsing, FilePath, message1);
        SetupParse1();
        GetMock<ITemplateFileService>()
            .Setup(x => x.ReadTemplateFile(It.IsAny<string>()))
            .Throws(new Exception(message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message2))
            .Verifiable(Times.Once);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenFirstSegmentIsEmpty_ShouldLogErrorMessage()
    {
        // Arrange
        List<string> templateLines = [SegmentHeader1, CommentLine1, SegmentHeader2, TextLine1];
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, true, EmptyString);
        SetupEmptySegmentCheck(SegmentName1, true);
        SetupSegmentHeaderParse(SegmentName2, SegmentHeader2, true, SegmentName1);
        SetupTextLineParse(TextLine1, SegmentName2);
        SetupEndOfFileCheck(false, SegmentName2);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenLastSegmentIsEmpty_ShouldLogErrorMessage()
    {
        // Arrange
        List<string> templateLines = [SegmentHeader1, TextLine1, SegmentHeader2, CommentLine1];
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, true, EmptyString);
        SetupTextLineParse(TextLine1, SegmentName1);
        SetupEmptySegmentCheck(SegmentName1);
        SetupSegmentHeaderParse(SegmentName2, SegmentHeader2, true, SegmentName1);
        SetupEndOfFileCheck(false, SegmentName2, true, true);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenSegmentHeaderComesBeforeFileHeader_ShouldLogErrorMessage()
    {
        // Arrange
        List<string> templateLines = [SegmentHeader1, FileHeader1, TextLine1];
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, true, EmptyString);
        SetupFileHeaderParse(FileHeader1, false, true);
        SetupTextLineParse(TextLine1, SegmentName1);
        SetupEndOfFileCheck(false, SegmentName1);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenSegmentHeaderMissingBeforeTextLines_ShouldLogErrorMessage()
    {
        // Arrange
        List<string> templateLines = [TextLine1, TextLine2];
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupTextLineParse(TextLine1, EmptyString);
        SetupTextLineParse(TextLine2, EmptyString);
        SetupEndOfFileCheck(true, EmptyString, false);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenTemplateFileIsEmpty_ShouldLogErrorMessage()
    {
        // Arrange
        string message1 = GetMessage(MsgTemplateFileIsEmpty, FileName);
        string message2 = GetMessage(MsgParsingCompletedSuccessfully, FileName);
        SetupParse1();
        SetupParse2();
        GetMock<ITemplateFileService>()
            .SetupGet(x => x.IsEmptyFile)
            .Returns(true)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message2))
            .Verifiable(Times.Once);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenTemplateLineContainsInvalidControlCode_ShouldLogErrorMessageAndSkipTextLines()
    {
        string templateLine = $"{SegmentHeaderCode[..2]} {SegmentName1}";
        List<string> templateLines = [templateLine, TextLine1, TextLine2];
        string message1 = GetMessage(MsgInvalidControlCode, templateLine);
        string message2 = GetMessage(MsgMissingSegmentHeaderForText);
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupEndOfFileCheck(true, EmptyString, false);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message2))
            .Verifiable(Times.Exactly(2));
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenTemplateLineHasNonBlankCharacterAfterControlCode_ShouldLogErrorMessage()
    {
        // Arrange
        string textLine = $"{NormalIndentString}{AbsoluteIndexString}2Xtext line";
        List<string> templateLines = [SegmentHeader1, textLine];
        string message = GetMessage(MsgFourthCharacterMustBeBlank, textLine, MinTemplateLineLength);
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, true, EmptyString, true);
        SetupEndOfFileCheck(false, SegmentName1, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenTemplateLineIsLessThanMinimumLength_ShouldLogErrorMessage()
    {
        // Arrange
        string textLine = NoControlCode;
        List<string> templateLines = [SegmentHeader1, textLine];
        string message = GetMessage(MsgFourthCharacterMustBeBlank, textLine, MinTemplateLineLength);
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, true, EmptyString);
        SetupEndOfFileCheck(false, SegmentName1, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenTextLineComesBeforeFileHeader_ShouldLogErrorMessage()
    {
        // Arrange
        List<string> templateLines = [TextLine1, FileHeader1, SegmentHeader1, TextLine2];
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupTextLineParse(TextLine1, EmptyString);
        SetupFileHeaderParse(FileHeader1, false, true);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, true, EmptyString);
        SetupTextLineParse(TextLine2, SegmentName1);
        SetupEndOfFileCheck(false, SegmentName1);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ParseWhenTextLineNotAddedToDictionary_ShouldLogErrorMessage()
    {
        // Arrange
        List<string> templateLines = [SegmentHeader1, TextLine1];
        SetupParse1();
        SetupParse2();
        SetupParse3();
        SetupTemplateFileServiceEnumerator(templateLines);
        SetupSegmentHeaderParse(SegmentName1, SegmentHeader1, true, EmptyString);
        SetupTextLineParse(TextLine1, SegmentName1, true, false);
        SetupEndOfFileCheck(false, SegmentName1, true);
        TemplateParser parser = GetTemplateParser();

        // Act
        parser.Parse(FilePath);

        // Assert
        VerifyMocks();
    }

    private TemplateParser GetTemplateParser() => new(GetMock<IFileHeaderParser>().Object,
                                                      GetMock<ILocater>().Object,
                                                      GetMock<ILogger>().Object,
                                                      GetMock<ISegmentHeaderParser>().Object,
                                                      GetMock<ISegmentManager>().Object,
                                                      GetMock<ITemplateFileService>().Object,
                                                      GetMock<ITextLineParser>().Object);

    private void SetupEmptySegmentCheck(string segmentName, bool segmentIsEmpty = false)
    {
        GetMock<ISegmentManager>()
            .Setup(x => x.IsEmptySegment(segmentName))
            .Returns(segmentIsEmpty)
            .Verifiable(Times.Once);

        if (segmentIsEmpty)
        {
            string message = GetMessage(MsgNoTextLinesFollowingSegmentHeader, segmentName);

            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Warning, message))
                .Verifiable(Times.Once);
        }
    }

    private void SetupEndOfFileCheck(bool noSegmentFound, string segmentName, bool isValidSegment = true, bool segmentIsEmpty = false)
    {
        if (noSegmentFound)
        {
            string message = GetMessage(MsgNoValidSegmentsFound);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Warning, message))
                .Verifiable(Times.Once);
        }
        else if (isValidSegment)
        {
            SetupEmptySegmentCheck(segmentName, segmentIsEmpty);
        }
    }

    private void SetupFileHeaderParse(string fileHeader, bool isDuplicateFileHeader = false, bool isOtherTemplateLineFound = false)
    {
        if (isDuplicateFileHeader)
        {
            string message = GetMessage(MsgMoreThanOneFileHeader);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Error, message))
                .Verifiable(Times.Once);
            return;
        }

        if (isOtherTemplateLineFound)
        {
            string message = GetMessage(MsgFileHeaderMustComeFirst);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Error, message))
                .Verifiable(Times.Once);
            return;
        }

        GetMock<IFileHeaderParser>()
            .Setup(x => x.Parse(fileHeader))
            .Verifiable(Times.AtLeastOnce);
    }

    private void SetupInitialize()
    {
        int expectedCount = 2;
        GetMock<IFileHeaderParser>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Exactly(expectedCount));
        GetMock<ILocater>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Exactly(expectedCount));
        GetMock<ISegmentManager>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Exactly(expectedCount));
        GetMock<ITemplateFileService>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Exactly(expectedCount));
        GetMock<ITextLineParser>()
            .Setup(x => x.Initialize())
            .Verifiable(Times.Exactly(expectedCount));
    }

    private void SetupParse1()
    {
        SetupInitialize();
        GetMock<ILocater>()
            .SetupSet(x => x.CurrentLocationName = TemplateFileLocationName)
            .Verifiable(Times.Once);
        GetMock<ILocater>()
            .SetupSet(x => x.LineNumber = 0)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.PushOperationType(OperationType.Parsing))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.PopOperationType())
            .Verifiable(Times.Once);
        GetMock<ILocater>()
            .Setup(x => x.Reset())
            .Verifiable(Times.Once);
    }

    private void SetupParse2()
    {
        string message = GetMessage(MsgStartingToParseFile, FileName);
        GetMock<ITemplateFileService>()
            .Setup(x => x.ReadTemplateFile(FilePath))
            .Verifiable(Times.Once);
        GetMock<ITemplateFileService>()
            .SetupGet(x => x.TemplateFileName)
            .Returns(FileName)
            .Verifiable(Times.AtLeastOnce);
        GetMock<ILocater>()
            .SetupSet(x => x.CurrentLocationName = FileName)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
    }

    private void SetupParse3()
    {
        string message = GetMessage(MsgParsingCompletedSuccessfully, FileName);
        GetMock<ITemplateFileService>()
            .SetupGet(x => x.IsEmptyFile)
            .Returns(false)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
    }

    private void SetupSegmentHeaderParse(string segmentName,
                                         string segmentHeader,
                                         bool isValid,
                                         string lastSegmentName,
                                         bool addToDictionary = true,
                                         bool lastSegmentIsEmpty = false)
    {
        string returnedSegmentName = isValid ? segmentName : UnknownSegmentName;
        ControlItem controlItem = new()
        {
            SegmentName = returnedSegmentName
        };

        if (lastSegmentIsEmpty)
        {
            SetupEmptySegmentCheck(lastSegmentName);
        }

        GetMock<ISegmentHeaderParser>()
            .Setup(x => x.Parse(segmentHeader))
            .Returns(controlItem)
            .Verifiable(Times.Once);

        if (isValid)
        {
            GetMock<ISegmentManager>()
                .Setup(x => x.AddControlItem(controlItem))
                .Returns(addToDictionary)
                .Verifiable(Times.Once);
        }
    }

    private void SetupTemplateFileServiceEnumerator(List<string> list)
    {
        GetMock<ITemplateFileService>()
            .Setup(x => x.GetEnumerator())
            .Returns(list.GetEnumerator())
            .Verifiable(Times.Once);

        ISetupSequentialResult<int> lineNumberSequence = GetMock<ILocater>().SetupSequence(x => x.LineNumber);

        for (int i = 0; i < list.Count; i++)
        {
            lineNumberSequence.Returns(i);
            GetMock<ILocater>()
                .SetupSet(x => x.LineNumber = i + 1)
                .Verifiable(Times.Once);
        }

        lineNumberSequence.Throws(new Exception($"Locater.LineNumber exceeded {list.Count - 1}"));
    }

    private void SetupTextLineParse(string text, string segmentName, bool isValidSegment = true, bool addToDictionary = true)
    {
        if (string.IsNullOrEmpty(segmentName))
        {
            string message = GetMessage(MsgMissingSegmentHeaderForText);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Error, message))
                .Verifiable(Times.AtLeastOnce);
            return;
        }

        if (!isValidSegment)
        {
            string message = GetMessage(MsgTextLineHasInvalidSegmentHeader);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Error, message))
                .Verifiable(Times.AtLeastOnce);
            return;
        }

        TextItem textItem = new(2, true, false, $"{DateTime.Now.Ticks:N0}");
        GetMock<ITextLineParser>()
            .Setup(x => x.Parse(text))
            .Returns(textItem)
            .Verifiable(Times.Once);
        GetMock<ISegmentManager>()
            .Setup(x => x.AddTextItem(segmentName, textItem))
            .Returns(addToDictionary)
            .Verifiable(Times.Once);

        if (!addToDictionary)
        {
            string message = GetMessage(MsgTextLineDiscardedDueToError);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Error, message))
                .Verifiable(Times.AtLeastOnce);
        }
    }
}