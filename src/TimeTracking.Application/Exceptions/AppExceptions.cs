namespace TimeTracking.Application.Exceptions;
public class NotFoundException : Exception { public NotFoundException(string name, object key) : base($"'{name}' ({key}) not found.") { } }
public class ValidationException : Exception { public IDictionary<string, string[]> Errors{get;} public ValidationException(IDictionary<string,string[]> errors) : base("Validation failed.") { Errors=errors; } }
public class ForbiddenException : Exception { public ForbiddenException(string? msg=null) : base(msg??"Forbidden.") { } }
public class UnauthorizedException : Exception { public UnauthorizedException(string? msg=null) : base(msg??"Unauthorized.") { } }
public class BusinessException : Exception { public BusinessException(string msg) : base(msg) { } }
public class ConflictException : Exception { public ConflictException(string msg) : base(msg) { } }
