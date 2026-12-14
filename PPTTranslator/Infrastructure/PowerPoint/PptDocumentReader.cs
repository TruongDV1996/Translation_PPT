using PPTTranslator.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;

namespace PPTTranslator.Infrastructure.PowerPoint
{
    public class PptDocumentReader
    {
        private static readonly XNamespace P = "http://schemas.openxmlformats.org/presentationml/2006/main";
        private static readonly XNamespace A = "http://schemas.openxmlformats.org/drawingml/2006/main";

        public List<TranslationItem> ReadTranslatableItems(string pptxFilePath)
        {
            if (string.IsNullOrWhiteSpace(pptxFilePath))
            {
                throw new ArgumentException("PPTX path is required.", nameof(pptxFilePath));
            }

            var items = new List<TranslationItem>();
            var displayIndex = 1;

            using (var archive = ZipFile.OpenRead(pptxFilePath))
            {
                var slideEntries = archive.Entries
                    .Where(e => e.FullName.StartsWith("ppt/slides/slide", StringComparison.OrdinalIgnoreCase)
                             && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(e => GetSlideNumber(e.FullName))
                    .ToList();

                foreach (var slideEntry in slideEntries)
                {
                    var slideNumber = GetSlideNumber(slideEntry.FullName);
                    XDocument slideDocument;
                    using (var stream = slideEntry.Open())
                    {
                        slideDocument = XDocument.Load(stream);
                    }

                    var paragraphs = slideDocument.Descendants(A + "p").ToList();
                    for (var paragraphIndex = 0; paragraphIndex < paragraphs.Count; paragraphIndex++)
                    {
                        var paragraph = paragraphs[paragraphIndex];
                        var textNodes = paragraph.Descendants(A + "t").ToList();
                        if (!textNodes.Any())
                        {
                            continue;
                        }

                        var originalText = string.Concat(textNodes.Select(t => t.Value));
                        if (string.IsNullOrWhiteSpace(originalText))
                        {
                            continue;
                        }

                        var shapeId = ResolveShapeId(paragraph);
                        items.Add(new TranslationItem
                        {
                            DisplayIndex = displayIndex++,
                            SlideIndex = slideNumber,
                            ShapeId = shapeId,
                            ParagraphIndex = paragraphIndex,
                            ContentKey = BuildContentKey(slideEntry.FullName, paragraphIndex),
                            OriginalText = originalText,
                            TranslatedText = string.Empty,
                            Status = "Pending"
                        });
                    }
                }
            }

            return items;
        }

        private static string ResolveShapeId(XElement paragraph)
        {
            var shape = paragraph.Ancestors(P + "sp").FirstOrDefault();
            var id = shape?
                .Descendants(P + "cNvPr")
                .FirstOrDefault()?
                .Attribute("id")?
                .Value;
            return string.IsNullOrWhiteSpace(id) ? "unknown" : id;
        }

        private static int GetSlideNumber(string fullName)
        {
            var fileName = Path.GetFileNameWithoutExtension(fullName);
            var value = fileName.Replace("slide", string.Empty);
            int number;
            return int.TryParse(value, out number) ? number : int.MaxValue;
        }

        public static string BuildContentKey(string slideEntryPath, int paragraphIndex)
        {
            return slideEntryPath + "|" + paragraphIndex;
        }

    }
}
