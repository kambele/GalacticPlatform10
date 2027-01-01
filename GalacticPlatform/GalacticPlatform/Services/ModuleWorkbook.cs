using System.Globalization;
using System.IO.Compression;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace ThePlatformCore.Services;

internal sealed class ModuleWorkbookException(string message) : Exception(message);

internal sealed record ModuleWorkbookRow(string Sheet, int Number, IReadOnlyDictionary<string, string> Values)
{
    internal string this[string header] => Values[header];

    internal ModuleWorkbookException Error(string message) => new($"{Sheet} row {Number}: {message}");
}

internal static class ModuleWorkbook
{
    internal const long MaxUpload = 10 * 1024 * 1024;
    internal const string MediaType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    internal static readonly IReadOnlyDictionary<string, string[]> Tables = new Dictionary<string, string[]>
    {
        ["Modules"] = ["Slug", "Table", "Name", "Type", "Component", "Description", "Page Title", "Page Subtitle", "Icon", "Alias", "Key Type", "Active", "Show", "Sort Order"],
        ["Fields"] = ["Module", "Column", "Name", "Control Type", "Data Type", "Length", "Sort Order", "Placeholder", "Help", "Default", "Options", "Lookup Module", "Required", "Read Only", "Disabled"],
        ["Pages"] = ["Module", "Name", "Page Type", "Label", "Description", "Icon", "Hide Until Search", "Roles", "Parent Page", "Add Page", "Edit Page", "Show Page"],
        ["Layout"] = ["Module", "Page", "Field", "Placement ID", "Row", "Column", "Row Span", "Column Span", "Visible", "Required", "Read Only"]
    };

    internal static byte[] Write(IReadOnlyDictionary<string, List<object?[]>> rows, List<object?[]> reference)
    {
        var workbook = new XSSFWorkbook();
        var header = HeaderStyle(workbook);

        WriteSheet(workbook, "Read Me", ["GalacticPlatform module configuration", "Version 1"],
        [
            ["1. Define modules", "Use unique slugs and SQL table names. Existing slugs and table names identify the module."],
            ["2. Add fields", "Module is the module slug. Column is the SQL column name. Use Reference for types and components."],
            ["3. Add pages and layout", "Use page names within the module. Layout references the field column. Leave Placement ID blank for a new placement."],
            ["4. Validate and import", "Upload this .xlsx in Module Developer. Included rows are added or updated. Omitted rows are retained."],
            ["5. Check health and deploy", "Import saves configuration. Deploy creates the table or adds missing columns in the selected workspace."],
            ["Values", "Use TRUE or FALSE for switches. Key Type is Bigint or Guid. Formulas and executable rules are outside this workbook."]
        ], header, [29, 94]);

        foreach (var (sheet, columns) in Tables)
            WriteSheet(workbook, sheet, columns, rows[sheet], header);
        WriteSheet(workbook, "Reference", ["Category", "Value"], reference, header, [26, 46]);

        using var stream = new MemoryStream();
        workbook.Write(stream);
        workbook.Close();
        return stream.ToArray();
    }

    internal static byte[] WriteResults(string[] columns, string?[][] rows)
    {
        var workbook = new XSSFWorkbook();
        using var stream = new MemoryStream();
        try
        {
            var widths = columns.Select((title, column) =>
                Math.Clamp(Math.Max(title.Length, rows.Max(row => row[column]?.Length ?? 0)) + 2, 12, 48)).ToArray();
            WriteSheet(workbook, "Results", columns, rows, HeaderStyle(workbook), widths);
            workbook.Write(stream);
            return stream.ToArray();
        }
        finally
        {
            workbook.Close();
        }
    }

    private static ICellStyle HeaderStyle(XSSFWorkbook workbook)
    {
        var style = workbook.CreateCellStyle();
        var font = workbook.CreateFont();
        font.IsBold = true;
        style.SetFont(font);
        style.FillForegroundColor = IndexedColors.PaleBlue.Index;
        style.FillPattern = FillPattern.SolidForeground;
        return style;
    }

    private static void WriteSheet(XSSFWorkbook workbook, string name, string[] columns, IReadOnlyList<object?[]> values, ICellStyle header, int[]? widths = null)
    {
        var sheet = workbook.CreateSheet(name);
        sheet.CreateFreezePane(0, 1);
        var heading = sheet.CreateRow(0);
        for (var column = 0; column < columns.Length; column++)
        {
            var cell = heading.CreateCell(column);
            cell.SetCellValue(columns[column]);
            cell.CellStyle = header;
            sheet.SetColumnWidth(column, (widths?[column] ?? Math.Max(22, columns[column].Length + 4)) * 256);
        }
        for (var index = 0; index < values.Count; index++)
        {
            var row = sheet.CreateRow(index + 1);
            for (var column = 0; column < values[index].Length; column++)
            {
                var value = values[index][column];
                if (value == null) continue;
                var cell = row.CreateCell(column);
                if (value is bool flag) cell.SetCellValue(flag);
                else if (value is int number) cell.SetCellValue(number);
                else cell.SetCellValue(Convert.ToString(value, CultureInfo.InvariantCulture));
            }
        }
    }

    internal static Dictionary<string, List<ModuleWorkbookRow>> Read(Stream stream)
    {
        try
        {
            using (var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true))
            {
                if (zip.Entries.Count > 100 || zip.Entries.Sum(entry => entry.Length) > 96 * 1024 * 1024 ||
                    !zip.Entries.Any(entry => entry.FullName == "xl/workbook.xml"))
                    throw new ModuleWorkbookException("Use a standard .xlsx configuration workbook within the upload limit.");
                if (zip.Entries.Any(entry => entry.FullName.StartsWith("xl/externalLinks/", StringComparison.OrdinalIgnoreCase) ||
                    entry.FullName.EndsWith("vbaProject.bin", StringComparison.OrdinalIgnoreCase)))
                    throw new ModuleWorkbookException("Remove external workbook links and macros before importing.");
            }
            stream.Position = 0;
            var workbook = new XSSFWorkbook(stream);
            try
            {
                var version = workbook.GetSheet("Read Me")?.GetRow(0)?.GetCell(1);
                if (version?.CellType != CellType.String || version.StringCellValue != "Version 1")
                    throw new ModuleWorkbookException("Use the exported configuration workbook or download a blank template.");

                var result = new Dictionary<string, List<ModuleWorkbookRow>>();
                foreach (var (name, columns) in Tables)
                {
                    var sheet = workbook.GetSheet(name) ?? throw new ModuleWorkbookException($"The {name} sheet is missing.");
                    var header = sheet.GetRow(0);
                    if (header == null || header.LastCellNum != columns.Length ||
                        columns.Where((column, index) => CellText(header.GetCell(index), name, 1) != column).Any())
                        throw new ModuleWorkbookException($"Keep the original column headings on the {name} sheet.");
                    if (sheet.LastRowNum > 50000)
                        throw new ModuleWorkbookException($"The {name} sheet exceeds 50,000 rows.");

                    var rows = new List<ModuleWorkbookRow>();
                    for (var index = 1; index <= sheet.LastRowNum; index++)
                    {
                        var row = sheet.GetRow(index);
                        if (row == null) continue;
                        if (row.Cells.Any(cell => cell.ColumnIndex >= columns.Length && cell.CellType != CellType.Blank))
                            throw new ModuleWorkbookException($"{name} row {index + 1} contains data outside its configuration columns.");
                        var cells = columns.Select((column, position) =>
                            (column, value: CellText(row.GetCell(position), name, index + 1))).ToDictionary(item => item.column, item => item.value);
                        if (cells.Values.Any(value => value.Length > 0)) rows.Add(new ModuleWorkbookRow(name, index + 1, cells));
                    }
                    result.Add(name, rows);
                }
                return result;
            }
            finally
            {
                workbook.Close();
            }
        }
        catch (Exception error) when (error is not (ModuleWorkbookException or OutOfMemoryException or OperationCanceledException))
        {
            throw new ModuleWorkbookException("The workbook could not be read as a GalacticPlatform .xlsx configuration file.");
        }
    }

    private static string CellText(ICell? cell, string name, int row) => cell?.CellType switch
    {
        null or CellType.Blank => "",
        CellType.String => cell.StringCellValue.Trim(),
        CellType.Boolean => cell.BooleanCellValue ? "TRUE" : "FALSE",
        CellType.Numeric => cell.NumericCellValue.ToString(CultureInfo.InvariantCulture),
        _ => throw new ModuleWorkbookException($"{name} row {row} contains a formula or cell error. Replace it with a value.")
    };
}
