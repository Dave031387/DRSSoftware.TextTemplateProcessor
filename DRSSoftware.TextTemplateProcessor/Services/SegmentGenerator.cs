namespace DRSSoftware.TextTemplateProcessor.Services;

/// <summary>
/// The <see cref="SegmentGenerator"/> class is used to generate the text lines for a given segment
/// from the text template file.
/// </summary>
internal class SegmentGenerator : DependencyCheckerBase, ISegmentGenerator
{
    /// <summary>
    /// Stack used to save the current state of this <see cref="SegmentGenerator"/> object while a
    /// pad segment is being generated.
    /// </summary>
    private static readonly Stack<SegmentGeneratorState> _segmentGeneratorStates = [];

    /// <summary>
    /// A string literal value that is set to " pad" if a pad segment is being generated, or to an
    /// empty string if the current segment is not a pad segment.
    /// </summary>
    private string _padLiteral = string.Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="SegmentGenerator"/> class.
    /// </summary>
    /// <param name="generatedFileService">
    /// A reference to the generated file service.
    /// </param>
    /// <param name="indentProcessor">
    /// A reference to the indent processor service.
    /// </param>
    /// <param name="locater">
    /// A reference to the locater service.
    /// </param>
    /// <param name="logger">
    /// A reference to the logger service.
    /// </param>
    /// <param name="segmentManager">
    /// A reference to the segment manager service.
    /// </param>
    /// <param name="tokenTranslator">
    /// A reference to the token translator service.
    /// </param>
    internal SegmentGenerator(IGeneratedFileService generatedFileService,
                              IIndentProcessor indentProcessor,
                              ILocater locater,
                              ILogger logger,
                              ISegmentManager segmentManager,
                              ITokenTranslator tokenTranslator)
    {
        GeneratedFileService = NullDependencyCheck(generatedFileService, nameof(generatedFileService));
        IndentProcessor = NullDependencyCheck(indentProcessor, nameof(indentProcessor));
        Locater = NullDependencyCheck(locater, nameof(locater));
        Logger = NullDependencyCheck(logger, nameof(logger));
        SegmentManager = NullDependencyCheck(segmentManager, nameof(segmentManager));
        TokenTranslator = NullDependencyCheck(tokenTranslator, nameof(tokenTranslator));
        ControlItem = new(string.Empty, 0, 0, string.Empty);
        CurrentSegmentName = string.Empty;
        TextItems = [];
    }

    /// <summary>
    /// Gets or sets a reference to the <see cref="ControlItem"/> object pertaining to the given
    /// segment to be generated.
    /// </summary>
    private ControlItem ControlItem
    {
        get;
        set;
    }

    /// <summary>
    /// Gets or sets the name of the current segment being generated.
    /// </summary>
    private string CurrentSegmentName
    {
        get;
        set;
    }

    /// <summary>
    /// Gets a reference to the generated file service.
    /// </summary>
    private IGeneratedFileService GeneratedFileService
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
    /// Gets or sets a value indicating whether the current segment has been successfully generated.
    /// </summary>
    private bool IsSegmentGenerated
    {
        get;
        set;
    }

    /// <summary>
    /// Gets a reference to the locater service.
    /// </summary>
    private ILocater Locater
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
    /// Gets a reference to the segment manager service.
    /// </summary>
    private ISegmentManager SegmentManager
    {
        get;
        init;
    }

    /// <summary>
    /// Gets or sets a reference to the list of <see cref="TextItem"/> objects pertaining to the
    /// given segment to be generated.
    /// </summary>
    private IEnumerable<TextItem> TextItems
    {
        get;
        set;
    }

    /// <summary>
    /// Gets a reference to the token translator service.
    /// </summary>
    private ITokenTranslator TokenTranslator
    {
        get;
        init;
    }

    /// <summary>
    /// Generates the text lines for the given segment from the text template file.
    /// </summary>
    /// <param name="segmentName">
    /// The name of the segment to be generated.
    /// </param>
    /// <param name="tokenNameValuePairs">
    /// A dictionary of token name/value pairs to be used in replacing the tokens in the text lines
    /// belonging to the given segment with their corresponding values.
    /// </param>
    public void Generate(string segmentName, Dictionary<string, string>? tokenNameValuePairs = null)
    {
        try
        {
            Logger.PushOperationType(OperationType.Generating);
            Generate(segmentName, false, tokenNameValuePairs);
        }
        catch (Exception ex)
        {
            string message = GetMessage(MsgUnableToGenerateSegment, CurrentSegmentName, ex.Message);
            Logger.Log(LogSeverity.Error, message);
        }
        finally
        {
            Logger.PopOperationType();
        }
    }

    /// <summary>
    /// Resets the IsFirstTime flag for the given segment name. Or, if no segment name was given,
    /// resets the IsFirstTime flags of all segments in the control item dictionary.
    /// </summary>
    /// <param name="segmentName">
    /// The name of the segment that is to be reset. Or, <see langword="null"/> if all segments are
    /// to be reset.
    /// </param>
    public void Reset(string? segmentName = null)
    {
        if (segmentName is null)
        {
            SegmentManager.ResetAllSegments();
        }
        else
        {
            SegmentManager.ResetSegment(segmentName);
        }
    }

    /// <summary>
    /// Adjusts the tab size based on the value that was specified on the segment header in the text
    /// template file.
    /// </summary>
    /// <remarks>
    /// The current tab size is saved so that it can be restored after the segment has been generated.
    /// </remarks>
    private void AdjustTabSize()
    {
        int tabSize = ControlItem.TabSize;

        if (tabSize is not 0)
        {
            IndentProcessor.PushTabSize(tabSize);
        }
    }

    /// <summary>
    /// Prepares this <see cref="SegmentGenerator"/> object for generating the specified segment.
    /// </summary>
    /// <param name="segmentName">
    /// The name of the segment to be generated.
    /// </param>
    /// <param name="isPadSegment">
    /// A value indicating whether or not the specified segment is a pad segment.
    /// </param>
    /// <param name="tokenNameValuePairs">
    /// A dictionary of token name/value pairs to be used in replacing the tokens in the text lines
    /// belonging to the given segment with their corresponding values.
    /// </param>
    private void Generate(string segmentName, bool isPadSegment, Dictionary<string, string>? tokenNameValuePairs = null)
    {
        _padLiteral = isPadSegment ? PadLiteral : string.Empty;
        CurrentSegmentName = segmentName ?? string.Empty;
        Locater.CurrentLocationName = CurrentSegmentName;
        Locater.LineNumber = 0;
        IsSegmentGenerated = false;

        if (SegmentCanBeGenerated(segmentName))
        {
            string message = GetMessage(MsgGeneratingSegment, CurrentSegmentName, _padLiteral);
            Logger.Log(LogSeverity.Information, message);

            if (TrySetupGenerator(tokenNameValuePairs))
            {
                GenerateSegment();
            }

            message = IsSegmentGenerated
                ? GetMessage(MsgSegmentHasBeenGenerated, CurrentSegmentName, _padLiteral)
                : GetMessage(MsgSegmentGenerationTerminated, CurrentSegmentName, _padLiteral);
            Logger.Log(LogSeverity.Information, message);
        }
    }

    /// <summary>
    /// Checks to see if the current segment specifies a pad segment, and, if so, generates the pad segment.
    /// </summary>
    private void GeneratePadSegment()
    {
        if (ControlItem.ShouldGeneratePadSegment)
        {
            SaveCurrentState();

            try
            {
                Generate(ControlItem.PadSegment, true);
            }
            catch (Exception ex)
            {
                string message = GetMessage(MsgExceptionThrownWhenGeneratingSegment, CurrentSegmentName, PadLiteral, ex.Message);
                Logger.Log(LogSeverity.Error, message);
                message = GetMessage(MsgSegmentGenerationTerminated, CurrentSegmentName, PadLiteral);
                Logger.Log(LogSeverity.Information, message);
            }
            finally
            {
                RestoreCurrentState();
                IsSegmentGenerated = false;
            }
        }
    }

    /// <summary>
    /// Generates the text lines for the current segment. The pad segment is also generated, if applicable.
    /// </summary>
    private void GenerateSegment()
    {
        AdjustTabSize();

        try
        {
            GeneratePadSegment();
            GenerateTextLines();
            IsSegmentGenerated = true;
        }
        catch (Exception ex)
        {
            string message = GetMessage(MsgExceptionThrownWhenGeneratingSegment, CurrentSegmentName, _padLiteral, ex.Message);
            Logger.Log(LogSeverity.Error, message);
        }
        finally
        {
            RestoreTabSize();
        }
    }

    /// <summary>
    /// Adds the text line from the given <see cref="TextItem"/> object to the generated text file
    /// after replacing all tokens with their corresponding values and adding the proper amount of
    /// indentation to the beginning of the text line.
    /// </summary>
    /// <param name="textItem">
    /// The <see cref="TextItem"/> object containing the details for the text line that is to be generated.
    /// </param>
    private void GenerateTextLine(TextItem textItem)
    {
        int indent;

        if (ControlItem.IsFirstTime)
        {
            indent = IndentProcessor.GetFirstTimeIndent(ControlItem.FirstTimeIndent, textItem);
            ControlItem.IsFirstTime = false;
        }
        else
        {
            indent = IndentProcessor.GetIndent(textItem);
        }

        string pad = new(' ', indent);
        string text = TokenTranslator.ReplaceTokens(textItem.Text);
        GeneratedFileService.AddText(pad + text);
    }

    /// <summary>
    /// Generates all of the text lines for the current segment from the text template file.
    /// </summary>
    private void GenerateTextLines()
    {
        foreach (TextItem textItem in TextItems)
        {
            Locater.LineNumber++;
            GenerateTextLine(textItem);
        }
    }

    /// <summary>
    /// Restores the state of this <see cref="SegmentGenerator"/> object after having generated a
    /// pad segment.
    /// </summary>
    private void RestoreCurrentState()
    {
        if (_segmentGeneratorStates.Count > 0)
        {
            SegmentGeneratorState segmentGeneratorState = _segmentGeneratorStates.Pop();
            ControlItem = segmentGeneratorState.ControlItem;
            TextItems = segmentGeneratorState.TextItems;
            _padLiteral = segmentGeneratorState.PadLiteral;
        }

        CurrentSegmentName = ControlItem.SegmentName;
        IndentProcessor.RestoreCurrentState();
        Locater.CurrentLocationName = CurrentSegmentName;
        Locater.LineNumber = 0;
    }

    /// <summary>
    /// Restores the original tab size value after generating a segment from the text template file.
    /// </summary>
    private void RestoreTabSize()
    {
        if (ControlItem.TabSize is not 0)
        {
            IndentProcessor.PopTabSize();
        }
    }

    /// <summary>
    /// Saves the current state of this <see cref="SegmentGenerator"/> object prior to generating a
    /// pad segment.
    /// </summary>
    private void SaveCurrentState()
    {
        SegmentGeneratorState segmentGeneratorState = new(ControlItem, TextItems, _padLiteral);
        _segmentGeneratorStates.Push(segmentGeneratorState);
        IndentProcessor.SaveCurrentState();
    }

    /// <summary>
    /// Determines whether or not the given segment is valid and can be generated.
    /// </summary>
    /// <param name="segmentName">
    /// The name of the segment to be generated.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the given segment is valid and can be generated; otherwise, <see langword="false"/>
    /// </returns>
    private bool SegmentCanBeGenerated(string? segmentName)
    {
        string message;

        if (string.IsNullOrWhiteSpace(segmentName))
        {
            Locater.CurrentLocationName = InvalidName;
            message = GetMessage(MsgSegmentNameIsNullOrWhitespace);
        }
        else if (SegmentManager.IsSegmentDictionaryEmpty)
        {
            message = GetMessage(MsgAttemptToGenerateSegmentBeforeItWasLoaded, segmentName);
        }
        else if (!SegmentManager.ContainsSegment(segmentName))
        {
            message = GetMessage(MsgUnknownSegmentName, segmentName);
        }
        else if (SegmentManager.IsEmptySegment(segmentName))
        {
            message = GetMessage(MsgSegmentHasNoTextLines, segmentName, _padLiteral);
        }
        else
        {
            return true;
        }

        Logger.Log(LogSeverity.Error, message);
        return false;
    }

    /// <summary>
    /// Tries to setup this <see cref="SegmentGenerator"/> object to prepare it for generating the
    /// current segment from the text template file.
    /// </summary>
    /// <param name="tokenNameValuePairs">
    /// A dictionary of token name/value pairs to be used in replacing the tokens in the text lines
    /// belonging to the current segment with their corresponding values.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the setup process was successful; otherwise, <see langword="false"/>
    /// </returns>
    private bool TrySetupGenerator(Dictionary<string, string>? tokenNameValuePairs = null)
    {
        ControlItem? controlItem = SegmentManager.GetControlItem(CurrentSegmentName);

        if (controlItem is null)
        {
            string message = GetMessage(MsgUnableToRetrieveControlItem, CurrentSegmentName, _padLiteral);
            Logger.Log(LogSeverity.Error, message);
            return false;
        }

        ControlItem = controlItem;
        TextItems = SegmentManager.GetTextItems(CurrentSegmentName);

        if (tokenNameValuePairs is not null)
        {
            TokenTranslator.LoadTokenValues(tokenNameValuePairs);
        }

        return true;
    }

    /// <summary>
    /// A record that is used to save the current state of the <see cref="SegmentGenerator"/> object.
    /// </summary>
    /// <param name="ControlItem">
    /// The current ControlItem object owned by the <see cref="SegmentGenerator"/> object.
    /// </param>
    /// <param name="TextItems">
    /// The current list of TextItem objects owned by the <see cref="SegmentGenerator"/> object.
    /// </param>
    /// <param name="PadLiteral">
    /// The current value of the pad literal for the <see cref="SegmentGenerator"/> object.
    /// </param>
    private record SegmentGeneratorState(ControlItem ControlItem, IEnumerable<TextItem> TextItems, string PadLiteral)
    {
    }
}