using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BodeGo.API.Shared.Infrastructure.Persistence.EFC;

// MySql.Data materializa DATE como DateTime. Una fecha calendario no cambia de zona.
public sealed class DateOnlyCalendarConverter() : ValueConverter<DateOnly, DateTime>(
    value => value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified),
    value => DateOnly.FromDateTime(value));
