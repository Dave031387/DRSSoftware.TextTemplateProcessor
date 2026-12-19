namespace DRSSoftware.TextTemplateProcessor.Services;

[ExcludeFromCodeCoverage]
public class IndentProcessorTests : MoqUnitTestBase
{
    private const string SegmentName = "Segment1";

    [Fact]
    public void CreateIndentProcessorWithNullLocater_ShouldThrowException()
    {
        // Arrange
        ILocater locater = null!;
        string expected = GetNullDependencyMessage(nameof(IndentProcessor), nameof(ILocater), nameof(locater));

        // Act
        void action() => _ = new IndentProcessor(locater, GetMock<ILogger>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateIndentProcessorWithNullLogger_ShouldThrowException()
    {
        // Arrange
        ILogger logger = null!;
        string expected = GetNullDependencyMessage(nameof(IndentProcessor), nameof(ILogger), nameof(logger));

        // Act
        void action() => _ = new IndentProcessor(GetMock<ILocater>().Object, logger);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateIndentProcessorWithValidDependencies_ShouldSucceedAndInitializeProperties()
    {
        // Act
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Assert
        indentProcessor
            .Should()
            .NotBeNull();
        indentProcessor.CurrentIndent
            .Should()
            .Be(0);
        indentProcessor.TabSize
            .Should()
            .Be(DefaultTabSize);
    }

    // Case 01 / firstTimeOffset = 0 / isRelative = true / indent < 0 / calculated value < 0 /
    // isOneTime = true
    [Fact]
    public void GetFirstTimeIndent_Case01()
    {
        int firstTimeOffset = 0;
        int initialIndent = 1;
        int textIndent = -2;
        bool isRelative = true;
        bool isOneTime = true;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = DefaultTabSize;
        string expectedMessage = GetMessage(MsgLeftIndentHasBeenTruncated,
                                            SegmentName);

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue,
                                expectedMessage);
    }

    // Case 02 / firstTimeOffset = 0 / isRelative = true / indent < 0 / calculated value < 0 /
    // isOneTime = false
    [Fact]
    public void GetFirstTimeIndent_Case02()
    {
        int firstTimeOffset = 0;
        int initialIndent = 1;
        int textIndent = -2;
        bool isRelative = true;
        bool isOneTime = false;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = expectedReturnValue;
        string expectedMessage = GetMessage(MsgLeftIndentHasBeenTruncated,
                                            SegmentName);

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue,
                                expectedMessage);
    }

    // Case 03 / firstTimeOffset = 0 / isRelative = true / indent < 0 / calculated value = 0 /
    // isOneTime = true
    [Fact]
    public void GetFirstTimeIndent_Case03()
    {
        int firstTimeOffset = 0;
        int initialIndent = 1;
        int textIndent = -1;
        bool isRelative = true;
        bool isOneTime = true;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = DefaultTabSize;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 04 / firstTimeOffset = 0 / isRelative = true / indent < 0 / calculated value = 0 /
    // isOneTime = false
    [Fact]
    public void GetFirstTimeIndent_Case04()
    {
        int firstTimeOffset = 0;
        int initialIndent = 1;
        int textIndent = -1;
        bool isRelative = true;
        bool isOneTime = false;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = expectedReturnValue;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 05 / firstTimeOffset = 0 / isRelative = true / indent < 0 / calculated value > 0 /
    // isOneTime = true
    [Fact]
    public void GetFirstTimeIndent_Case05()
    {
        int firstTimeOffset = 0;
        int initialIndent = 2;
        int textIndent = -1;
        bool isRelative = true;
        bool isOneTime = true;
        int expectedReturnValue = DefaultTabSize;
        int expectedCurrentIndent = initialIndent * DefaultTabSize;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 06 / firstTimeOffset = 0 / isRelative = true / indent < 0 / calculated value > 0 /
    // isOneTime = false
    [Fact]
    public void GetFirstTimeIndent_Case06()
    {
        int firstTimeOffset = 0;
        int initialIndent = 2;
        int textIndent = -1;
        bool isRelative = true;
        bool isOneTime = false;
        int expectedReturnValue = DefaultTabSize;
        int expectedCurrentIndent = expectedReturnValue;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 07 / firstTimeOffset = 0 / isRelative = true / indent = 0 / calculated value n/a /
    // isOneTime = n/a
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GetFirstTimeIndent_Case07(bool isOneTime)
    {
        int firstTimeOffset = 0;
        int initialIndent = 1;
        int textIndent = 0;
        bool isRelative = true;
        int expectedReturnValue = DefaultTabSize;
        int expectedCurrentIndent = expectedReturnValue;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 08 / firstTimeOffset = 0 / isRelative = true / indent > 0 / calculated value > 0 /
    // isOneTime = true
    [Fact]
    public void GetFirstTimeIndent_Case08()
    {
        int firstTimeOffset = 0;
        int initialIndent = 1;
        int textIndent = 1;
        bool isRelative = true;
        bool isOneTime = true;
        int expectedReturnValue = (initialIndent + textIndent) * DefaultTabSize;
        int expectedCurrentIndent = DefaultTabSize;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 09 / firstTimeOffset = 0 / isRelative = true / indent > 0 / calculated value > 0 /
    // isOneTime = false
    [Fact]
    public void GetFirstTimeIndent_Case09()
    {
        int firstTimeOffset = 0;
        int initialIndent = 1;
        int textIndent = 1;
        bool isRelative = true;
        bool isOneTime = false;
        int expectedReturnValue = (initialIndent + textIndent) * DefaultTabSize;
        int expectedCurrentIndent = expectedReturnValue;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 10 / firstTimeOffset = 0 / isRelative = false / indent < 0 / calculated value n/a /
    // isOneTime = true
    [Fact]
    public void GetFirstTimeIndent_Case10()
    {
        int firstTimeOffset = 0;
        int initialIndent = 2;
        int textIndent = -1;
        bool isRelative = false;
        bool isOneTime = true;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = initialIndent * DefaultTabSize;
        string expectedMessage = GetMessage(MsgLeftIndentHasBeenTruncated,
                                            SegmentName);

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue,
                                expectedMessage);
    }

    // Case 11 / firstTimeOffset = 0 / isRelative = false / indent < 0 / calculated value n/a /
    // isOneTime = false
    [Fact]
    public void GetFirstTimeIndent_Case11()
    {
        int firstTimeOffset = 0;
        int initialIndent = 2;
        int textIndent = -1;
        bool isRelative = false;
        bool isOneTime = false;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = expectedReturnValue;
        string expectedMessage = GetMessage(MsgLeftIndentHasBeenTruncated,
                                            SegmentName);

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue,
                                expectedMessage);
    }

    // Case 12 / firstTimeOffset = 0 / isRelative = false / indent = 0 / calculated value n/a /
    // isOneTime = true
    [Fact]
    public void GetFirstTimeIndent_Case12()
    {
        int firstTimeOffset = 0;
        int initialIndent = 1;
        int textIndent = 0;
        bool isRelative = false;
        bool isOneTime = true;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = initialIndent * DefaultTabSize;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 13 / firstTimeOffset = 0 / isRelative = false / indent = 0 / calculated value n/a /
    // isOneTime = false
    [Fact]
    public void GetFirstTimeIndent_Case13()
    {
        int firstTimeOffset = 0;
        int initialIndent = 1;
        int textIndent = 0;
        bool isRelative = false;
        bool isOneTime = false;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = expectedReturnValue;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 14 / firstTimeOffset = 0 / isRelative = false / indent > 0 / calculated value n/a /
    // isOneTime = true
    [Fact]
    public void GetFirstTimeIndent_Case14()
    {
        int firstTimeOffset = 0;
        int initialIndent = 2;
        int textIndent = 1;
        bool isRelative = false;
        bool isOneTime = true;
        int expectedReturnValue = DefaultTabSize;
        int expectedCurrentIndent = initialIndent * DefaultTabSize;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 15 / firstTimeOffset = 0 / isRelative = false / indent > 0 / calculated value n/a /
    // isOneTime = false
    [Fact]
    public void GetFirstTimeIndent_Case15()
    {
        int firstTimeOffset = 0;
        int initialIndent = 2;
        int textIndent = 1;
        bool isRelative = false;
        bool isOneTime = false;
        int expectedReturnValue = DefaultTabSize;
        int expectedCurrentIndent = expectedReturnValue;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 16 / firstTimeOffset < 0 / isRelative = n/a / indent n/a / calculated value < 0 /
    // isOneTime = n/a
    [Theory]
    [InlineData(false, false, 2)]
    [InlineData(true, false, 3)]
    [InlineData(false, true, 4)]
    [InlineData(true, true, 5)]
    public void GetFirstTimeIndent_Case16(bool isRelative, bool isOneTime, int textIndent)
    {
        int firstTimeOffset = -2;
        int initialIndent = 1;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = expectedReturnValue;
        string expectedMessage = GetMessage(MsgFirstTimeIndentHasBeenTruncated,
                                            SegmentName);

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue,
                                expectedMessage);
    }

    // Case 17 / firstTimeOffset < 0 / isRelative = n/a / indent n/a / calculated value = 0 /
    // isOneTime = n/a
    [Theory]
    [InlineData(false, false, 2)]
    [InlineData(true, false, 3)]
    [InlineData(false, true, 4)]
    [InlineData(true, true, 5)]
    public void GetFirstTimeIndent_Case17(bool isRelative, bool isOneTime, int textIndent)
    {
        int firstTimeOffset = -1;
        int initialIndent = 1;
        int expectedReturnValue = 0;
        int expectedCurrentIndent = expectedReturnValue;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 18 / firstTimeOffset < 0 / isRelative = n/a / indent n/a / calculated value > 0 /
    // isOneTime = n/a
    [Theory]
    [InlineData(false, false, 2)]
    [InlineData(true, false, 3)]
    [InlineData(false, true, 4)]
    [InlineData(true, true, 5)]
    public void GetFirstTimeIndent_Case18(bool isRelative, bool isOneTime, int textIndent)
    {
        int firstTimeOffset = -1;
        int initialIndent = 2;
        int expectedReturnValue = (initialIndent + firstTimeOffset) * DefaultTabSize;
        int expectedCurrentIndent = expectedReturnValue;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case 19 / firstTimeOffset > 0 / isRelative = n/a / indent n/a / calculated value > 0 /
    // isOneTime = n/a
    [Theory]
    [InlineData(false, false, 2)]
    [InlineData(true, false, 3)]
    [InlineData(false, true, 4)]
    [InlineData(true, true, 5)]
    public void GetFirstTimeIndent_Case19(bool isRelative, bool isOneTime, int textIndent)
    {
        int firstTimeOffset = 1;
        int initialIndent = 2;
        int expectedReturnValue = (initialIndent + firstTimeOffset) * DefaultTabSize;
        int expectedCurrentIndent = expectedReturnValue;

        Test_GetFirstTimeIndent(firstTimeOffset,
                                initialIndent,
                                textIndent,
                                isRelative,
                                isOneTime,
                                expectedCurrentIndent,
                                expectedReturnValue);
    }

    // Case01 / indent < 0 / isRelative = true / isOneTime = true / calculated value < 0
    [Fact]
    public void GetIndent_Case01()
    {
        int initialIndent = 1;
        int textIndent = -2;
        bool isRelative = true;
        bool isOneTime = true;
        int expectedReturnValue = 0;
        int expectedCurrentValue = DefaultTabSize;
        string expectedMessage = GetMessage(MsgLeftIndentHasBeenTruncated,
                                            SegmentName);

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue,
                       expectedMessage);
    }

    // Case02 / indent < 0 / isRelative = true / isOneTime = false / calculated value < 0
    [Fact]
    public void GetIndent_Case02()
    {
        int initialIndent = 1;
        int textIndent = -2;
        bool isRelative = true;
        bool isOneTime = false;
        int expectedReturnValue = 0;
        int expectedCurrentValue = expectedReturnValue;
        string expectedMessage = GetMessage(MsgLeftIndentHasBeenTruncated,
                                            SegmentName);

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue,
                       expectedMessage);
    }

    // Case03 / indent < 0 / isRelative = true / isOneTime = true / calculated value = 0
    [Fact]
    public void GetIndent_Case03()
    {
        int initialIndent = 1;
        int textIndent = -1;
        bool isRelative = true;
        bool isOneTime = true;
        int expectedReturnValue = 0;
        int expectedCurrentValue = DefaultTabSize;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case04 / indent < 0 / isRelative = true / isOneTime = false / calculated value = 0
    [Fact]
    public void GetIndent_Case04()
    {
        int initialIndent = 1;
        int textIndent = -1;
        bool isRelative = true;
        bool isOneTime = false;
        int expectedReturnValue = 0;
        int expectedCurrentValue = expectedReturnValue;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case05 / indent < 0 / isRelative = true / isOneTime = true / calculated value > 0
    [Fact]
    public void GetIndent_Case05()
    {
        int initialIndent = 2;
        int textIndent = -1;
        bool isRelative = true;
        bool isOneTime = true;
        int expectedReturnValue = DefaultTabSize;
        int expectedCurrentValue = initialIndent * DefaultTabSize;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case06 / indent < 0 / isRelative = true / isOneTime = false / calculated value > 0
    [Fact]
    public void GetIndent_Case06()
    {
        int initialIndent = 2;
        int textIndent = -1;
        bool isRelative = true;
        bool isOneTime = false;
        int expectedReturnValue = DefaultTabSize;
        int expectedCurrentValue = expectedReturnValue;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case07 / indent = 0 / isRelative = true / isOneTime = n/a / calculated value n/a
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GetIndent_Case07(bool isOneTime)
    {
        int initialIndent = 1;
        int textIndent = 0;
        bool isRelative = true;
        int expectedReturnValue = DefaultTabSize;
        int expectedCurrentValue = expectedReturnValue;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case08 / indent > 0 / isRelative = true / isOneTime = true / calculated value n/a
    [Fact]
    public void GetIndent_Case08()
    {
        int initialIndent = 1;
        int textIndent = 1;
        bool isRelative = true;
        bool isOneTime = true;
        int expectedReturnValue = (initialIndent + textIndent) * DefaultTabSize;
        int expectedCurrentValue = DefaultTabSize;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case09 / indent > 0 / isRelative = true / isOneTime = false / calculated value n/a
    [Fact]
    public void GetIndent_Case09()
    {
        int initialIndent = 1;
        int textIndent = 1;
        bool isRelative = true;
        bool isOneTime = false;
        int expectedReturnValue = (initialIndent + textIndent) * DefaultTabSize;
        int expectedCurrentValue = expectedReturnValue;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case10 / indent < 0 / isRelative = false / isOneTime = true / calculated value n/a
    [Fact]
    public void GetIndent_Case10()
    {
        int initialIndent = 2;
        int textIndent = -1;
        bool isRelative = false;
        bool isOneTime = true;
        int expectedReturnValue = 0;
        int expectedCurrentValue = initialIndent * DefaultTabSize;
        string expectedMessage = GetMessage(MsgLeftIndentHasBeenTruncated,
                                            SegmentName);

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue,
                       expectedMessage);
    }

    // Case11 / indent < 0 / isRelative = false / isOneTime = false / calculated value n/a
    [Fact]
    public void GetIndent_Case11()
    {
        int initialIndent = 2;
        int textIndent = -1;
        bool isRelative = false;
        bool isOneTime = false;
        int expectedReturnValue = 0;
        int expectedCurrentValue = expectedReturnValue;
        string expectedMessage = GetMessage(MsgLeftIndentHasBeenTruncated,
                                            SegmentName);

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue,
                       expectedMessage);
    }

    // Case12 / indent = 0 / isRelative = false / isOneTime = true / calculated value n/a
    [Fact]
    public void GetIndent_Case12()
    {
        int initialIndent = 1;
        int textIndent = 0;
        bool isRelative = false;
        bool isOneTime = true;
        int expectedReturnValue = 0;
        int expectedCurrentValue = DefaultTabSize;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case13 / indent = 0 / isRelative = false / isOneTime = false / calculated value n/a
    [Fact]
    public void GetIndent_Case13()
    {
        int initialIndent = 1;
        int textIndent = 0;
        bool isRelative = false;
        bool isOneTime = false;
        int expectedReturnValue = 0;
        int expectedCurrentValue = expectedReturnValue;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case14 / indent > 0 / isRelative = false / isOneTime = true / calculated value n/a
    [Fact]
    public void GetIndent_Case14()
    {
        int initialIndent = 2;
        int textIndent = 1;
        bool isRelative = false;
        bool isOneTime = true;
        int expectedReturnValue = DefaultTabSize;
        int expectedCurrentValue = initialIndent * DefaultTabSize;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    // Case15 / indent > 0 / isRelative = false / isOneTime = false / calculated value n/a
    [Fact]
    public void GetIndent_Case15()
    {
        int initialIndent = 2;
        int textIndent = 1;
        bool isRelative = false;
        bool isOneTime = false;
        int expectedReturnValue = textIndent * DefaultTabSize;
        int expectedCurrentValue = expectedReturnValue;

        Test_GetIndent(initialIndent,
                       textIndent,
                       isRelative,
                       isOneTime,
                       expectedCurrentValue,
                       expectedReturnValue);
    }

    [Fact]
    public void Initialize_ShouldSetCurrentIndentToZeroAndSetTabSizeToTheSpecifiedValue()
    {
        // Arrange
        int tabSize = DefaultTabSize + 2;
        IndentProcessor indentProcessor = GetIndentProcessor();
        SetCurrentIndent(indentProcessor, 42);

        // Act
        indentProcessor.Initialize(tabSize);

        // Assert
        indentProcessor.CurrentIndent
            .Should()
            .Be(0);
        indentProcessor.TabSize
            .Should()
            .Be(tabSize);
        VerifyMocks();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1x")]
    public void IsValidIndentValue_ShouldLogMessageAndReturnFalseWhenNumberStringIsInvalid(string? numberString)
    {
        // Arrange
        string expectedMessage = GetMessage(MsgIndentValueMustBeValidNumber,
                                            numberString);
        GetMock<ILogger>()
            .Setup(logger => logger.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        bool isValid = indentProcessor.IsValidIndentValue(numberString!, out int actual);

        // Assert
        isValid
            .Should()
            .BeFalse();
        actual
            .Should()
            .Be(0);
        VerifyMocks();
    }

    [Theory]
    [InlineData(MinIndentValue - 3)]
    [InlineData(MinIndentValue - 2)]
    [InlineData(MinIndentValue - 1)]
    [InlineData(MaxIndentValue + 1)]
    [InlineData(MaxIndentValue + 2)]
    [InlineData(MaxIndentValue + 3)]
    public void IsValidIndentValue_ShouldLogMessageAndReturnFalseWhenValueIsOutOfRange(int number)
    {
        // Arrange
        string numberString = number.ToString();
        string expectedMessage = GetMessage(MsgIndentValueOutOfRange,
                                            numberString,
                                            MinIndentValue,
                                            MaxIndentValue);
        GetMock<ILogger>()
            .Setup(logger => logger.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        bool isValid = indentProcessor.IsValidIndentValue(numberString, out int actual);

        // Assert
        isValid
            .Should()
            .BeFalse();
        actual
            .Should()
            .Be(0);
        VerifyMocks();
    }

    [Theory]
    [InlineData("{0}", MinIndentValue)]
    [InlineData("  {0}", -8)]
    [InlineData("{0}  ", -7)]
    [InlineData("{0}", 0)]
    [InlineData("{0}", 7)]
    [InlineData("  {0}  ", 8)]
    [InlineData("{0}", MaxIndentValue)]
    public void IsValidIndentValue_ShouldParseValueAndReturnTrueWhenNumberStringIsValid(string formatString, int expected)
    {
        // Arrange
        string numberString = string.Format(formatString, expected);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        bool isValid = indentProcessor.IsValidIndentValue(numberString, out int actual);

        // Assert
        isValid
            .Should()
            .BeTrue();
        actual
            .Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("nine")]
    [InlineData("3 4")]
    public void IsValidTabSizeValue_ShouldLogMessageAndReturnFalseWhenNumberStringIsInvalid(string? numberString)
    {
        // Arrange
        string expectedMessage = GetMessage(MsgTabSizeValueMustBeValidNumber,
                                            numberString);
        GetMock<ILogger>()
            .Setup(logger => logger.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        bool isValid = indentProcessor.IsValidTabSizeValue(numberString!, out int actual);

        // Assert
        isValid
            .Should()
            .BeFalse();
        actual
            .Should()
            .Be(DefaultTabSize);
        VerifyMocks();
    }

    [Theory]
    [InlineData(MinTabSize - 3)]
    [InlineData(MinTabSize - 2)]
    [InlineData(MinTabSize - 1)]
    [InlineData(MaxTabSize + 1)]
    [InlineData(MaxTabSize + 2)]
    [InlineData(MaxTabSize + 3)]
    public void IsValidTabSizeValue_ShouldLogMessageAndReturnsFalseWhenValueIsOutOfRange(int number)
    {
        // Arrange
        string numberString = number.ToString();
        string expectedMessage = GetMessage(MsgTabSizeValueOutOfRange,
                                            numberString,
                                            MinTabSize,
                                            MaxTabSize);
        GetMock<ILogger>()
            .Setup(logger => logger.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        bool isValid = indentProcessor.IsValidTabSizeValue(numberString, out int actual);

        // Assert
        isValid
            .Should()
            .BeFalse();
        actual
            .Should()
            .Be(DefaultTabSize);
        VerifyMocks();
    }

    [Theory]
    [InlineData("{0}", MinTabSize)]
    [InlineData(" {0}", 2)]
    [InlineData("{0}", 3)]
    [InlineData("{0} ", 7)]
    [InlineData("{0}", 8)]
    [InlineData(" {0} ", MaxTabSize)]
    public void IsValidTabSizeValue_ShouldParseValueAndReturnTrueWhenNumberStringIsValid(string formatString, int expected)
    {
        // Arrange
        string numberString = string.Format(formatString, expected);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        bool isValid = indentProcessor.IsValidTabSizeValue(numberString, out int actual);

        // Assert
        isValid
            .Should()
            .BeTrue();
        actual
            .Should()
            .Be(expected);
    }

    [Fact]
    public void PopTabSize_ShouldReturnCurrentDefaultValueWhenStackIsEmpty()
    {
        // Arrange
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        indentProcessor.PopTabSize();

        // Assert
        indentProcessor.TabSize
            .Should()
            .Be(DefaultTabSize);
    }

    [Fact]
    public void PushAndPopTabSize_ShouldSaveAndThenReturnCorrectValues()
    {
        // Arrange
        int tabSize1 = DefaultTabSize - 1;
        int tabSize2 = DefaultTabSize + 1;
        string message1 = GetMessage(MsgNewTabSizeValueSet, DefaultTabSize, tabSize1);
        string message2 = GetMessage(MsgNewTabSizeValueSet, tabSize1, tabSize2);
        string message3 = GetMessage(MsgTabSizeHasBeenReset, tabSize2, tabSize1);
        string message4 = GetMessage(MsgTabSizeHasBeenReset, tabSize1, DefaultTabSize);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, OperationType.Setup, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, OperationType.Setup, message2))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, OperationType.Setup, message3))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, OperationType.Setup, message4))
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        indentProcessor.PushTabSize(tabSize1);
        indentProcessor.PushTabSize(tabSize2);
        int actual1 = indentProcessor.TabSize;
        indentProcessor.PopTabSize();
        int actual2 = indentProcessor.TabSize;
        indentProcessor.PopTabSize();
        int actual3 = indentProcessor.TabSize;

        // Assert
        actual1
            .Should()
            .Be(tabSize2);
        actual2
            .Should()
            .Be(tabSize1);
        actual3
            .Should()
            .Be(DefaultTabSize);
        VerifyMocks();
    }

    [Fact]
    public void RestoreCurrentState_ShouldDoNothingWhenNoStateIsSaved()
    {
        // Arrange
        int oldTabSize = DefaultTabSize;
        int expectedTabSize = DefaultTabSize + 1;
        int tabCount = 3;
        string message = GetMessage(MsgNewTabSizeValueSet, oldTabSize, expectedTabSize);
        GetMock<ILogger>()
            .Setup(x => x.PushOperationType(OperationType.Setup))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.PopOperationType())
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();
        indentProcessor.SetTabSize(expectedTabSize);
        SetCurrentIndent(indentProcessor, tabCount);
        int expectedCurrentIndent = tabCount * expectedTabSize;

        // Act
        indentProcessor.RestoreCurrentState();

        // Assert
        indentProcessor.TabSize
            .Should()
            .Be(expectedTabSize);
        indentProcessor.CurrentIndent
            .Should()
            .Be(expectedCurrentIndent);
        VerifyMocks();
    }

    [Fact]
    public void RestoreCurrentState_ShouldRestoreSavedState()
    {
        // Arrange (part 1) - change tab size and current indent and save the current state
        int initialTabSize = DefaultTabSize;
        int expectedTabSize = DefaultTabSize + 1;
        int newTabSize = DefaultTabSize - 1;
        int tabCount = 3;
        int expectedCurrentIndent = tabCount * expectedTabSize;
        string message1 = GetMessage(MsgNewTabSizeValueSet, initialTabSize, expectedTabSize);
        string message2 = GetMessage(MsgNewTabSizeValueSet, expectedTabSize, newTabSize);
        string message3 = GetMessage(MsgTabSizeHasBeenReset, newTabSize, expectedTabSize);
        GetMock<ILogger>()
            .Setup(x => x.PushOperationType(OperationType.Setup))
            .Verifiable(Times.Exactly(2));
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message2))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.PopOperationType())
            .Verifiable(Times.Exactly(2));
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, OperationType.Setup, message3))
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();
        indentProcessor.SetTabSize(expectedTabSize);
        SetCurrentIndent(indentProcessor, tabCount);
        indentProcessor.SaveCurrentState();

        // Arrange (part 2) - change tab size and current indent to new values
        SetCurrentIndent(indentProcessor, tabCount + 2);
        indentProcessor.SetTabSize(newTabSize);

        // Act
        indentProcessor.RestoreCurrentState();

        // Assert
        indentProcessor.TabSize
            .Should()
            .Be(expectedTabSize);
        indentProcessor.CurrentIndent
            .Should()
            .Be(expectedCurrentIndent);
        VerifyMocks();
    }

    [Fact]
    public void SetTabSize_ShouldDoNothingIfNewValueIsSameAsOldValue()
    {
        // Arrange
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        indentProcessor.SetTabSize(DefaultTabSize);

        // Assert
        indentProcessor.TabSize
            .Should()
            .Be(DefaultTabSize);
    }

    [Theory]
    [InlineData(MaxTabSize + 1)]
    [InlineData(MaxTabSize + 2)]
    [InlineData(MaxTabSize + 3)]
    public void SetTabSize_ShouldLogMessageAndSetTabSizeToMaximumWhenValueIsTooLarge(int tabSize)
    {
        // Arrange
        int expectedTabSize = MaxTabSize;
        string expectedMessage = GetMessage(MsgTabSizeTooLarge,
                                            tabSize,
                                            expectedTabSize);
        GetMock<ILogger>()
            .Setup(x => x.PushOperationType(OperationType.Setup))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(logger => logger.Log(LogSeverity.Warning, expectedMessage))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.PopOperationType())
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        indentProcessor.SetTabSize(tabSize);

        // Assert
        indentProcessor.TabSize
            .Should()
            .Be(expectedTabSize);
        VerifyMocks();
    }

    [Theory]
    [InlineData(MinTabSize - 1)]
    [InlineData(MinTabSize - 2)]
    [InlineData(MinTabSize - 3)]
    public void SetTabSize_ShouldLogMessageAndSetTabSizeToMinimumWhenValueIsTooSmall(int tabSize)
    {
        // Arrange
        int expectedTabSize = MinTabSize;
        string expectedMessage = GetMessage(MsgTabSizeTooSmall,
                                            tabSize,
                                            expectedTabSize);
        GetMock<ILogger>()
            .Setup(x => x.PushOperationType(OperationType.Setup))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(logger => logger.Log(LogSeverity.Warning, expectedMessage))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.PopOperationType())
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        indentProcessor.SetTabSize(tabSize);

        // Assert
        indentProcessor.TabSize
            .Should()
            .Be(expectedTabSize);
        VerifyMocks();
    }

    [Theory]
    [InlineData(MinTabSize)]
    [InlineData(MinTabSize + 1)]
    [InlineData(MinTabSize + ((MaxTabSize - MinTabSize) / 2))]
    [InlineData(MaxTabSize - 1)]
    [InlineData(MaxTabSize)]
    public void SetTabSize_ShouldSetTabSizeToValueWhenValueIsWithinValidRange(int expectedTabSize)
    {
        // Arrange
        string message = GetMessage(MsgNewTabSizeValueSet, DefaultTabSize, expectedTabSize);
        GetMock<ILogger>()
            .Setup(x => x.PushOperationType(OperationType.Setup))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.PopOperationType())
            .Verifiable(Times.Once);
        IndentProcessor indentProcessor = GetIndentProcessor();

        // Act
        indentProcessor.SetTabSize(expectedTabSize);

        // Assert
        indentProcessor.TabSize
            .Should()
            .Be(expectedTabSize);
    }

    private static void SetCurrentIndent(IndentProcessor indentProcessor, int indent)
    {
        TextItem textItem = new(indent,
                                false,
                                false,
                                EmptyString);
        indentProcessor.GetIndent(textItem);
    }

    private IndentProcessor GetIndentProcessor()
        => new(GetMock<ILocater>().Object,
               GetMock<ILogger>().Object);

    private void Test_GetFirstTimeIndent(int firstTimeOffset,
                                         int initialIndent,
                                         int textIndent,
                                         bool isRelative,
                                         bool isOneTime,
                                         int expectedCurrentIndent,
                                         int expectedReturnValue,
                                         string? message = null)
    {
        // Arrange
        if (message is not null)
        {
            GetMock<ILocater>()
                .Setup(locater => locater.CurrentLocationName)
                .Returns(SegmentName)
                .Verifiable(Times.Once);
            GetMock<ILogger>()
                .Setup(logger => logger.Log(LogSeverity.Warning, message))
                .Verifiable(Times.Once);
        }

        IndentProcessor indentProcessor = GetIndentProcessor();
        SetCurrentIndent(indentProcessor, initialIndent);
        TextItem textItem = new(textIndent, isRelative, isOneTime, EmptyString);

        // Act
        int actualReturnValue = indentProcessor.GetFirstTimeIndent(firstTimeOffset, textItem);

        // Assert
        actualReturnValue
            .Should()
            .Be(expectedReturnValue);
        indentProcessor.CurrentIndent
            .Should()
            .Be(expectedCurrentIndent);

        if (message is not null)
        {
            VerifyMocks();
        }
    }

    private void Test_GetIndent(int initialIndent,
                                int textIndent,
                                bool isRelative,
                                bool isOneTime,
                                int expectedCurrentIndent,
                                int expectedReturnValue,
                                string? message = null)
    {
        // Arrange
        if (message is not null)
        {
            GetMock<ILocater>()
                .Setup(locater => locater.CurrentLocationName)
                .Returns(SegmentName)
                .Verifiable(Times.Once);
            GetMock<ILogger>()
                .Setup(logger => logger.Log(LogSeverity.Warning, message))
                .Verifiable(Times.Once);
        }

        IndentProcessor indentProcessor = GetIndentProcessor();
        SetCurrentIndent(indentProcessor, initialIndent);
        TextItem textItem = new(textIndent, isRelative, isOneTime, EmptyString);

        // Act
        int actualReturnValue = indentProcessor.GetIndent(textItem);

        // Assert
        actualReturnValue
            .Should()
            .Be(expectedReturnValue);
        indentProcessor.CurrentIndent
            .Should()
            .Be(expectedCurrentIndent);

        if (message is not null)
        {
            VerifyMocks();
        }
    }
}