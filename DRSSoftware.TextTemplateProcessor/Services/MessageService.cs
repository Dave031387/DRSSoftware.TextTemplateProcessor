namespace DRSSoftware.TextTemplateProcessor.Services;

/// <summary>
/// The <see cref="MessageService"/> static class for formatting and delivering messages to the rest
/// of the application.
/// </summary>
internal static class MessageService
{
    internal const string MsgAllSegmentsHaveBeenReset = "All segments have been reset.";
    internal const string MsgAttemptingToReadFile = "Attempting to read text template file: {0}";
    internal const string MsgAttemptToAddDuplicateSegmentName = "Segment name {0} appears more than once in the template file. Only the first occurrence will be used.";
    internal const string MsgAttemptToAddTextItemForNonExistingSegment = "An attempt was made to add a text item for segment {0}. That segment doesn't exist in the control dictionary.";
    internal const string MsgAttemptToGenerateSegmentBeforeItWasLoaded = "An attempt was made to generate segment {0} before the template file was loaded.";
    internal const string MsgAttemptToResetNonExistingSegment = "An attempt was made to reset segment {0} which doesn't exist.";
    internal const string MsgAttemptToRetrieveControlItemForInvalidSegmentName = "The segment name used to retrieve the control item must not be null, empty, or whitespace.";
    internal const string MsgAttemptToRetrieveControlItemForNonExistingSegment = "An attempt was made to retrieve the control item for segment {0}, but that segment doesn't exist.";
    internal const string MsgAttemptToRetrieveTextItemsForInvalidSegmentName = "The segment name used to retrieve the text items must not be null, empty, or whitespace.";
    internal const string MsgAttemptToRetrieveTextItemsForNonExistingSegment = "An attempt was made to retrieve the text items for segment {0}, but that segment wasn't found.";
    internal const string MsgClearTheOutputDirectory = "\nCONFIRM: Do you want to clear the contents of the following directory? {0}";
    internal const string MsgCombinePathsArgument1IsNull = "The first argument passed to {0} must not be null.";
    internal const string MsgCombinePathsArgument2IsNull = "The second argument passed to {0} must not be null.";
    internal const string MsgContinuationPrompt = "Press [ENTER] to continue...";
    internal const string MsgControlItemSegmentNameNullOrWhitespace = $"The SegmentName property of the {nameof(ControlItem)} object must not be null, empty, or whitespace.";
    internal const string MsgDelimiterEscapeMustBeSingleCharacter = "The token delimiter escape value specified on the file header must be a single character.";
    internal const string MsgDependencyIsNull = "The {1} dependency object passed to the {0} class should not be null.";
    internal const string MsgDirectoryNotFound = "The specified directory was not found. Directory path: {0}";
    internal const string MsgDirectoryPathIsEmptyOrWhitespace = "The directory path must not be empty or contain only whitespace.";
    internal const string MsgDynamicallyGeneratedAssembliesNotSupported = "Dynamically-generated assemblies are not supported by the Text Template Processor.";
    internal const string MsgErrorCount = "  Errors: {0}";
    internal const string MsgErrorWhenClearingOutputDirectory = "An unexpected error occurred while trying to clear the output directory. {0}";
    internal const string MsgErrorWhenCreatingOutputDirectory = "An unexpected error occurred when creating the output directory. {0}";
    internal const string MsgErrorWhenLocatingSolutionDirectory = "An unexpected error occurred while trying to locate the solution directory. {0}";
    internal const string MsgErrorWhileConstructingFilePath = "An error occurred when trying to construct the output file path. {0}";
    internal const string MsgExceptionThrownWhenGeneratingSegment = "An unexpected exception was thrown while generating{1} segment {0}. Reason: {2}";
    internal const string MsgFileHeaderHasNoOptions = "The file header has no options specified and will therefore be ignored.";
    internal const string MsgFileHeaderMustComeFirst = "The file header must appear before the first segment header and any segment text lines. It will be ignored.";
    internal const string MsgFileNotFound = "The specified file was not found. Full file path: {0}";
    internal const string MsgFilePathIsEmptyOrWhitespace = "The file path must not be empty or contain only whitespace.";
    internal const string MsgFileSuccessfullyRead = "The text template file has been successfully read. Total line count: {0}";
    internal const string MsgFirstTimeIndentHasBeenTruncated = "The calculated first time indent for segment {0} went negative. It will be set to zero.";
    internal const string MsgFirstTimeIndentIsInvalid = $"The {FirstTimeIndentOption} option value specified on the {{0}} segment header must be a number between {{2}} and {{3}} but the specified value was {{1}}.";
    internal const string MsgFirstTimeIndentOnPadSegment = "The first time indent specified for pad segment {0} has no meaning for pad segments and will be ignored.";
    internal const string MsgFirstTimeIndentSetToZero = $"A {FirstTimeIndentOption} option value of zero was specified on the {{0}} segment header. This value disables the first time indent processing for the segment.";
    internal const string MsgFoundDuplicateFileHeaderOption = "The option \"{0}\" appears more than once on the file header. Only the first occurrence will be used.";
    internal const string MsgFoundDuplicateSegmentHeaderOption = "The option \"{1}\" appears more than once on the {0} segment header. Only the first occurrence will be used.";
    internal const string MsgFoundSolutionDirectoryPath = "The solution directory path was determined to be: {0}";
    internal const string MsgFourthCharacterMustBeBlank = "The following template line will be discarded because it isn't at least {1} characters long or it doesn't contain a space in column {1}: \"{0}\"";
    internal const string MsgFullPathCannotBeDetermined = "The full path can't be determined because the solution directory path is unknown.";
    internal const string MsgGeneratedTextHasBeenReset = "The generated text cache for template file \"{0}\" has been reset.";
    internal const string MsgGeneratedTextIsEmpty = "The generated text is empty. The output file will not be written to.";
    internal const string MsgGeneratedTextIsNull = "Unable to write to the output file because the generated text is null.";
    internal const string MsgGeneratedTextNotWritten = "A request has been made to clear the generated text before it has been written to an output file.";
    internal const string MsgGeneratingSegment = "Generating{1} segment {0}.";
    internal const string MsgIndentValueMustBeValidNumber = "The specified indent value \"{0}\" is not a valid integer value.";
    internal const string MsgIndentValueOutOfRange = "The indent value must be a number between {1} and {2} but the specified value was {0}.";
    internal const string MsgInvalidControlCode = "The following template line doesn't begin with a valid control code and will be discarded: \"{0}\"";
    internal const string MsgInvalidDirectoryCharacters = "The directory path contains invalid characters.";
    internal const string MsgInvalidFileHeaderTabSizeOption = $"The {TabSizeOption} option value \"{{0}}\" specified on the file header is invalid. The default value {{1}} will be used instead.";
    internal const string MsgInvalidFileNameCharacters = "The file name contains invalid characters.";
    internal const string MsgInvalidFormOfOption = "Header options must follow the form \"option=value\" with no intervening spaces. Found \"{1}\" on the {0}.";
    internal const string MsgInvalidPadSegmentName = $"\"{{1}}\" is not a valid name for the {PadSegmentNameOption} option on the {{0}} segment header. It will be ignored.";
    internal const string MsgInvalidSegmentHeaderTabSizeOption = $"The {TabSizeOption} option value \"{{1}}\" specified on the {{0}} segment header is invalid and will be ignored.";
    internal const string MsgInvalidSegmentName = "The value \"{0}\" specified for the name on the segment header is not a valid segment name. The segment will be ignored.";
    internal const string MsgInvalidTokenDelimitersSpecifiedOnFileHeader = "One or more errors were found with the token delimiter values specified on the file header. The default token delimiter values will be used instead.";
    internal const string MsgLeftIndentHasBeenTruncated = "The calculated line indent for segment {0} went negative. It will be set to zero.";
    internal const string MsgLoadingTemplateFile = "Loading template file \"{0}\"";
    internal const string MsgMissingDirectoryPath = "The specified file path doesn't contain a valid directory path.";
    internal const string MsgMissingFileName = "The file name is missing from the file path.";
    internal const string MsgMissingSegmentHeaderForText = "The text line from the text template file will be discarded because no segment header was found.";
    internal const string MsgMissingTokenEndDelimiter = "A token start delimiter has been found but there are no more end delimiters. All remaining start delimiters will be escaped.";
    internal const string MsgMissingTokenName = "Found token start and end delimiters with no token name between them. The token will be ignored.";
    internal const string MsgMissingTokenStartDelimiter = "A token end delimiter has been found but there are no more start delimiters. All remaining end delimiters will be escaped.";
    internal const string MsgMoreTextAddedAfterFileWasWritten = "More text has been added to the generated text after the output file has already been written.";
    internal const string MsgMoreThanOneFileHeader = "The text template file has more than one file header line. Only the first one will be used.";
    internal const string MsgMultipleLevelsOfPadSegments = "Segment {1} which was specified as a pad segment for segment {0} also specifies its own pad segment. Nested levels of pad segments are not allowed.";
    internal const string MsgNewTabSizeValueSet = "The tab size value has been changed from {0} to {1}.";
    internal const string MsgNewTokenDelimiterValuesSet = "The token delimiters have been set to new values. Start delimiter: \"{0}\"; End delimiter: \"{1}\"; Escape character: \"{2}\"";
    internal const string MsgNextLoadRequestBeforeFirstIsWritten = "Template file \"{0}\" is being loaded before any output was written for template file \"{1}\"";
    internal const string MsgNoTextLinesFollowingSegmentHeader = "Segment {0} will be ignored because there are no valid text lines following the segment header.";
    internal const string MsgNoValidSegmentsFound = "There were no valid segments found in the text template file. There is nothing to generate.";
    internal const string MsgNullDirectoryPath = "The directory path must not be null.";
    internal const string MsgNullFilePath = "The file path must not be null.";
    internal const string MsgOptionNameMustPrecedeEqualsSign = "An option name must appear immediately before the equals sign with no intervening spaces on the {0}.";
    internal const string MsgOptionValueMustFollowEqualsSign = "The value for the {1} option must appear immediately after the equals sign with no intervening spaces on the {0}.";
    internal const string MsgOutputDirectoryCleared = "The output directory has been cleared.";
    internal const string MsgOutputDirectoryNotSet = "The output file can't be written because the output directory hasn't been set.";
    internal const string MsgOutputFileSuccessfullyCreated = "{0} generated text lines were successfully written to the output file.";
    internal const string MsgOutputFileWillBeOverwritten = "The output file already exists and will be overwritten.";
    internal const string MsgPadSegmentMustBeDefinedEarlier = "The pad segment name {1} referenced by segment {0} must be defined earlier in the template file. The pad segment will be ignored.";
    internal const string MsgPadSegmentNameSameAsSegmentName = "The pad segment name and segment header name for segment {0} are identical. The pad segment name will be ignored.";
    internal const string MsgParsingCompletedSuccessfully = "Parsing of file \"{0}\" has completed successfully.";
    internal const string MsgPathIsNotRooted = "Expected a rooted path, but found \"{0}\"";
    internal const string MsgProcessingSummary = "Processing summary:";
    internal const string MsgRootPathIsNull = "The root directory path must not be null.";
    internal const string MsgSegmentGenerationTerminated = "The generation of{1} segment {0} has been terminated due to errors.";
    internal const string MsgSegmentHasBeenAdded = "Segment {0} has been added to the control dictionary.";
    internal const string MsgSegmentHasBeenGenerated = "Generation of{1} segment {0} has completed successfully.";
    internal const string MsgSegmentHasBeenReset = "Segment {0} has been reset.";
    internal const string MsgSegmentHasNoTextLines = "Unable to generate{1} segment {0} because the segment has no valid text lines.";
    internal const string MsgSegmentNameIsMissing = "The segment header must contain a valid segment name starting in column {0}. The segment will be ignored.";
    internal const string MsgSegmentNameIsNullOrWhitespace = "Segment generation failed because the segment name given was null, empty or whitespace.";
    internal const string MsgSegmentWillBeRemoved = "Segment {0} will be removed from the control dictionary.";
    internal const string MsgStartingToParseFile = "Starting to parse template file \"{0}\"";
    internal const string MsgTabSizeHasBeenReset = "The tab size value has been reset from {0} back to {1}.";
    internal const string MsgTabSizeTooLarge = "The requested tab size {0} is too large. The maximum value {1} will be used.";
    internal const string MsgTabSizeTooSmall = "The requested tab size {0} is too small. The minimum value {1} will be used.";
    internal const string MsgTabSizeValueMustBeValidNumber = "The specified tab size value \"{0}\" is not a valid integer value.";
    internal const string MsgTabSizeValueOutOfRange = "The tab size must be an integer between {1} and {2}, but the specified value was {0}.";
    internal const string MsgTemplateFileCouldNotBeRead = "The template file could not be read. Reason: {0}";
    internal const string MsgTemplateFileIsEmpty = "This template file \"{0}\" is empty, or an error occurred while reading the file. There is nothing to parse.";
    internal const string MsgTemplateFilePathNotSet = "Unable to load the template file because a valid file path has not been set.";
    internal const string MsgTemplateHasBeenReset = "The environment for template file \"{0}\" has been reset.";
    internal const string MsgTextItemSegmentNameInvalid = $"The segment name associated with the {nameof(TextItem)} object must not be null, empty, or whitespace.";
    internal const string MsgTextItemTextIsNull = $"The Text property of the {nameof(TextItem)} object must not be null.";
    internal const string MsgTextLineDiscardedDueToError = "The text line will be discarded due to the issue mentioned above.";
    internal const string MsgTextLineHasInvalidSegmentHeader = "The text line will be discarded because the segment header was invalid.";
    internal const string MsgTokenDictionaryContainsInvalidTokenName = "Attempted to assign a replacement value to a token having an invalid name \"{1}\" for segment {0}. The token will be ignored.";
    internal const string MsgTokenDictionaryIsEmpty = "An empty token dictionary was supplied for segment {0}.";
    internal const string MsgTokenDictionaryIsNull = "A null token dictionary was supplied for segment {0}.";
    internal const string MsgTokenEndAndTokenEscapeAreSame = "The token end delimiter \"{0}\" must not be the same as the same as the token escape character '{1}'.";
    internal const string MsgTokenEndDelimiterIsEmpty = "The token end delimiter must not be empty or whitespace.";
    internal const string MsgTokenEndDelimiterIsNull = "The token end delimiter must not be null.";
    internal const string MsgTokenEndDelimiterWillBeEscaped = "An issue has been detected with a token end delimiter. The delimiter will be escaped.";
    internal const string MsgTokenHasInvalidName = "Found a token with an invalid name: \"{0}\". It will be ignored.";
    internal const string MsgTokenNameNotFound = "The token name \"{1}\" in segment {0} wasn't found in the token dictionary. The token placeholder will be output as is.";
    internal const string MsgTokenStartAndTokenEndAreSame = "The token start delimiter \"{0}\" must not be the same as the same as the token end delimiter \"{1}\".";
    internal const string MsgTokenStartAndTokenEscapeAreSame = "The token start delimiter \"{0}\" must not be the same as the same as the token escape character '{1}'.";
    internal const string MsgTokenStartDelimiterIsEmpty = "The token start delimiter must not be empty or whitespace.";
    internal const string MsgTokenStartDelimiterIsNull = "The token start delimiter must not be null.";
    internal const string MsgTokenStartDelimiterWarning = "Ending the token start delimiter with '{0}', '{1}' or '{2}' may cause confusion and lead to unexpected errors.";
    internal const string MsgTokenStartDelimiterWillBeEscaped = "An issue has been detected with a token start delimiter. The delimiter will be escaped.";
    internal const string MsgTokenValueIsEmpty = "Found token \"{1}\" with no assigned value while generating segment {0}.";
    internal const string MsgTokenWithEmptyValue = "Possibly unintended attempt to assign an empty string to token \"{1}\" in segment {0}.";
    internal const string MsgTokenWithNullValue = "Invalid attempt to assign a null replacement value to token \"{1}\" in segment {0}. The replacement value will be set to an empty string.";
    internal const string MsgUnableToAddSegmentToControlDictionary = "Unable to add segment \"{0}\" to the control dictionary. Reason: {1}";
    internal const string MsgUnableToAddTextItemForSegment = "Unable to add a text item for segment \"{0}\". Reason: {1}";
    internal const string MsgUnableToAddTokenToDictionary = "Failed to add token \"{0}\" to the token dictionary. The token will be ignored.";
    internal const string MsgUnableToClearDirectory = "An unexpected exception occurred while clearing directory: \"{0}\"";
    internal const string MsgUnableToCombineFilePaths = "An unexpected exception occurred while attempting to combine file paths \"{0}\" and \"{1}\"";
    internal const string MsgUnableToCreateDirectory = "An unexpected exception occurred while attempting to create directory: \"{0}\"";
    internal const string MsgUnableToCreateOutputDirectory = "Encountered an error when trying to create the output directory path: {0}";
    internal const string MsgUnableToCreateOutputFile = "Unable to create output file. Reason: {0}";
    internal const string MsgUnableToGenerateSegment = "Unable to generate segment {0}. Reason: {1}";
    internal const string MsgUnableToGetFullPathString = "An unexpected exception occurred while trying to determine the full path string for path: \"{0}\"";
    internal const string MsgUnableToGetUserResponse = "Unable to get the user response. Reason: {0}";
    internal const string MsgUnableToLoadTemplateFile = "Unable to load template file \"{0}\". Reason: {1}";
    internal const string MsgUnableToLocateSolutionDirectory = "The directory containing the solution file could not be found.";
    internal const string MsgUnableToReadTextFile = "An unexpected exception occurred while trying to read from file path: \"{0}\"";
    internal const string MsgUnableToResetAll = "Unable to perform Reset All. Reason: {0}";
    internal const string MsgUnableToResetGeneratedText = "Unable to reset the generated text buffer. Reason: {0}";
    internal const string MsgUnableToResetSegment = "Unable to reset segment {0}. Reason: {1}";
    internal const string MsgUnableToResetUnknownSegment = "Unable to reset segment {0} because of a null, empty or unknown segment name.";
    internal const string MsgUnableToRetrieveControlItem = "Unable to retrieve the control item for{1} segment {0}.";
    internal const string MsgUnableToSetTemplateFilePath = "Unable to set the template file path \"{0}\". Reason: {1}";
    internal const string MsgUnableToWriteGeneratedTextToFile = "Unable to write generated text to file. Reason: {0}";
    internal const string MsgUnableToWriteToTextFile = "An unexpected exception occurred while attempting to write to text file: \"{0}\"";
    internal const string MsgUncPathIsNotSupported = "UNC paths are not supported in this version of the Text Template Processor. The specified path was \"{0}\"";
    internal const string MsgUnexpectedExceptionWhileParsing = "Parsing of file \"{0}\" was terminated due to an unexpected exception. Reason: {1}";
    internal const string MsgUnknownHeaderOptionFound = "An unknown option \"{1}\" was found on the {0}. It will be ignored.";
    internal const string MsgUnknownSegmentName = "A request was made to generate segment {0} but that segment wasn't found in the template file.";
    internal const string MsgUnknownTokenName = "Invalid attempt to assign a replacement value to unknown token name \"{1}\" in segment {0}. The token will be ignored.";
    internal const string MsgWarningCount = "  Warnings: {0}";
    internal const string MsgWritingGeneratedTextFile = "Writing generated text to file: \"{0}\"";
    internal const string MsgYesNoPrompt = "Enter Y (yes) or N (no)...";

    /// <summary>
    /// Format the given <paramref name="message"/> composite string by replacing each format item
    /// with the given <paramref name="args"/>.
    /// </summary>
    /// <remarks>
    /// This method assumes that the given <paramref name="message"/> contains no more than 10
    /// format items numbered sequentially starting with 0. If this is not the case, the message may
    /// be formatted incorrectly or an exception may be thrown.
    /// </remarks>
    /// <param name="message">
    /// A composite string containing zero or more format items which are to be replaced by the
    /// string representation of the objects contained in <paramref name="args"/>.
    /// </param>
    /// <param name="args">
    /// An array of objects to be substituted for the corresponding format items found in <paramref name="message"/>.
    /// </param>
    /// <returns>
    /// The formatted version of <paramref name="message"/> having all format items replaced with
    /// the appropriate values.
    /// </returns>
    internal static string GetMessage(string message, params object?[] args)
    {
        int numberOfFormatItems = GetFormatItemCount(message);

        if (numberOfFormatItems is 0)
        {
            return message;
        }

        args ??= [];
        int numberOfArgs = args.Length;
        object[] formatItems = new object[numberOfFormatItems];

        for (int i = 0; i < numberOfFormatItems; i++)
        {
            formatItems[i] = i < numberOfArgs
                ? args[i] ?? NullStringValue
                : NullStringValue;
        }

        return string.Format(message, formatItems);
    }
}