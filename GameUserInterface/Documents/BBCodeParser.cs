using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace EmptyKeys.UserInterface.Documents
{
    // No dependency on the library: the file is also linked into WpfReference (which builds WPF inlines with it) and
    // the generator (which finds the fonts of literal markup).

    /// <summary>
    /// The kind of a markup tag.
    /// </summary>
    internal enum BBCodeTagKind
    {
        Bold,
        Italic,
        Underline,
        Strikethrough,
        Color,
        Size,
        Font,
        Url
    }

    /// <summary>
    /// An opened markup tag with its value.
    /// </summary>
    internal struct BBCodeTag
    {
        internal BBCodeTagKind Kind;

        // Color: alpha in the highest byte (0xAARRGGBB)
        internal uint Color;
        internal float Size;
        internal string Font;
        internal Uri Uri;
    }

    /// <summary>
    /// Receives the parsed markup: text, opened and closed tags, in order.
    /// </summary>
    internal interface IBBCodeBuilder
    {
        /// <summary>
        /// The color of a color name, false when the name is unknown.
        /// </summary>
        bool TryGetNamedColor(string name, out uint argb);

        void AddText(string text);

        void Open(BBCodeTag tag);

        /// <summary>
        /// Closes the tag opened last.
        /// </summary>
        void Close();
    }

    /// <summary>
    /// Reads BBCode tags in a string: [b], [i], [u], [s], [color=value], [size=number], [font=family],
    /// [url=uri]label[/url] and [url]uri[/url]. Broken markup never throws: an unknown tag or a tag with a bad value
    /// is text, [[ is a literal [, a closing tag closes everything up to its open tag, a closing tag without an open
    /// one is text, and tags still open at the end close there.
    /// </summary>
    internal static class BBCodeParser
    {
        [ThreadStatic]
        private static StringBuilder buffer;

        [ThreadStatic]
        private static List<BBCodeTagKind> openTags;

        /// <summary>
        /// Parses the text into the builder (null only checks the text). Returns whether the text has markup: a
        /// valid tag or an escaped [.
        /// </summary>
        internal static bool Parse(string text, IBBCodeBuilder builder)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('[') < 0)
            {
                if (builder != null && !string.IsNullOrEmpty(text))
                {
                    builder.AddText(text);
                }

                return false;
            }

            StringBuilder pending = buffer ?? (buffer = new StringBuilder());
            List<BBCodeTagKind> open = openTags ?? (openTags = new List<BBCodeTagKind>());
            pending.Length = 0;
            open.Clear();
            bool hasMarkup = false;

            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (c != '[')
                {
                    pending.Append(c);
                    i++;
                    continue;
                }

                if (i + 1 < text.Length && text[i + 1] == '[')
                {
                    pending.Append('[');
                    hasMarkup = true;
                    i += 2;
                    continue;
                }

                int end = text.IndexOf(']', i + 1);
                int nextOpen = text.IndexOf('[', i + 1);
                if (end < 0 || (nextOpen >= 0 && nextOpen < end))
                {
                    pending.Append(c);
                    i++;
                    continue;
                }

                string content = text.Substring(i + 1, end - i - 1);
                int after = end + 1;
                if (content.Length > 1 && content[0] == '/')
                {
                    BBCodeTagKind kind;
                    int index = -1;
                    if (TryGetKind(content.Substring(1), out kind))
                    {
                        index = open.LastIndexOf(kind);
                    }

                    if (index < 0)
                    {
                        pending.Append(text, i, after - i);
                    }
                    else
                    {
                        Flush(pending, builder);
                        while (open.Count > index)
                        {
                            open.RemoveAt(open.Count - 1);
                            if (builder != null)
                            {
                                builder.Close();
                            }
                        }

                        hasMarkup = true;
                    }

                    i = after;
                    continue;
                }

                BBCodeTag tag;
                string label;
                int next;
                if (!TryReadTag(text, content, after, open, builder, out tag, out label, out next))
                {
                    pending.Append(c);
                    i++;
                    continue;
                }

                hasMarkup = true;
                Flush(pending, builder);
                if (label != null)
                {
                    // [url]uri[/url]: the link with its URI as the label, closed at once
                    if (builder != null)
                    {
                        builder.Open(tag);
                        builder.AddText(label);
                        builder.Close();
                    }
                }
                else
                {
                    open.Add(tag.Kind);
                    if (builder != null)
                    {
                        builder.Open(tag);
                    }
                }

                i = next;
            }

            Flush(pending, builder);
            if (builder != null)
            {
                for (int t = 0; t < open.Count; t++)
                {
                    builder.Close();
                }
            }

            open.Clear();
            return hasMarkup;
        }

        private static void Flush(StringBuilder pending, IBBCodeBuilder builder)
        {
            if (pending.Length > 0)
            {
                if (builder != null)
                {
                    builder.AddText(pending.ToString());
                }

                pending.Length = 0;
            }
        }

        private static bool TryGetKind(string name, out BBCodeTagKind kind)
        {
            switch (name.ToLowerInvariant())
            {
                case "b":
                    kind = BBCodeTagKind.Bold;
                    return true;
                case "i":
                    kind = BBCodeTagKind.Italic;
                    return true;
                case "u":
                    kind = BBCodeTagKind.Underline;
                    return true;
                case "s":
                    kind = BBCodeTagKind.Strikethrough;
                    return true;
                case "color":
                    kind = BBCodeTagKind.Color;
                    return true;
                case "size":
                    kind = BBCodeTagKind.Size;
                    return true;
                case "font":
                    kind = BBCodeTagKind.Font;
                    return true;
                case "url":
                    kind = BBCodeTagKind.Url;
                    return true;
                default:
                    kind = BBCodeTagKind.Bold;
                    return false;
            }
        }

        /// <summary>
        /// Reads an opening tag and its value. False for an unknown tag, a bad value, or a link inside a link: the tag
        /// is then text. For [url]uri[/url] the label is the URI and next is after the closing tag.
        /// </summary>
        private static bool TryReadTag(string text, string content, int after, List<BBCodeTagKind> open, IBBCodeBuilder builder,
            out BBCodeTag tag, out string label, out int next)
        {
            tag = new BBCodeTag();
            label = null;
            next = after;

            string name = content;
            string value = null;
            int equals = content.IndexOf('=');
            if (equals >= 0)
            {
                name = content.Substring(0, equals);
                value = Unquote(content.Substring(equals + 1));
            }

            BBCodeTagKind kind;
            if (!TryGetKind(name, out kind))
            {
                return false;
            }

            tag.Kind = kind;
            switch (kind)
            {
                case BBCodeTagKind.Bold:
                case BBCodeTagKind.Italic:
                case BBCodeTagKind.Underline:
                case BBCodeTagKind.Strikethrough:
                    return value == null;
                case BBCodeTagKind.Color:
                    return value != null && TryParseColor(value, builder, out tag.Color);
                case BBCodeTagKind.Size:
                    return value != null && float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out tag.Size) &&
                        tag.Size > 0 && !float.IsInfinity(tag.Size);
                case BBCodeTagKind.Font:
                    tag.Font = value != null ? value.Trim() : null;
                    return !string.IsNullOrEmpty(tag.Font);
                case BBCodeTagKind.Url:
                    if (open.Contains(BBCodeTagKind.Url))
                    {
                        return false;
                    }

                    if (value != null)
                    {
                        return Uri.TryCreate(value.Trim(), UriKind.Absolute, out tag.Uri);
                    }

                    int close = text.IndexOf("[/url]", after, StringComparison.OrdinalIgnoreCase);
                    if (close < 0)
                    {
                        return false;
                    }

                    label = text.Substring(after, close - after);
                    next = close + "[/url]".Length;
                    return Uri.TryCreate(label.Trim(), UriKind.Absolute, out tag.Uri);
                default:
                    return false;
            }
        }

        private static string Unquote(string value)
        {
            if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
            {
                return value.Substring(1, value.Length - 2);
            }

            return value;
        }

        /// <summary>
        /// #AARRGGBB (alpha first), #RRGGBB (opaque) or a color name.
        /// </summary>
        internal static bool TryParseColor(string value, IBBCodeBuilder builder, out uint argb)
        {
            argb = 0;
            value = value.Trim();
            if (value.Length > 0 && value[0] == '#')
            {
                uint parsed;
                string hex = value.Substring(1);
                if ((hex.Length != 6 && hex.Length != 8) ||
                    !uint.TryParse(hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out parsed))
                {
                    return false;
                }

                argb = hex.Length == 6 ? parsed | 0xFF000000 : parsed;
                return true;
            }

            if (builder == null)
            {
                // checking only: a name counts when it is made of letters, the builder decides when it builds
                return value.Length > 0 && IsLetters(value);
            }

            return builder.TryGetNamedColor(value, out argb);
        }

        private static bool IsLetters(string value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                if (!char.IsLetter(value[i]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
