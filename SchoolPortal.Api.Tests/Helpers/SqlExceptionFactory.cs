using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;

namespace SchoolPortal.Api.Tests.Helpers;

/// <summary>
/// SqlException has no public constructor, so tests cannot write "new SqlException()".
/// GetUninitializedObject creates a real SqlException instance without calling a constructor,
/// which is enough for Moq to throw it from a mocked repository.
/// </summary>
public static class SqlExceptionFactory
{
    public static SqlException Create() =>
        (SqlException)RuntimeHelpers.GetUninitializedObject(typeof(SqlException));
}
