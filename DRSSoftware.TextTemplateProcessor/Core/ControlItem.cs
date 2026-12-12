namespace DRSSoftware.TextTemplateProcessor.Core;

/// <summary>
/// The <see cref="ControlItem"/> class saves the values of any options that were specified on a
/// segment header line in the text template file. This information is used to control the
/// formatting of the segment when it is being used to generate the output file.
/// </summary>
/// <param name="SegmentName">
/// Gets the segment name that this <see cref="ControlItem"/> object belongs to.
/// </param>
/// <param name="TabSize">
/// Gets the tab size that is to be used when generating the segment that is associated with this
/// <see cref="ControlItem"/> object.
/// </param>
/// <param name="FirstTimeIndent">
/// Gets the first time indent value that should be used the first time that the segment is generated.
/// </param>
/// <param name="PadSegment">
/// Gets the name of the pad segment to be generated between consecutive instances of the given segment.
/// </param>
/// <remarks>
/// Each <see cref="ControlItem"/> object is associated with a single segment in the text template
/// file. This segment is called the associated segment.
/// </remarks>
[System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
internal record ControlItem(string SegmentName, int TabSize, int FirstTimeIndent, string PadSegment)
{
    /// <summary>
    /// Gets or sets a value indicating whether this is the first time the associated segment is
    /// being processed.
    /// </summary>
    internal bool IsFirstTime
    {
        get;
        set;
    } = true;

    /// <summary>
    /// Gets or sets a value indicating whether or not the pad segment should be inserted the next
    /// time the associated segment is processed.
    /// </summary>
    /// <remarks>
    /// Returns <see langword="true"/> only when a valid pad segment has been specified and the
    /// IsFirstTime property is false.
    /// </remarks>
    internal bool ShouldGeneratePadSegment => !(string.IsNullOrEmpty(PadSegment) || IsFirstTime);
}