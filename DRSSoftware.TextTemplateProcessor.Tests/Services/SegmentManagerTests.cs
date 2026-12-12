namespace DRSSoftware.TextTemplateProcessor.Services;

[ExcludeFromCodeCoverage]
public class SegmentManagerTests : MoqUnitTestBase
{
    private const string TestPadSegmentName1 = "padSegment1";
    private const string TestPadSegmentName2 = "padSegment2";
    private const string TestSegmentName1 = "segment1";
    private const string TestSegmentName2 = "segment2";
    private readonly ControlItem _testControlItem1 = new(TestSegmentName1, 0, 0, EmptyString);
    private readonly ControlItem _testControlItem2 = new(TestSegmentName2, 0, 0, EmptyString);

    [Fact]
    public void AddControlItemWhenMultipleLevelsOfPadSegmentsAreFound_ShouldAddControlItemWithoutPadAndLogErrorMessage()
    {
        // Arrange
        ControlItem controlItem1 = new(TestPadSegmentName1, 0, 0, EmptyString);
        ControlItem controlItem2 = new(TestPadSegmentName2, 0, 0, TestPadSegmentName1);
        ControlItem controlItem3 = new(TestSegmentName1, 3, 2, TestPadSegmentName2);
        ControlItem expected = new(TestSegmentName1, 3, 2, EmptyString);
        string message1 = GetMessage(MsgSegmentHasBeenAdded, TestPadSegmentName1);
        string message2 = GetMessage(MsgSegmentHasBeenAdded, TestPadSegmentName2);
        string message3 = GetMessage(MsgMultipleLevelsOfPadSegments, TestSegmentName1, TestPadSegmentName2);
        string message4 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message2))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message3))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message4))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem1);
        _ = manager.AddControlItem(controlItem2);

        // Act
        bool actual = manager.AddControlItem(controlItem3);

        // Assert
        actual
            .Should()
            .BeTrue();
        manager.ContainsSegment(TestSegmentName1)
            .Should()
            .BeTrue();
        manager.IsEmptySegment(TestSegmentName1)
            .Should()
            .BeTrue();
        manager.GetControlItem(TestSegmentName1)
            .Should()
            .NotBeNull()
            .And
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void AddControlItemWhenNoErrors_ShouldAddControlItemAndReturnTrue()
    {
        // Arrange
        string message = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.AddControlItem(_testControlItem1);

        // Assert
        actual
            .Should()
            .BeTrue();
        manager.ContainsSegment(TestSegmentName1)
            .Should()
            .BeTrue();
        manager.IsEmptySegment(TestSegmentName1)
            .Should()
            .BeTrue();
        VerifyMocks();
    }

    [Fact]
    public void AddControlItemWhenPadSegmentHasFirstTimeIndent_ShouldAddControlItemWithoutFirstTimeIndentAndLogWarningMessage()
    {
        // Arrange
        ControlItem controlItem1 = new(TestPadSegmentName1, 3, 2, EmptyString);
        ControlItem controlItem2 = _testControlItem1 with
        {
            PadSegment = TestPadSegmentName1
        };
        ControlItem expected = new(TestPadSegmentName1, 3, 0, EmptyString);
        string message1 = GetMessage(MsgSegmentHasBeenAdded, TestPadSegmentName1);
        string message2 = GetMessage(MsgFirstTimeIndentOnPadSegment, TestPadSegmentName1);
        string message3 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Warning, message2))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message3))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem1);

        // Act
        bool actual = manager.AddControlItem(controlItem2);

        // Assert
        actual
            .Should()
            .BeTrue();
        manager.ContainsSegment(TestSegmentName1)
            .Should()
            .BeTrue();
        manager.IsEmptySegment(TestSegmentName1)
            .Should()
            .BeTrue();
        manager.ContainsSegment(TestPadSegmentName1)
            .Should()
            .BeTrue();
        manager.GetControlItem(TestPadSegmentName1)
            .Should()
            .NotBeNull()
            .And
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void AddControlItemWhenPadSegmentIsDefinedEarlier_ShouldAddControlItemAndReturnTrue()
    {
        // Arrange
        ControlItem controlItem1 = new(TestPadSegmentName1, 0, 0, EmptyString);
        ControlItem controlItem2 = new(TestSegmentName1, 0, 0, TestPadSegmentName1);
        ControlItem expected = new(TestSegmentName1, 0, 0, TestPadSegmentName1);
        string message1 = GetMessage(MsgSegmentHasBeenAdded, TestPadSegmentName1);
        string message2 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message2))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem1);

        // Act
        bool actual = manager.AddControlItem(controlItem2);

        // Assert
        actual
            .Should()
            .BeTrue();
        manager.ContainsSegment(TestSegmentName1)
            .Should()
            .BeTrue();
        manager.IsEmptySegment(TestSegmentName1)
            .Should()
            .BeTrue();
        manager.GetControlItem(TestSegmentName1)
            .Should()
            .NotBeNull()
            .And
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void AddControlItemWhenPadSegmentNotDefinedEarlier_ShouldLogErrorAndChangePadSegmentToEmptyString()
    {
        // Arrange
        ControlItem controlItem = _testControlItem1 with
        {
            PadSegment = TestPadSegmentName1
        };
        ControlItem expected = _testControlItem1 with
        {
        };
        string message1 = GetMessage(MsgPadSegmentMustBeDefinedEarlier, TestSegmentName1, TestPadSegmentName1);
        string message2 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message2))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.AddControlItem(controlItem);

        // Assert
        actual
            .Should()
            .BeTrue();
        manager.ContainsSegment(TestSegmentName1)
            .Should()
            .BeTrue();
        manager.IsEmptySegment(TestSegmentName1)
            .Should()
            .BeTrue();
        manager.GetControlItem(TestSegmentName1)
            .Should()
            .NotBeNull()
            .And
            .Be(expected);
        VerifyMocks();
    }

    [Fact]
    public void AddControlItemWhenSegmentAlreadyExists_ShouldLogErrorMessageAndReturnFalse()
    {
        // Arrange
        ControlItem controlItem1 = _testControlItem1 with
        {
        };
        ControlItem controlItem2 = _testControlItem1 with
        {
            FirstTimeIndent = 2
        };
        string message1 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        string message2 = GetMessage(MsgAttemptToAddDuplicateSegmentName, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message2))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem1);

        // Act
        bool actual = manager.AddControlItem(controlItem2);

        // Assert
        actual
            .Should()
            .BeFalse();
        manager.GetControlItem(TestSegmentName1)
            .Should()
            .Be(controlItem1);
        VerifyMocks();
    }

    [Theory]
    [InlineData(EmptyString)]
    [InlineData(Whitespace)]
    public void AddControlItemWhenSegmentNameIsEmptyOrWhitespace_ShouldLogErrorMessageAndReturnFalse(string segmentName)
    {
        // Arrange
        ControlItem controlItem = _testControlItem1 with
        {
            SegmentName = segmentName
        };
        string message = GetMessage(MsgUnableToAddSegmentToControlDictionary,
                                    segmentName,
                                    MsgControlItemSegmentNameNullOrWhitespace);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.AddControlItem(controlItem);

        // Assert
        actual
            .Should()
            .BeFalse();
        manager.IsSegmentDictionaryEmpty
            .Should()
            .BeTrue();
        VerifyMocks();
    }

    [Fact]
    public void AddControlItemWhenSegmentNameIsNull_ShouldLogErrorMessageAndReturnFalse()
    {
        // Arrange
        string segmentName = null!;
        ControlItem controlItem = _testControlItem1 with
        {
            SegmentName = segmentName
        };
        string message = GetMessage(MsgUnableToAddSegmentToControlDictionary,
                                    NullStringValue,
                                    MsgControlItemSegmentNameNullOrWhitespace);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.AddControlItem(controlItem);

        // Assert
        actual
            .Should()
            .BeFalse();
        manager.IsSegmentDictionaryEmpty
            .Should()
            .BeTrue();
        VerifyMocks();
    }

    [Fact]
    public void AddTextItemWhenSegmentIsDefined_ShouldAddTextItemAndReturnTrue()
    {
        // Arrange
        ControlItem controlItem = _testControlItem1 with
        {
        };
        TextItem textItem = new(2, false, true, "text");
        string message = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem);

        // Act
        bool actual = manager.AddTextItem(TestSegmentName1, textItem);

        // Assert
        actual
            .Should()
            .BeTrue();
        manager.IsEmptySegment(TestSegmentName1)
            .Should()
            .BeFalse();
        VerifyMocks();
    }

    [Theory]
    [InlineData(EmptyString)]
    [InlineData(Whitespace)]
    public void AddTextItemWhenSegmentNameIsEmptyOrWhitespace_ShouldLogErrorMessageAndReturnFalse(string segmentName)
    {
        // Arrange
        TextItem textItem = new(0, true, false, "text");
        string message = GetMessage(MsgUnableToAddTextItemForSegment,
                                    segmentName,
                                    MsgTextItemSegmentNameInvalid);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.AddTextItem(segmentName, textItem);

        // Assert
        actual
            .Should()
            .BeFalse();
        VerifyMocks();
    }

    [Fact]
    public void AddTextItemWhenSegmentNameIsNull_ShouldLogErrorMessageAndReturnFalse()
    {
        // Arrange
        string segmentName = null!;
        TextItem textItem = new(0, true, false, "text");
        string message = GetMessage(MsgUnableToAddTextItemForSegment,
                                    NullStringValue,
                                    MsgTextItemSegmentNameInvalid);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.AddTextItem(segmentName, textItem);

        // Assert
        actual
            .Should()
            .BeFalse();
        VerifyMocks();
    }

    [Fact]
    public void AddTextItemWhenSegmentNotDefined_ShouldLogErrorMessageAndReturnFalse()
    {
        // Arrange
        TextItem textItem = new(0, true, false, "text");
        string message = GetMessage(MsgAttemptToAddTextItemForNonExistingSegment, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.AddTextItem(TestSegmentName1, textItem);

        // Assert
        actual
            .Should()
            .BeFalse();
        manager.ContainsSegment(TestSegmentName1)
            .Should()
            .BeFalse();
        VerifyMocks();
    }

    [Fact]
    public void AddTextItemWhenTextIsNull_ShouldLogErrorMessageAndRemoveSegmentFromDictionaryAndReturnFalse()
    {
        // Arrange
        ControlItem controlItem = _testControlItem1 with
        {
        };
        TextItem textItem1 = new(3, true, true, "text");
        TextItem textItem2 = new(0, true, false, null!);
        string message1 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        string message2 = GetMessage(MsgUnableToAddTextItemForSegment,
                                     TestSegmentName1,
                                     MsgTextItemTextIsNull);
        string message3 = GetMessage(MsgSegmentWillBeRemoved, TestSegmentName1);
        string message4 = GetMessage(MsgAttemptToRetrieveTextItemsForNonExistingSegment, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message2))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message3))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message4))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem);
        _ = manager.AddTextItem(TestSegmentName1, textItem1);

        // Act
        bool actual = manager.AddTextItem(TestSegmentName1, textItem2);
        IEnumerable<TextItem> textItems = manager.GetTextItems(TestSegmentName1);

        // Assert
        actual
            .Should()
            .BeFalse();
        manager.ContainsSegment(TestSegmentName1)
            .Should()
            .BeFalse();
        textItems
            .Should()
            .BeEmpty();
        VerifyMocks();
    }

    [Fact]
    public void ContainsSegmentWhenSegmentNameExistsInDictionary_ShouldReturnTrue()
    {
        // Arrange
        ControlItem controlItem = _testControlItem1 with
        {
        };
        string message = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem);

        // Act
        bool actual = manager.ContainsSegment(TestSegmentName1);

        // Assert
        actual
            .Should()
            .BeTrue();
        VerifyMocks();
    }

    [Theory]
    [InlineData(EmptyString)]
    [InlineData(Whitespace)]
    [InlineData(TestSegmentName1)]
    public void ContainsSegmentWhenSegmentNameIsEmptyWhitespaceOrNotFound_ShouldReturnFalse(string segmentName)
    {
        // Arrange
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.ContainsSegment(segmentName);

        // Assert
        actual
            .Should()
            .BeFalse();
    }

    [Fact]
    public void ContainsSegmentWhenSegmentNameIsNull_ShouldReturnFalse()
    {
        // Arrange
        string segmentName = null!;
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.ContainsSegment(segmentName);

        // Assert
        actual
            .Should()
            .BeFalse();
    }

    [Fact]
    public void CreateSegmentManagerWithNullLogger_ShouldThrowException()
    {
        // Arrange
        ILogger logger = null!;
        string expected = GetNullDependencyMessage(nameof(SegmentManager), nameof(ILogger), nameof(logger));

        // Act
        void action() => _ = new SegmentManager(logger);

        // Assert
        AssertException<ArgumentNullException>(action, expected);
    }

    [Fact]
    public void CreateSegmentManagerWithValidDependencies_ShouldSucceed()
    {
        // Act
        SegmentManager actual = GetSegmentManager();

        // Assert
        actual
            .Should()
            .NotBeNull();
    }

    [Fact]
    public void GetControlItemWhenSegmentNameExists_ShouldReturnControlItem()
    {
        // Arrange
        ControlItem newControlItem = _testControlItem1 with
        {
        };
        ControlItem expected = _testControlItem1 with
        {
        };
        string message = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(newControlItem);

        // Act
        ControlItem? actual = manager.GetControlItem(TestSegmentName1);

        // Assert
        actual
            .Should()
            .NotBeNull()
            .And
            .Be(expected);
        VerifyMocks();
    }

    [Theory]
    [InlineData(EmptyString)]
    [InlineData(Whitespace)]
    public void GetControlItemWhenSegmentNameIsEmptyOrWhitespace_ShouldLogErrorMessageAndReturnNull(string segmentName)
    {
        // Arrange
        string message = GetMessage(MsgAttemptToRetrieveControlItemForInvalidSegmentName);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        ControlItem? controlItem = manager.GetControlItem(segmentName);

        // Assert
        controlItem
            .Should()
            .BeNull();
        VerifyMocks();
    }

    [Fact]
    public void GetControlItemWhenSegmentNameIsNull_ShouldLogErrorMessageAndReturnNull()
    {
        // Arrange
        string segmentName = null!;
        string message = GetMessage(MsgAttemptToRetrieveControlItemForInvalidSegmentName);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        ControlItem? controlItem = manager.GetControlItem(segmentName);

        // Assert
        controlItem
            .Should()
            .BeNull();
        VerifyMocks();
    }

    [Fact]
    public void GetControlItemWhenSegmentNameNotFound_ShouldLogErrorMessageAndReturnNull()
    {
        // Arrange
        string message = GetMessage(MsgAttemptToRetrieveControlItemForNonExistingSegment, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        ControlItem? controlItem = manager.GetControlItem(TestSegmentName1);

        // Assert
        controlItem
            .Should()
            .BeNull();
        VerifyMocks();
    }

    [Fact]
    public void GetTextItemsWhenSegmentDoesNotExist_ShouldLogErrorMessageAndReturnEmptyCollection()
    {
        // Arrange
        string message = GetMessage(MsgAttemptToRetrieveTextItemsForNonExistingSegment, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        IEnumerable<TextItem> actual = manager.GetTextItems(TestSegmentName1);

        // Assert
        actual
            .Should()
            .BeEmpty();
        VerifyMocks();
    }

    [Fact]
    public void GetTextItemsWhenSegmentExists_ShouldReturnTextItems()
    {
        // Arrange
        ControlItem controlItem = _testControlItem1 with
        {
        };
        TextItem textItem1 = new(0, true, false, "text1");
        TextItem textItem2 = new(1, true, false, "text2");
        List<TextItem> expected = [textItem1, textItem2];
        string message = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem);
        _ = manager.AddTextItem(TestSegmentName1, textItem1);
        _ = manager.AddTextItem(TestSegmentName1, textItem2);

        // Act
        IEnumerable<TextItem> actual = manager.GetTextItems(TestSegmentName1);

        // Assert
        actual
            .Should()
            .BeEqualTo(expected);
        VerifyMocks();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(EmptyString)]
    [InlineData(Whitespace)]
    public void GetTextItemsWhenSegmentNameIsNullEmptyOrWhitespace_ShouldLogErrorMessageAndReturnEmptyCollection(string? segmentName)
    {
        // Arrange
        string message = GetMessage(MsgAttemptToRetrieveTextItemsForInvalidSegmentName);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        IEnumerable<TextItem> actual = manager.GetTextItems(segmentName!);

        // Assert
        actual
            .Should()
            .BeEmpty();
        VerifyMocks();
    }

    [Fact]
    public void Initialize_ShouldClearAllSegmentsFromTheControlItemsAndTextItemsDictionaries()
    {
        // Arrange
        ControlItem controlItem1 = _testControlItem1 with
        {
        };
        ControlItem controlItem2 = _testControlItem2 with
        {
        };
        TextItem textItem1 = new(6, false, false, "text1");
        TextItem textItem2 = new(4, true, false, "text2");
        string message1 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        string message2 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName2);
        string message3 = GetMessage(MsgAttemptToRetrieveTextItemsForNonExistingSegment, TestSegmentName1);
        string message4 = GetMessage(MsgAttemptToRetrieveTextItemsForNonExistingSegment, TestSegmentName2);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message2))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message3))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, message4))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem1);
        _ = manager.AddControlItem(controlItem2);
        _ = manager.AddTextItem(TestSegmentName1, textItem1);
        _ = manager.AddTextItem(TestSegmentName2, textItem2);

        // Act
        manager.Initialize();
        IEnumerable<TextItem> textItems1 = manager.GetTextItems(TestSegmentName1);
        IEnumerable<TextItem> textItems2 = manager.GetTextItems(TestSegmentName2);

        // Assert
        manager.ContainsSegment(TestSegmentName1)
            .Should()
            .BeFalse();
        manager.ContainsSegment(TestSegmentName2)
            .Should()
            .BeFalse();
        textItems1
            .Should()
            .BeEmpty();
        textItems2
            .Should()
            .BeEmpty();
        VerifyMocks();
    }

    [Fact]
    public void IsEmptySegmentWhenSegmentHasNoTextItems_ShouldReturnTrue()
    {
        // Arrange
        ControlItem controlItem = _testControlItem1 with
        {
        };
        string message = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem);

        // Act
        bool actual = manager.IsEmptySegment(TestSegmentName1);

        // Assert
        actual
            .Should()
            .BeTrue();
        VerifyMocks();
    }

    [Fact]
    public void IsEmptySegmentWhenSegmentHasTextItems_ShouldReturnFalse()
    {
        // Arrange
        ControlItem controlItem = _testControlItem1 with
        {
        };
        TextItem textItem = new(-1, true, false, "text");
        string message = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem);
        _ = manager.AddTextItem(TestSegmentName1, textItem);

        // Act
        bool actual = manager.IsEmptySegment(TestSegmentName1);

        // Assert
        actual
            .Should()
            .BeFalse();
        VerifyMocks();
    }

    [Fact]
    public void IsEmptySegmentWhenSegmentIsNotDefined_ShouldReturnTrue()
    {
        // Arrange
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.IsEmptySegment(TestSegmentName1);

        // Assert
        actual
            .Should()
            .BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(EmptyString)]
    [InlineData(Whitespace)]
    public void IsEmptySegmentWhenSegmentNameIsNullEmptyOrWhitespace_ShouldReturnTrue(string? segmentName)
    {
        // Arrange
        SegmentManager manager = GetSegmentManager();

        // Act
        bool actual = manager.IsEmptySegment(segmentName!);

        // Assert
        actual
            .Should()
            .BeTrue();
    }

    [Fact]
    public void ResetAllSegmentsWhenNoSegmentsDefined_ShouldDoNothing()
    {
        // Arrange
        SegmentManager manager = GetSegmentManager();

        // Act
        manager.ResetAllSegments();

        // Assert
        GetMock<ILogger>()
            .VerifyNoOtherCalls();
    }

    [Fact]
    public void ResetAllSegmentsWhenSegmentsAreDefined_ShouldResetAllSegmentsAndLogMessage()
    {
        // Arrange
        ControlItem controlItem1 = _testControlItem1 with
        {
            IsFirstTime = false
        };
        ControlItem controlItem2 = _testControlItem2 with
        {
            IsFirstTime = false
        };
        string message1 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        string message2 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName2);
        string message3 = GetMessage(MsgAllSegmentsHaveBeenReset);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message2))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, OperationType.Reset, message3))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem1);
        _ = manager.AddControlItem(controlItem2);

        // Act
        manager.ResetAllSegments();

        // Assert
        manager.GetControlItem(TestSegmentName1)!.IsFirstTime
            .Should()
            .BeTrue();
        manager.GetControlItem(TestSegmentName2)!.IsFirstTime
            .Should()
            .BeTrue();
        VerifyMocks();
    }

    [Fact]
    public void ResetSegmentWhenSegmentDoesNotExist_ShouldLogErrorMessage()
    {
        // Arrange
        string message = GetMessage(MsgAttemptToResetNonExistingSegment, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, OperationType.Reset, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        manager.ResetSegment(TestSegmentName1);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ResetSegmentWhenSegmentExists_ShouldResetSegmentAndLogMessage()
    {
        // Arrange
        ControlItem controlItem = _testControlItem1 with
        {
            IsFirstTime = false
        };
        string message1 = GetMessage(MsgSegmentHasBeenAdded, TestSegmentName1);
        string message2 = GetMessage(MsgSegmentHasBeenReset, TestSegmentName1);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, message1))
            .Verifiable(Times.Once);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Information, OperationType.Reset, message2))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();
        _ = manager.AddControlItem(controlItem);

        // Act
        manager.ResetSegment(TestSegmentName1);

        // Assert
        manager.GetControlItem(TestSegmentName1)!.IsFirstTime
            .Should()
            .BeTrue();
        VerifyMocks();
    }

    [Theory]
    [InlineData(EmptyString)]
    [InlineData(Whitespace)]
    public void ResetSegmentWhenSegmentNameIsEmptyOrWhitespace_ShouldLogErrorMessage(string segmentName)
    {
        // Arrange
        string message = GetMessage(MsgAttemptToResetNonExistingSegment, segmentName);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, OperationType.Reset, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        manager.ResetSegment(segmentName);

        // Assert
        VerifyMocks();
    }

    [Fact]
    public void ResetSegmentWhenSegmentNameIsNull_ShouldLogErrorMessage()
    {
        // Arrange
        string segmentName = null!;
        string message = GetMessage(MsgAttemptToResetNonExistingSegment, NullStringValue);
        GetMock<ILogger>()
            .Setup(x => x.Log(LogSeverity.Error, OperationType.Reset, message))
            .Verifiable(Times.Once);
        SegmentManager manager = GetSegmentManager();

        // Act
        manager.ResetSegment(segmentName);

        // Assert
        VerifyMocks();
    }

    private SegmentManager GetSegmentManager() => new(GetMock<ILogger>().Object);
}