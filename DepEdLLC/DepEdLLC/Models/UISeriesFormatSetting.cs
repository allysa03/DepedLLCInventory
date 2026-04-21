namespace DepEdLLC.Models
{
    public class UISeriesFormatSetting
    {
        public string PrFormat { get; set; } = "PR-{YEAR}-{SEQ:5}";
        public string PoFormat { get; set; } = "PO-{YEAR}-{SEQ:5}";
        public string PnFormat { get; set; } = "PN-{YEAR}-{SEQ:6}";
        public string PsFormat { get; set; } = "STK-{YEAR}-{SEQ:6}";
        public string ScFormat { get; set; } = "SC-{YEAR}-{SEQ:5}";
        public string IcsFormat { get; set; } = "ICS-{YEAR}-{SEQ:5}";
        public string ParFormat { get; set; } = "PAR-{YEAR}-{SEQ:5}";
        public string RisFormat { get; set; } = "RIS-{YEAR}-{SEQ:5}";

        // Accounting Codes
        public string UacsFormat { get; set; } = "UACS-{YEAR}-{SEQ:7}";
        public string GlslFormat { get; set; } = "GLSL-{YEAR}-{SEQ:6}";

        // GLSL High Level and Low Value Formats
        public string GlslHlFormat { get; set; } = "HL-{YEAR}-{SEQ:4}";
        public string GlslLvFormat { get; set; } = "LV-{YEAR}-{SEQ:4}";

        // Toggle states for all formats
        public bool PrEnabled { get; set; } = true;
        public bool PoEnabled { get; set; } = true;
        public bool PnEnabled { get; set; } = true;
        public bool PsEnabled { get; set; } = true;
        public bool ScEnabled { get; set; } = true;
        public bool IcsEnabled { get; set; } = true;
        public bool ParEnabled { get; set; } = true;
        public bool RisEnabled { get; set; } = true;
        public bool UacsEnabled { get; set; } = true;
        public bool GlslEnabled { get; set; } = true;

        public string GetFormatByType(string documentType)
        {
            return documentType.ToLower() switch
            {
                "pr" => PrFormat,
                "po" => PoFormat,
                "pn" => PnFormat,
                "ps" => PsFormat,
                "sc" => ScFormat,
                "ics" => IcsFormat,
                "par" => ParFormat,
                "ris" => RisFormat,
                "uacs" => UacsFormat,
                "glsl" => GlslFormat,
                _ => string.Empty
            };
        }

        public void SetFormatByType(string documentType, string format)
        {
            switch (documentType.ToLower())
            {
                case "pr": PrFormat = format; break;
                case "po": PoFormat = format; break;
                case "pn": PnFormat = format; break;
                case "ps": PsFormat = format; break;
                case "sc": ScFormat = format; break;
                case "ics": IcsFormat = format; break;
                case "par": ParFormat = format; break;
                case "ris": RisFormat = format; break;
                case "uacs": UacsFormat = format; break;
                case "glsl": GlslFormat = format; break;
            }
        }

        public bool GetEnabledByType(string documentType)
        {
            return documentType.ToLower() switch
            {
                "pr" => PrEnabled,
                "po" => PoEnabled,
                "pn" => PnEnabled,
                "ps" => PsEnabled,
                "sc" => ScEnabled,
                "ics" => IcsEnabled,
                "par" => ParEnabled,
                "ris" => RisEnabled,
                "uacs" => UacsEnabled,
                "glsl" => GlslEnabled,
                _ => true
            };
        }

        public void SetEnabledByType(string documentType, bool enabled)
        {
            switch (documentType.ToLower())
            {
                case "pr": PrEnabled = enabled; break;
                case "po": PoEnabled = enabled; break;
                case "pn": PnEnabled = enabled; break;
                case "ps": PsEnabled = enabled; break;
                case "sc": ScEnabled = enabled; break;
                case "ics": IcsEnabled = enabled; break;
                case "par": ParEnabled = enabled; break;
                case "ris": RisEnabled = enabled; break;
                case "uacs": UacsEnabled = enabled; break;
                case "glsl": GlslEnabled = enabled; break;
            }
        }

        public void ClearFormatByType(string documentType)
        {
            switch (documentType.ToLower())
            {
                case "pr": PrFormat = ""; break;
                case "po": PoFormat = ""; break;
                case "pn": PnFormat = ""; break;
                case "ps": PsFormat = ""; break;
                case "sc": ScFormat = ""; break;
                case "ics": IcsFormat = ""; break;
                case "par": ParFormat = ""; break;
                case "ris": RisFormat = ""; break;
                case "uacs": UacsFormat = ""; break;
                case "glsl": GlslFormat = ""; break;
            }
        }
    }
}