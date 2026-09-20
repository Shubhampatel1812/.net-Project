using System.Globalization;
using System.Text;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Helpers;

/// <summary>
/// Builds UTF-8 CSV files for filtered reports without exposing personal contact details.
/// </summary>
public static class ReportCsvBuilder
{
    public static byte[] BuildStudents(
        IReadOnlyList<StudentReportRowViewModel> rows,
        ReportFilterViewModel filter)
    {
        var builder = new StringBuilder();
        AppendRow(builder,
            "Student Code",
            "Student Name",
            "Class",
            "Section",
            "Total Recorded",
            "Present",
            "Absent",
            "Late",
            "Excused",
            "Counted Records",
            "Attendance Percentage",
            "Report Period");

        foreach (var row in rows)
        {
            AppendRow(builder,
                row.StudentCode,
                row.FullName,
                row.ClassName,
                row.Section,
                row.TotalRecords.ToString(CultureInfo.InvariantCulture),
                row.PresentCount.ToString(CultureInfo.InvariantCulture),
                row.AbsentCount.ToString(CultureInfo.InvariantCulture),
                row.LateCount.ToString(CultureInfo.InvariantCulture),
                row.ExcusedCount.ToString(CultureInfo.InvariantCulture),
                row.CountedRecords.ToString(CultureInfo.InvariantCulture),
                Percentage(row.AttendancePercentage),
                Period(filter));
        }

        return ToUtf8Bytes(builder);
    }

    public static byte[] BuildClasses(
        IReadOnlyList<ClassReportRowViewModel> rows,
        ReportFilterViewModel filter)
    {
        var builder = new StringBuilder();
        AppendRow(builder,
            "Class",
            "Section",
            "Total Students",
            "Attendance Records",
            "Present",
            "Absent",
            "Late",
            "Excused",
            "Counted Records",
            "Attendance Percentage",
            "Report Period");

        foreach (var row in rows)
        {
            AppendRow(builder,
                row.ClassName,
                row.Section,
                row.TotalStudents.ToString(CultureInfo.InvariantCulture),
                row.AttendanceRecords.ToString(CultureInfo.InvariantCulture),
                row.PresentCount.ToString(CultureInfo.InvariantCulture),
                row.AbsentCount.ToString(CultureInfo.InvariantCulture),
                row.LateCount.ToString(CultureInfo.InvariantCulture),
                row.ExcusedCount.ToString(CultureInfo.InvariantCulture),
                row.CountedRecords.ToString(CultureInfo.InvariantCulture),
                Percentage(row.AttendancePercentage),
                Period(filter));
        }

        return ToUtf8Bytes(builder);
    }

    private static void AppendRow(StringBuilder builder, params string[] values)
    {
        builder.Append(string.Join(",", values.Select(Escape)));
        builder.Append("\r\n");
    }

    private static string Escape(string? value)
    {
        var text = value ?? string.Empty;
        return $"\"{text.Replace("\"", "\"\"")}\"";
    }

    private static string Percentage(double? value) =>
        value.HasValue
            ? $"{value.Value.ToString("0.#", CultureInfo.InvariantCulture)}%"
            : string.Empty;

    private static string Period(ReportFilterViewModel filter)
    {
        if (filter.StartDate is DateOnly start && filter.EndDate is DateOnly end)
        {
            return $"{FormatDate(start)} to {FormatDate(end)}";
        }

        if (filter.StartDate is DateOnly from)
        {
            return $"From {FormatDate(from)}";
        }

        if (filter.EndDate is DateOnly until)
        {
            return $"Until {FormatDate(until)}";
        }

        return "All dates";
    }

    private static string FormatDate(DateOnly date) =>
        date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static byte[] ToUtf8Bytes(StringBuilder builder)
    {
        var preamble = Encoding.UTF8.GetPreamble();
        var content = Encoding.UTF8.GetBytes(builder.ToString());
        var bytes = new byte[preamble.Length + content.Length];

        Buffer.BlockCopy(preamble, 0, bytes, 0, preamble.Length);
        Buffer.BlockCopy(content, 0, bytes, preamble.Length, content.Length);

        return bytes;
    }
}
