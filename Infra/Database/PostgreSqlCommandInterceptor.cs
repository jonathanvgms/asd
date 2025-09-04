using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using System.Data.Common;

namespace Infra.Database;

/// <summary>
/// Interceptor personalizado para comandos de PostgreSQL
/// </summary>
public class PostgreSqlCommandInterceptor : DbCommandInterceptor
{
    private readonly ILogger<PostgreSqlCommandInterceptor>? _logger;

    public PostgreSqlCommandInterceptor()
    {
        // Constructor sin logger para casos donde no esté disponible
    }

    public PostgreSqlCommandInterceptor(ILogger<PostgreSqlCommandInterceptor> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Intercepta comandos antes de la ejecución
    /// </summary>
    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        LogCommand("Executing Reader", command);
        return base.ReaderExecuting(command, eventData, result);
    }

    /// <summary>
    /// Intercepta comandos antes de la ejecución asíncrona
    /// </summary>
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        LogCommand("Executing Reader Async", command);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    /// <summary>
    /// Intercepta comandos escalares antes de la ejecución
    /// </summary>
    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result)
    {
        LogCommand("Executing Scalar", command);
        return base.ScalarExecuting(command, eventData, result);
    }

    /// <summary>
    /// Intercepta comandos non-query antes de la ejecución
    /// </summary>
    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result)
    {
        LogCommand("Executing NonQuery", command);
        return base.NonQueryExecuting(command, eventData, result);
    }

    /// <summary>
    /// Intercepta comandos después de la ejecución exitosa
    /// </summary>
    public override DbDataReader ReaderExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result)
    {
        LogCommandExecuted("Reader Executed", command, eventData.Duration);
        return base.ReaderExecuted(command, eventData, result);
    }

    /// <summary>
    /// Intercepta comandos después de errores
    /// </summary>
    public override void CommandFailed(
        DbCommand command,
        CommandErrorEventData eventData)
    {
        LogCommandError("Command Failed", command, eventData.Exception, eventData.Duration);
        base.CommandFailed(command, eventData);
    }

    /// <summary>
    /// Intercepta comandos después de errores asíncronos
    /// </summary>
    public override Task CommandFailedAsync(
        DbCommand command,
        CommandErrorEventData eventData,
        CancellationToken cancellationToken = default)
    {
        LogCommandError("Command Failed Async", command, eventData.Exception, eventData.Duration);
        return base.CommandFailedAsync(command, eventData, cancellationToken);
    }

    /// <summary>
    /// Registra información del comando que se va a ejecutar
    /// </summary>
    private void LogCommand(string action, DbCommand command)
    {
        if (_logger == null || !_logger.IsEnabled(LogLevel.Debug))
            return;

        _logger.LogDebug("[PostgreSQL] {Action}: {CommandText}",
            action,
            SanitizeCommandText(command.CommandText));
    }

    /// <summary>
    /// Registra información del comando ejecutado exitosamente
    /// </summary>
    private void LogCommandExecuted(string action, DbCommand command, TimeSpan duration)
    {
        if (_logger == null || !_logger.IsEnabled(LogLevel.Information))
            return;

        _logger.LogInformation("[PostgreSQL] {Action} completed in {Duration}ms: {CommandText}",
            action,
            duration.TotalMilliseconds,
            SanitizeCommandText(command.CommandText));
    }

    /// <summary>
    /// Registra errores en la ejecución de comandos
    /// </summary>
    private void LogCommandError(string action, DbCommand command, Exception exception, TimeSpan duration)
    {
        if (_logger == null)
            return;

        _logger.LogError(exception,
            "[PostgreSQL] {Action} failed after {Duration}ms: {CommandText} - Error: {ErrorMessage}",
            action,
            duration.TotalMilliseconds,
            SanitizeCommandText(command.CommandText),
            exception.Message);
    }

    /// <summary>
    /// Limpia el texto del comando para logging seguro
    /// </summary>
    private static string SanitizeCommandText(string commandText)
    {
        if (string.IsNullOrEmpty(commandText))
            return string.Empty;

        // Limitar longitud para evitar logs extremadamente largos
        const int maxLength = 500;
        if (commandText.Length > maxLength)
        {
            return commandText[..maxLength] + "... [TRUNCATED]";
        }

        // Remover saltos de línea múltiples y espacios extras
        return System.Text.RegularExpressions.Regex.Replace(commandText, @"\s+", " ").Trim();
    }
}
