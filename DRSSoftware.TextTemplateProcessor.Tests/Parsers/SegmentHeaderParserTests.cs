using System.Text;
using SegmentHeaderOption = (string Name, string Value);

namespace DRSSoftware.TextTemplateProcessor.Parsers;

[ExcludeFromCodeCoverage]
public class SegmentHeaderParserTests : MoqUnitTestBase
{
    [Fact]
    public void CreateSegmentHeaderParserWithNullControlItemBuilder_ShouldThrowException()
    {
        // Arrange
        IControlItemBuilder controlItemBuilder = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentHeaderParser), nameof(IControlItemBuilder), nameof(controlItemBuilder));

        // Act
        void action() => _ = new SegmentHeaderParser(controlItemBuilder, GetMock<IIndentProcessor>().Object, GetMock<ILogger>().Object, GetMock<IOptionParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentHeaderParserWithNullIndentProcessor_ShouldThrowException()
    {
        // Arrange
        IIndentProcessor indentProcessor = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentHeaderParser), nameof(IIndentProcessor), nameof(indentProcessor));

        // Act
        void action() => _ = new SegmentHeaderParser(GetMock<IControlItemBuilder>().Object, indentProcessor, GetMock<ILogger>().Object, GetMock<IOptionParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentHeaderParserWithNullLogger_ShouldThrowException()
    {
        // Arrange
        ILogger logger = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentHeaderParser), nameof(ILogger), nameof(logger));

        // Act
        void action() => _ = new SegmentHeaderParser(GetMock<IControlItemBuilder>().Object, GetMock<IIndentProcessor>().Object, logger, GetMock<IOptionParser>().Object);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentHeaderParserWithNullOptionParser_ShouldThrowException()
    {
        // Arrange
        IOptionParser optionParser = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentHeaderParser), nameof(IOptionParser), nameof(optionParser));

        // Act
        void action() => _ = new SegmentHeaderParser(GetMock<IControlItemBuilder>().Object, GetMock<IIndentProcessor>().Object, GetMock<ILogger>().Object, optionParser);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentHeaderParserWithValidDependencies_ShouldCreateInstance()
    {
        // Act
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Assert
        parser
            .Should()
            .NotBeNull();
    }

    [Fact]
    public void ParseSegmentHeaderWhenMultipleOptionsArePresent_ShouldParseAllOptions()
    {
        // Arrange
        string segmentName = "ABC123";
        int intValue = 2;
        string stringValue = intValue.ToString();
        string padSegment = "PadSegment";
        SegmentHeaderOption firstTimeIndentOption = (FirstTimeIndentOption, stringValue);
        SegmentHeaderOption padSegmentNameOption = (PadSegmentNameOption, padSegment);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, firstTimeIndentOption, padSegmentNameOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = intValue,
            IsFirstTime = true,
            PadSegment = padSegment,
            SegmentName = segmentName,
            TabSize = 0
        };
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, FirstTimeIndentOption, stringValue, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidIndentValue(stringValue, out intValue))
            .Returns(true)
            .Verifiable(Times.Once);
        SetupOptionParserParse(segmentName, PadSegmentNameOption, padSegment, true);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWhenPadSegmentMatchesSegmentName_ShouldLogError()
    {
        // Arrange
        string segmentName = "ABC123";
        SegmentHeaderOption padSegmentNameOption = (PadSegmentNameOption, segmentName);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, padSegmentNameOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = 0
        };
        string expectedMessage = GetMessage(MsgPadSegmentNameSameAsSegmentName, segmentName);
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, PadSegmentNameOption, segmentName, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWhenSegmentNameIsInvalid_ShouldLogError()
    {
        // Arrange
        string invalidSegmentName = "123ABC";
        string segmentHeaderLine = SetupOptionParserGet(invalidSegmentName);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = UnknownSegmentName,
            TabSize = 0
        };
        string expectedMessage = string.Format(MsgInvalidSegmentName,
                                               invalidSegmentName);
        SetupControlItemBuilderMock(expected);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Theory]
    [InlineData($"{SegmentHeaderCode} ")]
    [InlineData($"{SegmentHeaderCode}  ")]
    public void ParseSegmentHeaderWhenSegmentNameIsMissing_ShouldLogError(string segmentHeaderLine)
    {
        // Arrange
        string[] optionStrings = [];
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = UnknownSegmentName,
            TabSize = 0
        };
        string expectedMessage = GetMessage(MsgSegmentNameIsMissing, SegmentNameStartColumn);
        GetMock<IOptionParser>()
            .Setup(x => x.GetOptionStrings(segmentHeaderLine))
            .Returns(optionStrings)
            .Verifiable(Times.Once);
        SetupControlItemBuilderMock(expected);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWhenSegmentNameIsValid_ShouldNotLogError()
    {
        // Arrange
        string segmentName = "ABC123";
        string segmentHeaderLine = SetupOptionParserGet(segmentName);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = 0
        };
        SetupControlItemBuilderMock(expected);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithFirstTimeIndentOptionSetToZero_ShouldLogWarning()
    {
        // Arrange
        string segmentName = "ABC123";
        int intValue = 0;
        string stringValue = intValue.ToString();
        SegmentHeaderOption firstTimeIndentOption = (FirstTimeIndentOption, stringValue);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, firstTimeIndentOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = 0
        };
        string expectedMessage = GetMessage(MsgFirstTimeIndentSetToZero, segmentName);
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, FirstTimeIndentOption, stringValue, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidIndentValue(stringValue, out intValue))
            .Returns(true)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithInvalidFirstTimeIndentOption_ShouldLogError()
    {
        // Arrange
        string segmentName = "ABC123";
        int intValue = 99;
        string stringValue = intValue.ToString();
        SegmentHeaderOption firstTimeIndentOption = (FirstTimeIndentOption, stringValue);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, firstTimeIndentOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = 0
        };
        string expectedMessage = GetMessage(MsgFirstTimeIndentIsInvalid, segmentName, stringValue, MinIndentValue, MaxIndentValue);
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, FirstTimeIndentOption, stringValue, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidIndentValue(stringValue, out intValue))
            .Returns(false)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithInvalidOption_ShouldIgnoreOption()
    {
        // Arrange
        string segmentName = "ABC123";
        string optionName = "INVALID";
        string optionValue = "value";
        SegmentHeaderOption invalidOption = (optionName, optionValue);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, invalidOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = 0
        };
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, optionName, optionValue);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithInvalidPadSegmentOptionValue_ShouldLogError()
    {
        // Arrange
        string segmentName = "ABC123";
        string invalidPadSegmentName = "_wrong";
        SegmentHeaderOption padSegmentNameOption = (PadSegmentNameOption, invalidPadSegmentName);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, padSegmentNameOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = 0
        };
        string expectedMessage = GetMessage(MsgInvalidPadSegmentName, segmentName, invalidPadSegmentName);
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, PadSegmentNameOption, invalidPadSegmentName, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithInvalidTabSizeOption_ShouldLogError()
    {
        // Arrange
        string segmentName = "ABC123";
        int intValue = 99;
        string stringValue = intValue.ToString();
        SegmentHeaderOption tabSizeOption = (TabSizeOption, stringValue);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, tabSizeOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = 0
        };
        string expectedMessage = GetMessage(MsgInvalidSegmentHeaderTabSizeOption, segmentName, stringValue);
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, TabSizeOption, stringValue, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidTabSizeValue(stringValue, out intValue))
            .Returns(false)
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithMultipleFirstTimeIndentOptions_ShouldSaveFirstValueAndLogWarning()
    {
        // Arrange
        string segmentName = "ABC123";
        int firstValue = MinIndentValue;
        string stringValue1 = firstValue.ToString();
        int secondValue = MaxIndentValue;
        string stringValue2 = secondValue.ToString();
        SegmentHeaderOption firstTimeIndentOption1 = (FirstTimeIndentOption, stringValue1);
        SegmentHeaderOption firstTimeIndentOption2 = (FirstTimeIndentOption, stringValue2);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, firstTimeIndentOption1, firstTimeIndentOption2);
        ControlItem expected = new()
        {
            FirstTimeIndent = firstValue,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = 0
        };
        string expectedMessage = GetMessage(MsgFoundDuplicateSegmentHeaderOption, segmentName, FirstTimeIndentOption);
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, FirstTimeIndentOption, stringValue1, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidIndentValue(stringValue1, out firstValue))
            .Returns(true)
            .Verifiable(Times.Once);
        SetupOptionParserParse(segmentName, FirstTimeIndentOption, stringValue2, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithMultiplePadOptions_ShouldSaveFirstValueAndLogWarning()
    {
        // Arrange
        string segmentName = "ABC123";
        string firstValue = "PadSegment1";
        string secondValue = "PadSegment2";
        SegmentHeaderOption padSegmentNameOption1 = (PadSegmentNameOption, firstValue);
        SegmentHeaderOption padSegmentNameOption2 = (PadSegmentNameOption, secondValue);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, padSegmentNameOption1, padSegmentNameOption2);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = firstValue,
            SegmentName = segmentName,
            TabSize = 0
        };
        string expectedMessage = GetMessage(MsgFoundDuplicateSegmentHeaderOption, segmentName, PadSegmentNameOption);
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, PadSegmentNameOption, firstValue, true);
        SetupOptionParserParse(segmentName, PadSegmentNameOption, secondValue, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithMultipleTabOptions_ShouldSaveFirstValueAndLogWarning()
    {
        // Arrange
        string segmentName = "ABC123";
        int firstValue = MinTabSize;
        string stringValue1 = firstValue.ToString();
        int secondValue = MaxTabSize;
        string stringValue2 = secondValue.ToString();
        SegmentHeaderOption tabSizeOption1 = (TabSizeOption, stringValue1);
        SegmentHeaderOption tabSizeOption2 = (TabSizeOption, stringValue2);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, tabSizeOption1, tabSizeOption2);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = firstValue
        };
        string expectedMessage = GetMessage(MsgFoundDuplicateSegmentHeaderOption, segmentName, TabSizeOption);
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, TabSizeOption, stringValue1, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidTabSizeValue(stringValue1, out firstValue))
            .Returns(true)
            .Verifiable(Times.Once);
        SetupOptionParserParse(segmentName, TabSizeOption, stringValue2, true);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, expectedMessage))
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithValidFirstTimeIndentOption_ShouldNotLogError()
    {
        // Arrange
        string segmentName = "ABC123";
        int intValue = 3;
        string stringValue = intValue.ToString();
        SegmentHeaderOption firstTimeIndentOption = (FirstTimeIndentOption, stringValue);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, firstTimeIndentOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = intValue,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = 0
        };
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, FirstTimeIndentOption, stringValue, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidIndentValue(stringValue, out intValue))
            .Returns(true)
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithValidPadSegmentOptionValue_ShouldNotLogError()
    {
        // Arrange
        string segmentName = "ABC123";
        string validPadSegmentName = "valid_pad_segment";
        SegmentHeaderOption padSegmentNameOption = (PadSegmentNameOption, validPadSegmentName);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, padSegmentNameOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = validPadSegmentName,
            SegmentName = segmentName,
            TabSize = 0
        };
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, PadSegmentNameOption, validPadSegmentName, true);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void ParseSegmentHeaderWithValidTabSizeOption_ShouldNotLogError()
    {
        // Arrange
        string segmentName = "ABC123";
        int intValue = 3;
        string stringValue = intValue.ToString();
        SegmentHeaderOption tabSizeOption = (TabSizeOption, stringValue);
        string segmentHeaderLine = SetupOptionParserGet(segmentName, tabSizeOption);
        ControlItem expected = new()
        {
            FirstTimeIndent = 0,
            IsFirstTime = true,
            PadSegment = EmptyString,
            SegmentName = segmentName,
            TabSize = intValue
        };
        SetupControlItemBuilderMock(expected);
        SetupOptionParserParse(segmentName, TabSizeOption, stringValue, true);
        GetMock<IIndentProcessor>()
            .Setup(x => x.IsValidTabSizeValue(stringValue, out intValue))
            .Returns(true)
            .Verifiable(Times.Once);
        SegmentHeaderParser parser = GetSegmentHeaderParser();

        // Act
        ControlItem actual = parser.Parse(segmentHeaderLine);

        // Assert
        actual
            .Should()
            .Be(expected);
        VerifyMocks();
    }

    private SegmentHeaderParser GetSegmentHeaderParser()
        => new(GetMock<IControlItemBuilder>().Object,
               GetMock<IIndentProcessor>().Object,
               GetMock<ILogger>().Object,
               GetMock<IOptionParser>().Object);

    private void SetupControlItemBuilderMock(ControlItem controlItem)
    {
        Mock<IControlItemBuilder> controlItemBuilderMock = GetMock<IControlItemBuilder>();
        controlItemBuilderMock
            .Setup(static x => x.Initialize())
            .Verifiable(Times.Once);

        controlItemBuilderMock
            .Setup(static x => x.Build())
            .Returns(controlItem)
            .Verifiable(Times.Once);

        controlItemBuilderMock
            .SetupSet(x => x.SegmentName = controlItem.SegmentName)
            .Verifiable(Times.Once);

        if (controlItem.FirstTimeIndent is not 0)
        {
            controlItemBuilderMock
                .SetupSet(x => x.FirstTimeIndent = controlItem.FirstTimeIndent)
                .Verifiable(Times.Once);
        }

        if (controlItem.TabSize is not 0)
        {
            controlItemBuilderMock
                .SetupSet(x => x.TabSize = controlItem.TabSize)
                .Verifiable(Times.Once);
        }

        if (!string.IsNullOrEmpty(controlItem.PadSegment))
        {
            controlItemBuilderMock
                .SetupSet(x => x.PadSegment = controlItem.PadSegment)
                .Verifiable(Times.Once);
        }
    }

    private string SetupOptionParserGet(string segmentName, params SegmentHeaderOption[] options)
    {
        StringBuilder textBuffer = new($"{SegmentHeaderCode} {segmentName} ", 100);
        List<string> optionStrings = [segmentName];

        foreach (SegmentHeaderOption option in options)
        {
            string optionString = $"{option.Name}={option.Value}";
            textBuffer.Append($"{optionString} ");
            optionStrings.Add(optionString);
        }

        string segmentHeaderLine = textBuffer.ToString();
        GetMock<IOptionParser>()
            .Setup(x => x.GetOptionStrings(segmentHeaderLine))
            .Returns([.. optionStrings])
            .Verifiable(Times.Once);

        return segmentHeaderLine;
    }

    private void SetupOptionParserParse(string segmentName, string optionName, string optionValue, bool isValid = false)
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
            .Setup(x => x.Parse(optionString, IsValidSegmentHeaderOption, SegmentHeaderOptionGroup, segmentName))
            .Returns(expected)
            .Verifiable(Times.Once);
    }
}