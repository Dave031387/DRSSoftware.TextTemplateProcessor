namespace DRSSoftware.TextTemplateProcessor.Services;

/// <summary>
/// Defines the contract for a segment generator that can generate the text lines for a given
/// segment from the text template file.
/// </summary>
internal interface ISegmentGenerator
{
    /// <summary>
    /// Generates the text lines for the given segment from the text template file.
    /// </summary>
    /// <param name="segmentName">
    /// The name of the segment to be generated.
    /// </param>
    /// <param name="tokenNameValuePairs">
    /// A dictionary of token name/value pairs to be used in replacing tokens in the text lines
    /// belonging to the given segment.
    /// </param>
    void Generate(string segmentName, Dictionary<string, string>? tokenNameValuePairs = null);
}