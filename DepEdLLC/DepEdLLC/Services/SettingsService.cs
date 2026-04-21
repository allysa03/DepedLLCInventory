using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;

namespace DepEdLLC.Services
{
    public class SettingsService
    {
        private readonly AppDbContext _context;

        public SettingsService(AppDbContext context)
        {
            _context = context;
        }

        // ─── LOAD ───
        // Reads all rows from DB and maps them into the UI settings object
        public async Task<UISeriesFormatSetting> GetSeriesFormatSettingsAsync()
        {
            // Get all rows from the database ordered by document type
            var rows = await _context.SeriesFormatSettings
                .OrderBy(s => s.DocumentType)
                .ToListAsync();

            // Start with defaults in case some rows are missing
            var settings = new UISeriesFormatSetting();

            // Map each DB row into the UI settings object
            foreach (var row in rows)
            {
                settings.SetFormatByType(row.DocumentType, row.Format);
                settings.SetEnabledByType(row.DocumentType, row.IsEnabled);

                // Handle special GLSL sub-types separately
                if (row.DocumentType == "glsl-hl") settings.GlslHlFormat = row.Format;
                if (row.DocumentType == "glsl-lv") settings.GlslLvFormat = row.Format;
            }

            return settings;
        }

        // Sync wrapper — used by DocumentNumberService or any non-async caller
        

        // ─── SAVE ───
        // Saves all settings to DB — updates existing rows or inserts new ones
        public async Task SaveSeriesFormatSettingsAsync(UISeriesFormatSetting settings)
        {
            // Build a list of all document types with their format and enabled state
            var updates = new List<(string type, string format, bool enabled)>
            {
                ("pr",      settings.PrFormat,     settings.PrEnabled),
                ("po",      settings.PoFormat,     settings.PoEnabled),
                ("pn",      settings.PnFormat,     settings.PnEnabled),
                ("ps",      settings.PsFormat,     settings.PsEnabled),
                ("sc",      settings.ScFormat,     settings.ScEnabled),
                ("ics",     settings.IcsFormat,    settings.IcsEnabled),
                ("par",     settings.ParFormat,    settings.ParEnabled),
                ("ris",     settings.RisFormat,    settings.RisEnabled),
                ("uacs",    settings.UacsFormat,   settings.UacsEnabled),
                ("glsl",    settings.GlslFormat,   settings.GlslEnabled),
                ("glsl-hl", settings.GlslHlFormat, true),
                ("glsl-lv", settings.GlslLvFormat, true),
            };

            foreach (var (type, format, enabled) in updates)
            {
                // Try to find the existing row in the database
                var row = await _context.SeriesFormatSettings
                    .FirstOrDefaultAsync(s => s.DocumentType == type);

                if (row != null)
                {
                    // Row exists — update it
                    row.Format = format;
                    row.IsEnabled = enabled;
                    row.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    // Row doesn't exist yet — insert it
                    _context.SeriesFormatSettings.Add(new DBSeriesFormatSetting
                    {
                        DocumentType = type,
                        Format = format,
                        IsEnabled = enabled,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            }

            // Commit all changes to the database in one go
            await _context.SaveChangesAsync();
        }

        // ─── PREVIEW ───
        // Generates a sample document number from a format string
        // e.g. "PR-{YEAR}-{SEQ:5}" → "PR-2026-00001"
        public string GeneratePreview(string format)
        {
            if (string.IsNullOrEmpty(format)) return "";

            var preview = format;
            var now = DateTime.Now;

            // Replace date tokens with current date values
            preview = preview.Replace("{YEAR}", now.Year.ToString());
            preview = preview.Replace("{MM}", now.Month.ToString("D2"));
            preview = preview.Replace("{DD}", now.Day.ToString("D2"));

            // Replace {SEQ:N} with padded sample sequence "1"
            var seqMatch = System.Text.RegularExpressions.Regex.Match(preview, @"\{SEQ:(\d+)\}");
            if (seqMatch.Success)
            {
                int digits = int.Parse(seqMatch.Groups[1].Value);
                preview = preview.Replace(seqMatch.Value, "1".PadLeft(digits, '0'));
            }

            // Replace plain {SEQ} with default 5-digit sample
            preview = preview.Replace("{SEQ}", "00001");

            return preview;
        }

        // ─── GENERATE REAL DOCUMENT NUMBER ───
        // Generates an actual document number using the saved format and a real sequence number
        public async Task<string> GenerateDocumentNumberAsync(string documentType, int sequenceNumber)
        {
            // Load current settings from DB
            var settings = await GetSeriesFormatSettingsAsync();
            var format = settings.GetFormatByType(documentType);

            if (string.IsNullOrEmpty(format))
                throw new ArgumentException($"No format for: {documentType}");

            var result = format;
            var now = DateTime.Now;

            // Replace date tokens
            result = result.Replace("{YEAR}", now.Year.ToString());
            result = result.Replace("{MM}", now.Month.ToString("D2"));
            result = result.Replace("{DD}", now.Day.ToString("D2"));

            // Replace {SEQ:N} with actual sequence number padded to N digits
            var seqMatch = System.Text.RegularExpressions.Regex.Match(result, @"\{SEQ:(\d+)\}");
            if (seqMatch.Success)
            {
                int digits = int.Parse(seqMatch.Groups[1].Value);
                result = result.Replace(seqMatch.Value, sequenceNumber.ToString().PadLeft(digits, '0'));
            }

            // Replace plain {SEQ} with default 5-digit padded number
            result = result.Replace("{SEQ}", sequenceNumber.ToString("D5"));

            return result;
        }

        // ─── RESET TO DEFAULTS ───
        // Overwrites all DB settings with the default values
        public async Task ResetToDefaultsAsync()
        {
            await SaveSeriesFormatSettingsAsync(new UISeriesFormatSetting());
        }

        // ─── GET SINGLE FORMAT ───
        // Returns the format string for a single document type — used by DocumentNumberService
        //public string GetDocumentFormat(string documentType)
        //{
        //    var settings = GetSeriesFormatSettings();
        //    return settings.GetFormatByType(documentType);
        //}

        public async Task<string> GetDocumentFormatAsync(string documentType)
        {
            var settings = await GetSeriesFormatSettingsAsync();
            return settings.GetFormatByType(documentType);
        }
    }
}