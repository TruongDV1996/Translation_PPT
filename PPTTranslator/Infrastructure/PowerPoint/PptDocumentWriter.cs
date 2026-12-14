using PPTTranslator.Core.Models;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace PPTTranslator.Infrastructure.PowerPoint
{
    public class PptDocumentWriter
    {
        private static readonly XNamespace A = "http://schemas.openxmlformats.org/drawingml/2006/main";

        public void ApplyTranslations(string pptxFilePath, IEnumerable<TranslationItem> translatedItems)
        {
            if (translatedItems == null)
            {
                throw new ArgumentNullException(nameof(translatedItems));
            }

            var itemsBySlide = translatedItems
                .Where(i => !string.IsNullOrWhiteSpace(i.ContentKey) && !string.IsNullOrWhiteSpace(i.TranslatedText))
                .GroupBy(i => ExtractSlidePath(i.ContentKey))
                .ToDictionary(g => g.Key, g => g.OrderBy(i => i.ParagraphIndex).ToList(), StringComparer.OrdinalIgnoreCase);

            using (var archive = ZipFile.Open(pptxFilePath, ZipArchiveMode.Update))
            {
                foreach (var slideGroup in itemsBySlide)
                {
                    var slideEntry = archive.GetEntry(slideGroup.Key);
                    if (slideEntry == null)
                    {
                        continue;
                    }

                    XDocument slideDocument;
                    using (var stream = slideEntry.Open())
                    {
                        slideDocument = XDocument.Load(stream);
                    }

                    var paragraphs = slideDocument.Descendants(A + "p").ToList();
                    foreach (var item in slideGroup.Value)
                    {
                        if (item.ParagraphIndex < 0 || item.ParagraphIndex >= paragraphs.Count)
                        {
                            continue;
                        }

                        ApplyTranslatedTextToParagraph(paragraphs[item.ParagraphIndex], item.TranslatedText);
                    }

                    slideEntry.Delete();
                    var replacementEntry = archive.CreateEntry(slideGroup.Key, CompressionLevel.Optimal);
                    using (var stream = replacementEntry.Open())
                    using (var writer = XmlWriter.Create(stream, new XmlWriterSettings
                    {
                        Encoding = new UTF8Encoding(false),
                        Indent = false,
                        OmitXmlDeclaration = false
                    }))
                    {
                        slideDocument.Save(writer);
                    }
                }
            }
        }

        private static string ExtractSlidePath(string contentKey)
        {
            var splitIndex = contentKey.LastIndexOf('|');
            return splitIndex <= 0 ? contentKey : contentKey.Substring(0, splitIndex);
        }

        private static void ApplyTranslatedTextToParagraph(XElement paragraph, string translatedText)
        {
            var textNodes = paragraph.Descendants(A + "t").ToList();
            if (!textNodes.Any())
            {
                return;
            }

            var value = translatedText ?? string.Empty;
            if (textNodes.Count == 1)
            {
                textNodes[0].Value = value;
                return;
            }

            var originalLengths = textNodes.Select(node => node.Value == null ? 0 : node.Value.Length).ToList();
            var segments = SplitTextByOriginalLengths(value, originalLengths);
            for (var i = 0; i < textNodes.Count; i++)
            {
                textNodes[i].Value = i < segments.Count ? segments[i] : string.Empty;
            }
        }

        private static List<string> SplitTextByOriginalLengths(string text, List<int> originalLengths)
        {
            var parts = new List<string>();
            if (originalLengths == null || originalLengths.Count == 0)
            {
                parts.Add(text ?? string.Empty);
                return parts;
            }

            var totalWeight = originalLengths.Sum();
            if (totalWeight <= 0)
            {
                parts.Add(text ?? string.Empty);
                for (var i = 1; i < originalLengths.Count; i++)
                {
                    parts.Add(string.Empty);
                }

                return parts;
            }

            var safeText = text ?? string.Empty;
            var allocated = 0;
            for (var i = 0; i < originalLengths.Count; i++)
            {
                if (i == originalLengths.Count - 1)
                {
                    parts.Add(safeText.Substring(allocated));
                    break;
                }

                var ratio = (double)originalLengths[i] / totalWeight;
                var take = (int)Math.Round(safeText.Length * ratio, MidpointRounding.AwayFromZero);
                take = Math.Max(0, Math.Min(take, safeText.Length - allocated));
                parts.Add(safeText.Substring(allocated, take));
                allocated += take;
            }

            while (parts.Count < originalLengths.Count)
            {
                parts.Add(string.Empty);
            }

            return parts;
        }
    }
}
