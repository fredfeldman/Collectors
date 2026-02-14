namespace DocumentManager
{
    public enum DocumentFileType
    {
        Unknown,
        PDF,
        Text,
        RichText,
        Word,
        Excel,
        PowerPoint,
        Image
    }

    public static class FileTypeHelper
    {
        private static readonly Dictionary<string, DocumentFileType> FileExtensions = new()
        {
            // PDF
            { ".pdf", DocumentFileType.PDF },
            
            // Text
            { ".txt", DocumentFileType.Text },
            { ".log", DocumentFileType.Text },
            { ".md", DocumentFileType.Text },
            { ".csv", DocumentFileType.Text },
            
            // Rich Text
            { ".rtf", DocumentFileType.RichText },
            
            // Word
            { ".doc", DocumentFileType.Word },
            { ".docx", DocumentFileType.Word },
            { ".docm", DocumentFileType.Word },
            { ".dot", DocumentFileType.Word },
            { ".dotx", DocumentFileType.Word },
            
            // Excel
            { ".xls", DocumentFileType.Excel },
            { ".xlsx", DocumentFileType.Excel },
            { ".xlsm", DocumentFileType.Excel },
            { ".xlsb", DocumentFileType.Excel },
            { ".xlt", DocumentFileType.Excel },
            { ".xltx", DocumentFileType.Excel },
            
            // PowerPoint
            { ".ppt", DocumentFileType.PowerPoint },
            { ".pptx", DocumentFileType.PowerPoint },
            { ".pptm", DocumentFileType.PowerPoint },
            { ".pot", DocumentFileType.PowerPoint },
            { ".potx", DocumentFileType.PowerPoint },
            
            // Images
            { ".jpg", DocumentFileType.Image },
            { ".jpeg", DocumentFileType.Image },
            { ".png", DocumentFileType.Image },
            { ".gif", DocumentFileType.Image },
            { ".bmp", DocumentFileType.Image },
            { ".tif", DocumentFileType.Image },
            { ".tiff", DocumentFileType.Image },
            { ".ico", DocumentFileType.Image },
            { ".webp", DocumentFileType.Image }
        };

        public static DocumentFileType GetFileType(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return DocumentFileType.Unknown;

            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            return FileExtensions.TryGetValue(extension, out var fileType) 
                ? fileType 
                : DocumentFileType.Unknown;
        }

        public static string GetFileTypeString(string filePath)
        {
            return GetFileType(filePath).ToString();
        }

        public static string GetFileTypeDisplayName(DocumentFileType fileType)
        {
            return fileType switch
            {
                DocumentFileType.PDF => "PDF Document",
                DocumentFileType.Text => "Text Document",
                DocumentFileType.RichText => "Rich Text Document",
                DocumentFileType.Word => "Word Document",
                DocumentFileType.Excel => "Excel Spreadsheet",
                DocumentFileType.PowerPoint => "PowerPoint Presentation",
                DocumentFileType.Image => "Image File",
                _ => "Unknown File"
            };
        }

        public static string GetImportFilter()
        {
            return "All Supported Files|*.pdf;*.txt;*.rtf;*.doc;*.docx;*.xls;*.xlsx;*.ppt;*.pptx;*.jpg;*.jpeg;*.png;*.gif;*.bmp|" +
                   "PDF Documents|*.pdf|" +
                   "Text Files|*.txt;*.log;*.md;*.csv|" +
                   "Rich Text Files|*.rtf|" +
                   "Word Documents|*.doc;*.docx;*.docm|" +
                   "Excel Spreadsheets|*.xls;*.xlsx;*.xlsm|" +
                   "PowerPoint Presentations|*.ppt;*.pptx;*.pptm|" +
                   "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tif;*.tiff|" +
                   "All Files|*.*";
        }

        public static string[] GetSearchPatterns()
        {
            return new[]
            {
                "*.pdf", "*.txt", "*.rtf", "*.doc", "*.docx", "*.xls", "*.xlsx",
                "*.ppt", "*.pptx", "*.jpg", "*.jpeg", "*.png", "*.gif", "*.bmp"
            };
        }

        public static bool CanViewInternally(DocumentFileType fileType)
        {
            return fileType switch
            {
                DocumentFileType.PDF => true,
                DocumentFileType.Text => true,
                DocumentFileType.RichText => true,
                DocumentFileType.Image => true,
                _ => false // Office files will open externally
            };
        }

        public static Color GetFileTypeColor(DocumentFileType fileType)
        {
            return fileType switch
            {
                DocumentFileType.PDF => Color.FromArgb(220, 53, 69),
                DocumentFileType.Text => Color.FromArgb(108, 117, 125),
                DocumentFileType.RichText => Color.FromArgb(52, 58, 64),
                DocumentFileType.Word => Color.FromArgb(43, 87, 151),
                DocumentFileType.Excel => Color.FromArgb(33, 115, 70),
                DocumentFileType.PowerPoint => Color.FromArgb(183, 71, 42),
                DocumentFileType.Image => Color.FromArgb(111, 66, 193),
                _ => Color.Gray
            };
        }

        public static string GetFileTypeIcon(DocumentFileType fileType)
        {
            return fileType switch
            {
                DocumentFileType.PDF => "📄",
                DocumentFileType.Text => "📝",
                DocumentFileType.RichText => "📋",
                DocumentFileType.Word => "📘",
                DocumentFileType.Excel => "📊",
                DocumentFileType.PowerPoint => "📽️",
                DocumentFileType.Image => "🖼️",
                _ => "📁"
            };
        }
    }
}
