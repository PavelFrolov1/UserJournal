namespace UserJournal.DTO;

public record ErrorData(string Message);

public record ErrorResponse(string Type, string Id, ErrorData Data);
