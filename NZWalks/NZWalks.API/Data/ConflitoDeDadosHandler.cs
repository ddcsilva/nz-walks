using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace NZWalks.API.Data;

// Cobre alterações concorrentes entre a validação da requisição e a gravação.
public class ConflitoDeDadosHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception error, CancellationToken ct)
    {
        if (error is not (DbUpdateConcurrencyException or
            DbUpdateException { InnerException: SqliteException { SqliteErrorCode: 19 } }))
            return false;

        await Results.Problem(statusCode: 409, detail: "Conflito ao gravar. Consulte os dados e tente novamente.")
            .ExecuteAsync(context);
        return true;
    }
}
