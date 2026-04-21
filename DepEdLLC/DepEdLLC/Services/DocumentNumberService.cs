using DepEdLLC.Services;

namespace DepEdLLC.Services
{
    // Generate document numbers using global formats
    public class DocumentNumberService
    {
        private readonly SettingsService _settingsService;

        public DocumentNumberService(SettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        // Generate next PR number
        public async Task<string> GenerateNextPRNumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("pr", nextSequence);
        }

        // Generate next PO number
        public async Task<string> GenerateNextPONumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("po", nextSequence);
        }

        // Generate next PN number
        public async Task<string> GenerateNextPNNumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("pn", nextSequence);
        }

        // Generate next PS number
        public async Task<string> GenerateNextPSNumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("ps", nextSequence);
        }

        // Generate next SC number
        public async Task<string> GenerateNextSCNumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("sc", nextSequence);
        }

        // Generate next ICS number
        public async Task<string> GenerateNextICSNumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("ics", nextSequence);
        }

        // Generate next PAR number
        public async Task<string> GenerateNextPARNumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("par", nextSequence);
        }

        // Generate next RIS number
        public async Task<string> GenerateNextRISNumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("ris", nextSequence);
        }

        // Generate next UACS number
        public async Task<string> GenerateNextUACSNumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("uacs", nextSequence);
        }

        // Generate next GLSL number
        public async Task<string> GenerateNextGLSLNumberAsync(int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync("glsl", nextSequence);
        }

        // Generate document number for any type
        public async Task<string> GenerateDocumentNumberAsync(string documentType, int nextSequence)
        {
            return await _settingsService.GenerateDocumentNumberAsync(documentType, nextSequence);
        }

        // Get current format for document type
        public async Task<string> GetCurrentFormat(string documentType)
        {
            var format = await _settingsService.GetDocumentFormatAsync(documentType);
            return format;
        }

        // Preview document number format
        public async Task<string> PreviewDocumentNumber(string documentType)
        {
            var format = await _settingsService.GetDocumentFormatAsync(documentType);
            return _settingsService.GeneratePreview(format);
        }
    }
}