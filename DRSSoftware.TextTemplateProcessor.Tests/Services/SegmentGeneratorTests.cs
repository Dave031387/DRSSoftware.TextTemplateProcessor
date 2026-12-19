using Moq.Language;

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
    public void GeneratePadSegmentWhenExceptionIsThrown_ShouldLogErrorMessage()
    {
        // Arrange
        int tabSize = DefaultTabSize + 2;
        ControlItem segmentControlItem = new(SegmentName, 0, 0, PadSegmentName)
        {
            IsFirstTime = false
        };
        ControlItem padControlItem = new(PadSegmentName, tabSize, 0, EmptyString);
        TextItem[] segmentTextItems = GenerateTextItems(SegmentName, 2);
        TextItem[] padTextItems = GenerateTextItems(PadSegmentName, 1);
        string message1 = "Exception thrown while generating pad segment.";
        Exception exception = new(message1);
        string message2 = GetMessage(MsgExceptionThrownWhenGeneratingSegment, PadSegmentName, PadLiteral, message1);
        A_SetupLogPushPop();
        B_SetupLocaterForSegment(true);
        C_SetupSegmentCanBeGenerated(SegmentName, false, true, false, PadSegmentName);
        D_SetupGeneratingSegmentMessages(false, true, true);
        E_SetupGenerator(segmentControlItem, segmentTextItems);
        GetMock<ISegmentManager>()
            .Setup(x => x.GetControlItem(PadSegmentName))
            .Returns(padControlItem)
            .Verifiable(Times.Once);
        GetMock<ISegmentManager>()
            .Setup(x => x.GetTextItems(PadSegmentName))
            .Returns(padTextItems)
            .Verifiable(Times.Once);
        GetMock<IIndentProcessor>()
            .Setup(x => x.PushTabSize(tabSize))
            .Throws(exception)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message2))
            .Verifiable(Times.Once);
        F_SetupGenerateTextLines(segmentControlItem, segmentTextItems);
        G_SetupGeneratePadSegment();
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GeneratePadSegmentWhenIsFirstTime_ShouldIgnorePadSegment()
    {
        // Arrange
        ControlItem segmentControlItem = new(SegmentName, 0, 0, PadSegmentName);
        TextItem[] segmentTextItems = GenerateTextItems(SegmentName, 2);
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName, false, true, false);
        D_SetupGeneratingSegmentMessages();
        E_SetupGenerator(segmentControlItem, segmentTextItems);
        F_SetupGenerateTextLines(segmentControlItem, segmentTextItems);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GeneratePadSegmentWhenNotFirstTime_ShouldGeneratePadSegment()
    {
        // Arrange
        ControlItem segmentControlItem = new(SegmentName, 0, 0, PadSegmentName)
        {
            IsFirstTime = false
        };
        ControlItem padControlItem = new(PadSegmentName, 0, 0, EmptyString);
        TextItem[] segmentTextItems = GenerateTextItems(SegmentName, 2);
        TextItem[] padTextItems = GenerateTextItems(PadSegmentName, 1);
        A_SetupLogPushPop();
        B_SetupLocaterForSegment(true);
        C_SetupSegmentCanBeGenerated(SegmentName, false, true, false, PadSegmentName);
        D_SetupGeneratingSegmentMessages(false, true);
        E_SetupGenerator(segmentControlItem, segmentTextItems, null, padControlItem, padTextItems);
        F_SetupGenerateTextLines(segmentControlItem, segmentTextItems, padControlItem, padTextItems);
        G_SetupGeneratePadSegment();
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GenerateSegmentForFirstTime_ShouldGenerateUsingFirstTimeIndent()
    {
        // Arrange
        ControlItem controlItem = new(SegmentName, 0, 4, EmptyString);
        TextItem[] textItems = GenerateTextItems(SegmentName, 3);
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName);
        D_SetupGeneratingSegmentMessages();
        E_SetupGenerator(controlItem, textItems);
        F_SetupGenerateTextLines(controlItem, textItems);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        controlItem.IsFirstTime
            .Should()
            .BeFalse();
        VerifyMocks();
    }

    [Fact]
    public void GenerateSegmentForSecondTime_ShouldGenerateWithoutFirstTimeIndent()
    {
        // Arrange
        ControlItem controlItem = new(SegmentName, 0, 4, EmptyString)
        {
            IsFirstTime = false
        };
        TextItem[] textItems = GenerateTextItems(SegmentName, 2);
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName);
        D_SetupGeneratingSegmentMessages();
        E_SetupGenerator(controlItem, textItems);
        F_SetupGenerateTextLines(controlItem, textItems);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GenerateSegmentWhenExceptionIsThrownWhileDeterminingIfSegmentCanBeGenerated_ShouldLogErrorMessage()
    {
        // Arrange
        string message1 = "Unknown exception thrown";
        Exception exception = new(message1);
        string message2 = GetMessage(MsgUnableToGenerateSegment, SegmentName, message1);
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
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
    public void GenerateSegmentWhenExceptionIsThrownWhileGeneratingTextLines_ShouldLogErrorMessage()
    {
        // Arrange
        ControlItem controlItem = new(SegmentName, 0, 0, EmptyString);
        TextItem[] textItems = GenerateTextItems(SegmentName, 1);
        string message1 = "Exception message";
        string message2 = GetMessage(MsgExceptionThrownWhenGeneratingSegment, SegmentName, EmptyString, message1);
        Exception exception = new(message1);
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName);
        D_SetupGeneratingSegmentMessages(true);
        E_SetupGenerator(controlItem, textItems);
        GetMock<ILocater>()
            .SetupGet(x => x.LineNumber)
            .Returns(0)
            .Verifiable(Times.Once);
        GetMock<ILocater>()
            .SetupSet(x => x.LineNumber = 1)
            .Verifiable(Times.Once);
        GetMock<IIndentProcessor>()
            .Setup(x => x.GetFirstTimeIndent(0, textItems[0]))
            .Throws(exception)
            .Verifiable(Times.Once);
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
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName);
        D_SetupGeneratingSegmentMessages(true);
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
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName, true);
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
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName, false, true, true);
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
        A_SetupLogPushPop();
        C_SetupSegmentCanBeGenerated(segmentName);
        GetMock<ILocater>()
            .SetupSet(x => x.CurrentLocationName = segmentName ?? EmptyString)
            .Verifiable(Times.Once);
        GetMock<ILocater>()
            .SetupSet(x => x.LineNumber = 0)
            .Verifiable(Times.Once);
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
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName, false, false);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GenerateSegmentWithTabSize_ShouldSetTabSizeAndGenerateSegment()
    {
        // Arrange
        ControlItem controlItem = new(SegmentName, DefaultTabSize + 1, 0, EmptyString);
        TextItem[] textItems = GenerateTextItems(SegmentName, 3);
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName);
        D_SetupGeneratingSegmentMessages();
        E_SetupGenerator(controlItem, textItems);
        F_SetupGenerateTextLines(controlItem, textItems);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void GenerateSegmentWithTokenValues_ShouldSaveTokenValuesAndGenerateSegment()
    {
        // Arrange
        ControlItem controlItem = new(SegmentName, 0, 0, EmptyString);
        TextItem[] textItems = GenerateTextItems(SegmentName, 3);
        Dictionary<string, string> tokenValues = new()
        {
            { "token1", "value1" }
        };
        A_SetupLogPushPop();
        B_SetupLocaterForSegment();
        C_SetupSegmentCanBeGenerated(SegmentName);
        D_SetupGeneratingSegmentMessages();
        E_SetupGenerator(controlItem, textItems, tokenValues);
        F_SetupGenerateTextLines(controlItem, textItems);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Generate(SegmentName, tokenValues);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ResetAllSegments_ShouldResetAllSegments()
    {
        // Arrange
        GetMock<ISegmentManager>()
            .Setup(x => x.ResetAllSegments())
            .Verifiable(Times.Once);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Reset();

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ResetSegment_ShouldResetTheSegment()
    {
        // Arrange
        GetMock<ISegmentManager>()
            .Setup(x => x.ResetSegment(SegmentName))
            .Verifiable(Times.Once);
        SegmentGenerator generator = GetSegmentGenerator();

        // Act
        generator.Reset(SegmentName);

        // Assert
        VerifyMocks();
    }

    /// <summary>
    /// Automatically generates an array of <see cref="TextItem"/> objects representing the text
    /// lines for the given segment name.
    /// </summary>
    /// <param name="segmentName">
    /// The segment name for which we're generating text lines.
    /// </param>
    /// <param name="count">
    /// The number of <see cref="TextItem"/> objects to generate.
    /// </param>
    /// <returns>
    /// An array containing the specified number of <see cref="TextItem"/> objects.
    /// </returns>
    private static TextItem[] GenerateTextItems(string segmentName, int count)
    {
        TextItem[] items = new TextItem[count];

        for (int i = 0; i < count; i++)
        {
            items[i] = new(i, true, false, $"{segmentName} line {i}");
        }

        return items;
    }

    /// <summary>
    /// Configures the mock objects involved in saving/restoring the logging operation type
    /// before/after a segment is generated.
    /// </summary>
    private void A_SetupLogPushPop()
    {
        GetMock<ILogger>()
            .Setup(x => x.PushOperationType(OperationType.Generating))
            .Verifiable(Times.AtLeastOnce());
        GetMock<ILogger>()
            .Setup(x => x.PopOperationType())
            .Verifiable(Times.AtLeastOnce());
    }

    /// <summary>
    /// Configures the <see cref="ILocater"/> object for the segment and optional pad segment that
    /// are to be generated.
    /// </summary>
    /// <param name="hasPadSegment">
    /// A value indicating whether or not the pad segment is to be included in the configuration.
    /// </param>
    private void B_SetupLocaterForSegment(bool hasPadSegment = false)
    {
        Times currentLocationCallCount = hasPadSegment ? Times.Exactly(2) : Times.Once();
        Times lineNumberCallCount = hasPadSegment ? Times.Exactly(3) : Times.Once();

        GetMock<ILocater>()
            .SetupSet(x => x.CurrentLocationName = SegmentName)
            .Verifiable(currentLocationCallCount);
        GetMock<ILocater>()
            .SetupSet(x => x.LineNumber = 0)
            .Verifiable(lineNumberCallCount);

        if (hasPadSegment)
        {
            GetMock<ILocater>()
                .SetupSet(x => x.CurrentLocationName = PadSegmentName)
                .Verifiable(Times.Once);
        }
    }

    /// <summary>
    /// Configures the mock objects that are involved in determining whether or not the segment and
    /// optional pad segment are valid and can be generated.
    /// </summary>
    /// <param name="segmentName">
    /// The name of the segment to be generated.
    /// </param>
    /// <param name="isSegmentDictionaryEmpty">
    /// A value indicating whether or not the segment dictionary is empty.
    /// </param>
    /// <param name="containsSegment">
    /// A value indicating whether or not the given segment name appears in the segment dictionary.
    /// </param>
    /// <param name="isEmptySegment">
    /// A value indicating whether the given segment is empty (i.e, doesn't have any text lines).
    /// </param>
    /// <param name="padSegment">
    /// The name of the pad segment, if any, belonging to the given segment name.
    /// </param>
    /// <param name="isEmptyPadSegment">
    /// A value indicating whether the pad segment is empty (i.e, doesn't have any text lines).
    /// </param>
    private void C_SetupSegmentCanBeGenerated(string? segmentName,
                                              bool isSegmentDictionaryEmpty = false,
                                              bool containsSegment = true,
                                              bool isEmptySegment = false,
                                              string? padSegment = null,
                                              bool isEmptyPadSegment = false)
    {
        string aMessage = EmptyString;
        Times callCount = padSegment is null ? Times.Once() : Times.Exactly(2);

        if (string.IsNullOrWhiteSpace(segmentName))
        {
            aMessage = GetMessage(MsgSegmentNameIsNullOrWhitespace);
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
                aMessage = GetMessage(MsgAttemptToGenerateSegmentBeforeItWasLoaded, segmentName);
            }
            else
            {
                GetMock<ISegmentManager>()
                    .Setup(x => x.ContainsSegment(segmentName))
                    .Returns(containsSegment)
                    .Verifiable(Times.Once);

                if (containsSegment)
                {
                    GetMock<ISegmentManager>()
                        .Setup(x => x.IsEmptySegment(segmentName))
                        .Returns(isEmptySegment)
                        .Verifiable(Times.Once);

                    if (isEmptySegment)
                    {
                        aMessage = GetMessage(MsgSegmentHasNoTextLines, segmentName, EmptyString);
                    }
                }
                else
                {
                    aMessage = GetMessage(MsgUnknownSegmentName, segmentName);
                }
            }
        }

        if (string.IsNullOrEmpty(aMessage))
        {
            if (padSegment is not null)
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
                    aMessage = GetMessage(MsgSegmentHasNoTextLines, padSegment, PadLiteral);
                    GetMock<ILogger>()
                        .Setup(x => x.Log(LogSeverity.Error, aMessage))
                        .Verifiable(Times.Once);
                    aMessage = GetMessage(MsgSegmentGenerationTerminated, padSegment, PadLiteral);
                    GetMock<ILogger>()
                        .Setup(x => x.Log(LogSeverity.Information, aMessage))
                        .Verifiable(Times.Once);
                }
            }
        }
        else
        {
            string segmentDisplayName = segmentName ?? EmptyString;

            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Error, aMessage))
                .Verifiable(Times.Once);
        }
    }

    /// <summary>
    /// Configures the mock objects that are involved in logging the segment generation start, end,
    /// and/or termination messages.
    /// </summary>
    /// <param name="isSegmentTerminated">
    /// A value indicating whether or not processing of the segment will be terminated.
    /// </param>
    /// <param name="hasPadSegment">
    /// A value indicating whether or not the main segment defines a pad segment.
    /// </param>
    /// <param name="isPadSegmentTerminated">
    /// A value indicating whether or not processing of the pad segment will be terminated.
    /// </param>
    private void D_SetupGeneratingSegmentMessages(bool isSegmentTerminated = false,
                                                  bool hasPadSegment = false,
                                                  bool isPadSegmentTerminated = false)
    {
        string bMessage1 = GetMessage(MsgGeneratingSegment, SegmentName, EmptyString);
        string bMessage2 = isSegmentTerminated
            ? GetMessage(MsgSegmentGenerationTerminated, SegmentName, EmptyString)
            : GetMessage(MsgSegmentHasBeenGenerated, SegmentName, EmptyString);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, bMessage1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, bMessage2))
            .Verifiable(Times.Once);

        if (hasPadSegment)
        {
            bMessage1 = GetMessage(MsgGeneratingSegment, PadSegmentName, PadLiteral);
            bMessage2 = isPadSegmentTerminated
                ? GetMessage(MsgSegmentGenerationTerminated, PadSegmentName, PadLiteral)
                : GetMessage(MsgSegmentHasBeenGenerated, PadSegmentName, PadLiteral);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Information, bMessage1))
                .Verifiable(Times.Once);
            GetMock<ILogger>()
                .Setup(x => x.Log(LogSeverity.Information, bMessage2))
                .Verifiable(Times.Once);
        }
    }

    /// <summary>
    /// Configures the mock objects that are involved in retrieving the <see cref="ControlItem"/>
    /// object and <see cref="TextItem"/> objects pertaining to the segment that is to be generated,
    /// as well as the mock objects involved in loading token values and setting the tab size if necessary.
    /// </summary>
    /// <param name="segmentControlItem">
    /// The <see cref="ControlItem"/> object that will be returned for the segment being generated.
    /// </param>
    /// <param name="segmentTextItems">
    /// The array of <see cref="TextItem"/> objects that will be returned for the segment being generated.
    /// </param>
    /// <param name="tokenNameValuePairs">
    /// An optional dictionary of token name/value pairs that are to be loaded before generating the segment.
    /// </param>
    /// <param name="padControlItem">
    /// The <see cref="ControlItem"/> object that will be returned for the pad segment being
    /// generated. Or <see langword="null"/> if no pad segment is to be generated.
    /// </param>
    /// <param name="padTextItems">
    /// The array of <see cref="TextItem"/> objects that will be returned for the pad segment being
    /// generated. Or <see langword="null"/> if no pad segment is to be generated.
    /// </param>
    private void E_SetupGenerator(ControlItem segmentControlItem,
                                  TextItem[] segmentTextItems,
                                  Dictionary<string, string>? tokenNameValuePairs = null,
                                  ControlItem? padControlItem = null,
                                  TextItem[]? padTextItems = null)
    {
        E1_SetupGenerator(segmentControlItem, segmentTextItems);

        if (padControlItem is not null && padTextItems is not null)
        {
            E1_SetupGenerator(padControlItem, padTextItems);
        }

        if (tokenNameValuePairs is not null)
        {
            GetMock<ITokenTranslator>()
                .Setup(x => x.LoadTokenValues(tokenNameValuePairs))
                .Verifiable(Times.Once);
        }

        int segmentTabSize = segmentControlItem.TabSize;
        int padTabSize = padControlItem is null ? -1 : padControlItem.TabSize;

        if (segmentTabSize > 0)
        {
            if (padTabSize == segmentTabSize)
            {
                GetMock<IIndentProcessor>()
                    .Setup(x => x.PushTabSize(segmentTabSize))
                    .Verifiable(Times.Exactly(2));
            }
            else
            {
                GetMock<IIndentProcessor>()
                    .Setup(x => x.PushTabSize(segmentTabSize))
                    .Verifiable(Times.Once);

                if (padTabSize > 0)
                {
                    GetMock<IIndentProcessor>()
                        .Setup(x => x.PushTabSize(padTabSize))
                        .Verifiable(Times.Once);
                }
            }
        }
        else if (padTabSize > 0)
        {
            GetMock<IIndentProcessor>()
                .Setup(x => x.PushTabSize(padTabSize))
                .Verifiable(Times.Once);
        }

        Times callCount = segmentTabSize > 0
            ? padTabSize > 0
                ? Times.Exactly(2)
                : Times.Once()
            : padTabSize > 0
                ? Times.Once()
                : Times.Never();

        GetMock<IIndentProcessor>()
            .Setup(x => x.PopTabSize())
            .Verifiable(callCount);
    }

    /// <summary>
    /// Configures the mock objects that are involved in retrieving the <see cref="ControlItem"/>
    /// object and <see cref="TextItem"/> objects pertaining to the segment that is to be generated.
    /// </summary>
    /// <param name="controlItem">
    /// The <see cref="ControlItem"/> object that will be returned for the segment being generated.
    /// </param>
    /// <param name="textItems">
    /// The array of <see cref="TextItem"/> objects that will be returned for the segment being generated.
    /// </param>
    private void E1_SetupGenerator(ControlItem controlItem, TextItem[] textItems)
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
    }

    /// <summary>
    /// Configures the mock objects that are involved in generating the text lines for a segment and
    /// optional pad segment.
    /// </summary>
    /// <param name="segmentControlItem">
    /// The control item of the segment that is being generated.
    /// </param>
    /// <param name="segmentTextItems">
    /// An array containing the text lines belonging to the segment that is being generated.
    /// </param>
    /// <param name="padControlItem">
    /// The control item of the pad segment that is being generated. Set to <see langword="null"/>
    /// if no pad segment is to be generated.
    /// </param>
    /// <param name="padTextItems">
    /// An array containing the text lines belonging to the pad segment that is being generated. Set
    /// to <see langword="null"/> if no pad segment is to be generated.
    /// </param>
    private void F_SetupGenerateTextLines(ControlItem segmentControlItem, TextItem[] segmentTextItems, ControlItem? padControlItem = null, TextItem[]? padTextItems = null)
    {
        ISetupSequentialResult<int> lineNumberGetter = GetMock<ILocater>()
            .SetupSequence(i => i.LineNumber);

        if (padControlItem is not null && padTextItems is not null)
        {
            F1_SetupGenerateTextLines(lineNumberGetter, padControlItem, padTextItems);
        }

        F1_SetupGenerateTextLines(lineNumberGetter, segmentControlItem, segmentTextItems);

        int segmentLineCount = segmentTextItems.Length;
        int padLineCount = padTextItems is null
            ? 0
            : padTextItems.Length;
        int maxLineNumber = int.Max(segmentLineCount, padLineCount);

        for (int i = 0; i < maxLineNumber; i++)
        {
            int nextLineNumber = i + 1;

            Times callCount = i < segmentLineCount
                ? i < padLineCount
                    ? Times.Exactly(2)
                    : Times.Once()
                : i < padLineCount
                    ? Times.Once()
                    : Times.Never();

            GetMock<ILocater>()
                .SetupSet(x => x.LineNumber = nextLineNumber)
                .Verifiable(callCount);
        }

        lineNumberGetter.Throws(new Exception("Line number getter called too many times."));
    }

    /// <summary>
    /// Configures the mock objects that are involved in generating the text lines for a specific segment.
    /// </summary>
    /// <param name="lineNumberGetter">
    /// The Moq SetupSequence object that is being configured for the LineNumber property of the
    /// mock <see cref="ILocater"/> object.
    /// </param>
    /// <param name="controlItem">
    /// The control item of the segment that is being generated.
    /// </param>
    /// <param name="textItems">
    /// An array containing the text lines belonging to the segment that is being generated.
    /// </param>
    private void F1_SetupGenerateTextLines(ISetupSequentialResult<int> lineNumberGetter, ControlItem controlItem, TextItem[] textItems)
    {
        for (int i = 0; i < textItems.Length; i++)
        {
            int nextLineNumber = i + 1;

            lineNumberGetter.Returns(i);

            if (i is 0 && controlItem.IsFirstTime is true)
            {
                GetMock<IIndentProcessor>()
                    .Setup(x => x.GetFirstTimeIndent(controlItem.FirstTimeIndent, textItems[i]))
                    .Returns(i)
                    .Verifiable(Times.Once);
            }
            else
            {
                GetMock<IIndentProcessor>()
                    .Setup(x => x.GetIndent(textItems[i]))
                    .Returns(i)
                    .Verifiable(Times.Once);
            }

            string pad = new(' ', i);
            string translatedText = $"Generated {textItems[i]}";
            string generatedText = $"{pad}{translatedText}";

            GetMock<ITokenTranslator>()
                .Setup(x => x.ReplaceTokens(textItems[i].Text))
                .Returns(translatedText)
                .Verifiable(Times.Once);
            GetMock<IGeneratedFileService>()
                .Setup(x => x.AddText(generatedText))
                .Verifiable(Times.Once);
        }
    }

    /// <summary>
    /// Configures the mock objects that are always called when a pad segment is to be generated.
    /// </summary>
    private void G_SetupGeneratePadSegment()
    {
        GetMock<IIndentProcessor>()
            .Setup(x => x.SaveCurrentState())
            .Verifiable(Times.Once);
        GetMock<IIndentProcessor>()
            .Setup(x => x.RestoreCurrentState())
            .Verifiable(Times.Once);
    }

    /// <summary>
    /// Gets a new <see cref="SegmentGenerator"/> object with all of it's constructor dependencies
    /// automatically filled in with mock objects.
    /// </summary>
    /// <returns>
    /// A new <see cref="SegmentGenerator"/> object to be used in unit testing.
    /// </returns>
    private SegmentGenerator GetSegmentGenerator()
    {
        return new(GetMock<IGeneratedFileService>().Object,
                   GetMock<IIndentProcessor>().Object,
                   GetMock<ILocater>().Object,
                   GetMock<ILogger>().Object,
                   GetMock<ISegmentManager>().Object,
                   GetMock<ITokenTranslator>().Object);
    }
}