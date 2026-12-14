namespace DRSSoftware.TextTemplateProcessor.Services;

[ExcludeFromCodeCoverage]
public class SegmentGeneratorTests : MoqUnitTestBase
{
    private const string PadSegmentName = "padSegment";
    private const string SegmentName = "segment1";

    [Fact]
    public void CreateSegmentGeneratorWithNullGeneratedFileService_ShouldThrowException()
    {
        // Arrange
        IGeneratedFileService generatedFileService = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentGenerator), nameof(IGeneratedFileService), nameof(generatedFileService));

        // Act
        void action() => _ = new SegmentGenerator(generatedFileService,
                                                  GetMock<IIndentProcessor>().Object,
                                                  GetMock<ILocater>().Object,
                                                  GetMock<ILogger>().Object,
                                                  GetMock<ISegmentManager>().Object,
                                                  GetMock<ITokenTranslator>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentGeneratorWithNullIndentProcessor_ShouldThrowException()
    {
        // Arrange
        IIndentProcessor indentProcessor = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentGenerator), nameof(IIndentProcessor), nameof(indentProcessor));

        // Act
        void action() => _ = new SegmentGenerator(GetMock<IGeneratedFileService>().Object,
                                                  indentProcessor,
                                                  GetMock<ILocater>().Object,
                                                  GetMock<ILogger>().Object,
                                                  GetMock<ISegmentManager>().Object,
                                                  GetMock<ITokenTranslator>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentGeneratorWithNullLocater_ShouldThrowException()
    {
        // Arrange
        ILocater locater = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentGenerator), nameof(ILocater), nameof(locater));

        // Act
        void action() => _ = new SegmentGenerator(GetMock<IGeneratedFileService>().Object,
                                                  GetMock<IIndentProcessor>().Object,
                                                  locater,
                                                  GetMock<ILogger>().Object,
                                                  GetMock<ISegmentManager>().Object,
                                                  GetMock<ITokenTranslator>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentGeneratorWithNullLogger_ShouldThrowException()
    {
        // Arrange
        ILogger logger = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentGenerator), nameof(ILogger), nameof(logger));

        // Act
        void action() => _ = new SegmentGenerator(GetMock<IGeneratedFileService>().Object,
                                                  GetMock<IIndentProcessor>().Object,
                                                  GetMock<ILocater>().Object,
                                                  logger,
                                                  GetMock<ISegmentManager>().Object,
                                                  GetMock<ITokenTranslator>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentGeneratorWithNullSegmentManager_ShouldThrowException()
    {
        // Arrange
        ISegmentManager segmentManager = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentGenerator), nameof(ISegmentManager), nameof(segmentManager));

        // Act
        void action() => _ = new SegmentGenerator(GetMock<IGeneratedFileService>().Object,
                                                  GetMock<IIndentProcessor>().Object,
                                                  GetMock<ILocater>().Object,
                                                  GetMock<ILogger>().Object,
                                                  segmentManager,
                                                  GetMock<ITokenTranslator>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentGeneratorWithNullTokenTranslator_ShouldThrowException()
    {
        // Arrange
        ITokenTranslator tokenTranslator = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentGenerator), nameof(ITokenTranslator), nameof(tokenTranslator));

        // Act
        void action() => _ = new SegmentGenerator(GetMock<IGeneratedFileService>().Object,
                                                  GetMock<IIndentProcessor>().Object,
                                                  GetMock<ILocater>().Object,
                                                  GetMock<ILogger>().Object,
                                                  GetMock<ISegmentManager>().Object,
                                                  tokenTranslator);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentGeneratorWithValidDependencies_ShouldSucceed()
    {
        // Act
        SegmentGenerator generator = GetSegmentGenerator();

        // Assert
        generator
            .Should()
            .NotBeNull();
    }

    [Fact]
    public void GenerateSegmentWhenExceptionIsThrown_ShouldLogErrorMessage()
    {
        // Arrange
        string message1 = "Unknown exception thrown";
        Exception exception = new(message1);
        string message2 = GetMessage(MsgUnableToGenerateSegment, SegmentName, message1);
        SetupLogPushPop();
        SetupLocaterForSegment(SegmentName);
        GetMock<ISegmentManager>()
            .SetupGet(x => x.IsSegmentDictionaryEmpty)
            .Throws(exception);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message2))
            .Verifiable(Times.Once);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GenerateSegmentWhenNullControlItemIsReturned_ShouldLogErrorMessage()
    {
        // Arrange
        string message = GetMessage(MsgUnableToRetrieveControlItem, SegmentName, EmptyString);
        SetupLogPushPop();
        SetupLocaterForSegment(SegmentName);
        SetupSegmentCanBeGenerated(SegmentName, false, true, false);
        SetupGeneratingSegmentMessages(SegmentName, null, true);
        GetMock<ISegmentManager>()
            .Setup(x => x.GetControlItem(SegmentName))
            .Returns((ControlItem?)null)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GenerateSegmentWhenSegmentDictionaryIsEmpty_ShouldLogErrorMessage()
    {
        // Arrange
        SetupLogPushPop();
        SetupLocaterForSegment(SegmentName);
        SetupSegmentCanBeGenerated(SegmentName, true);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GenerateSegmentWhenSegmentHasNoTextLines_ShouldGenerateErrorMessage()
    {
        // Arrange
        SetupLogPushPop();
        SetupLocaterForSegment(SegmentName);
        SetupSegmentCanBeGenerated(SegmentName, false, true, true);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(Whitespace)]
    [InlineData(EmptyString)]
    public void GenerateSegmentWhenSegmentNameIsNullEmptyOrWhitespace_ShouldLogErrorMessage(string? segmentName)
    {
        // Arrange
        SetupLogPushPop();
        SetupLocaterForSegment(segmentName);
        SetupSegmentCanBeGenerated(segmentName);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(segmentName!);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GenerateSegmentWhenSegmentNameNotInDictionary_ShouldLogErrorMessage()
    {
        // Arrange
        SetupLogPushPop();
        SetupLocaterForSegment(SegmentName);
        SetupSegmentCanBeGenerated(SegmentName, false, false);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    private SegmentGenerator GetSegmentGenerator()
    {
        return new(GetMock<IGeneratedFileService>().Object,
                   GetMock<IIndentProcessor>().Object,
                   GetMock<ILocater>().Object,
                   GetMock<ILogger>().Object,
                   GetMock<ISegmentManager>().Object,
                   GetMock<ITokenTranslator>().Object);
    }

    private void SetupGeneratingSegmentMessages(string segmentName,
                                                string? padSegment = null,
                                                bool isSegmentTerminated = false,
                                                bool isPadSegmentTerminated = false)
    {
        string message1 = GetMessage(MsgGeneratingSegment, segmentName, EmptyString);
        string message2 = isSegmentTerminated
            ? GetMessage(MsgSegmentGenerationTerminated, segmentName, EmptyString)
            : GetMessage(MsgSegmentHasBeenGenerated, SegmentName, EmptyString);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message2))
            .Verifiable(Times.Once);

        if (padSegment is not null)
        {
            message1 = GetMessage(MsgGeneratingSegment, padSegment, PadLiteral);
            message2 = isPadSegmentTerminated
                ? GetMessage(MsgSegmentGenerationTerminated, padSegment, PadLiteral)
                : GetMessage(MsgSegmentHasBeenGenerated, padSegment, PadLiteral);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Information, message1))
                .Verifiable(Times.Once);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Information, message2))
                .Verifiable(Times.Once);
        }
    }

    private void SetupGenerator(ControlItem controlItem, TextItem[] textItems, Dictionary<string, string>? tokenNameValuePairs = null)
    {
        string segmentName = controlItem.SegmentName;
        GetMock<ISegmentManager>()
            .Setup(x => x.GetControlItem(segmentName))
            .Returns(controlItem)
            .Verifiable(Times.Once);
        GetMock<ISegmentManager>()
            .Setup(x => x.GetTextItems(segmentName))
            .Returns(textItems)
            .Verifiable(Times.Once);

        if (tokenNameValuePairs is not null)
        {
            GetMock<ITokenTranslator>()
                .Setup(x => x.LoadTokenValues(tokenNameValuePairs))
                .Verifiable(Times.Once);
        }

        if (controlItem.TabSize is not 0)
        {
            GetMock<IIndentProcessor>()
                .SetupGet(x => x.TabSize)
                .Returns(DefaultTabSize)
                .Verifiable(Times.AtLeastOnce);
        }
    }

    private void SetupLocaterForSegment(string? segmentName, string? padSegment = null)
    {
        Times callCount = padSegment is null ? Times.Once() : Times.Exactly(2);

        GetMock<ILocater>()
            .SetupSet(x => x.CurrentLocationName = segmentName ?? EmptyString)
            .Verifiable(Times.Once);
        GetMock<ILocater>()
            .SetupSet(x => x.LineNumber = 0)
            .Verifiable(callCount);

        if (padSegment is not null)
        {
            GetMock<ILocater>()
                .SetupSet(x => x.CurrentLocationName = padSegment)
                .Verifiable(Times.Once);
        }
    }

    private void SetupLogPushPop()
    {
        GetMock<ILogger>()
            .Setup(x => x.PushOperationType(OperationType.Generating))
            .Verifiable(Times.AtLeastOnce());
        GetMock<ILogger>()
            .Setup(x => x.PopOperationType())
            .Verifiable(Times.AtLeastOnce());
    }

    private void SetupSegmentCanBeGenerated(string? segmentName,
                                            bool isSegmentDictionaryEmpty = false,
                                            bool containsSegment = true,
                                            bool isEmptySegment = false,
                                            string? padSegment = null,
                                            bool isEmptyPadSegment = false)
    {
        string message = EmptyString;
        Times callCount = padSegment is null ? Times.Once() : Times.Exactly(2);

        if (string.IsNullOrWhiteSpace(segmentName))
        {
            message = GetMessage(MsgSegmentNameIsNullOrWhitespace);
            GetMock<ILocater>()
                .SetupSet(x => x.CurrentLocationName = InvalidName)
                .Verifiable(Times.Once);
        }
        else
        {
            GetMock<ISegmentManager>()
                .SetupGet(x => x.IsSegmentDictionaryEmpty)
                .Returns(isSegmentDictionaryEmpty)
                .Verifiable(callCount);

            if (isSegmentDictionaryEmpty)
            {
                message = GetMessage(MsgAttemptToGenerateSegmentBeforeItWasLoaded, segmentName);
            }
            else
            {
                GetMock<ISegmentManager>()
                    .Setup(x => x.ContainsSegment(segmentName))
                    .Returns(containsSegment)
                    .Verifiable(Times.Once);

                if (!containsSegment)
                {
                    message = GetMessage(MsgUnknownSegmentName, segmentName);
                }
                else
                {
                    GetMock<ISegmentManager>()
                        .Setup(x => x.IsEmptySegment(segmentName))
                        .Returns(isEmptySegment)
                        .Verifiable(Times.Once);

                    if (isEmptySegment)
                    {
                        message = GetMessage(MsgSegmentHasNoTextLines, segmentName, EmptyString);
                    }
                }
            }
        }

        if (!string.IsNullOrEmpty(message))
        {
            string segmentDisplayName = segmentName ?? EmptyString;

            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Error, message))
                .Verifiable(Times.Once);
            message = GetMessage(MsgSegmentGenerationTerminated, segmentDisplayName, EmptyString);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Information, message))
                .Verifiable(Times.Once);
        }
        else if (padSegment is not null)
        {
            GetMock<ISegmentManager>()
                .Setup(x => x.ContainsSegment(padSegment))
                .Returns(true)
                .Verifiable(Times.Once);
            GetMock<ISegmentManager>()
                .Setup(x => x.IsEmptySegment(padSegment))
                .Returns(isEmptyPadSegment)
                .Verifiable(Times.Once);

            if (isEmptyPadSegment)
            {
                message = GetMessage(MsgSegmentHasNoTextLines, padSegment, PadLiteral);
                GetMock<ILogger>()
                    .Setup(x => x.Log(LogSeverity.Error, message))
                    .Verifiable(Times.Once);
                message = GetMessage(MsgSegmentGenerationTerminated, padSegment, PadLiteral);
                GetMock<ILogger>()
                    .Setup(x => x.Log(LogSeverity.Information, message))
                    .Verifiable(Times.Once);
            }
        }
    }
}