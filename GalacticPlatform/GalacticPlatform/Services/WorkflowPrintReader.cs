using System.Data;
using System.Globalization;
using BSAB_RegulatGen;
using static ThePlatformCore.Services.WorkboardTaskData;

namespace ThePlatformCore.Services;

internal sealed record WorkflowPrintDocument(string Id, string Reference, string Title, string? Definition,
    IReadOnlyList<RecordPrintField> Summary, string? Classification, IReadOnlyList<WorkflowPrintTask> Tasks);

internal sealed record WorkflowPrintTask(string Name, IReadOnlyList<RecordPrintField> Summary, string? PageName,
    IReadOnlyList<RecordPrintSection> FormRecords, RecordPrintSection? Review,
    IReadOnlyList<WorkflowPrintEntry> Comments, IReadOnlyList<WorkflowPrintEntry> Timeline);

internal sealed record WorkflowPrintEntry(string Title, string When, string Who, string Text);

internal sealed class WorkflowPrintReader(BSABEntities database, Dictionary<string, object> session, CancellationToken cancellationToken)
{
    internal async Task<WorkflowPrintDocument> Read(long processId, DataRow process)
    {
        var modules = database.modules.Where(item => !item.is_deleted &&
            (item.slug == "tasks" || item.slug == "process_definitions" || item.slug == "task_definitions" ||
             item.slug == "process_status" || item.slug == "task_comments" || item.slug == "process_logs"))
            .ToList().GroupBy(item => item.slug).ToDictionary(group => group.Key, group => group.First());
        var taskModule = modules.GetValueOrDefault("tasks");
        var tasks = taskModule == null ? [] : Load(database, taskModule, session, processId);
        var definition = Guid.TryParse(Text(process, "process_definition"), out var definitionId)
            ? Rows(modules.GetValueOrDefault("process_definitions"), $"id = '{definitionId:D}'").FirstOrDefault()
            : null;
        var definitions = tasks.Select(task => Guid.TryParse(Text(task.Row, "task_definition"), out var key) ? key : Guid.Empty)
            .Where(key => key != Guid.Empty).Distinct().Chunk(500)
            .SelectMany(keys => Rows(modules.GetValueOrDefault("task_definitions"),
                $"id IN ({string.Join(",", keys.Select(key => $"'{key:D}'"))})"))
            .ToDictionary(row => Guid.Parse(Text(row, "id")!));
        var status = Number(process, "status") is { } statusId
            ? Rows(modules.GetValueOrDefault("process_status"), $"id = {statusId}").FirstOrDefault()
            : null;

        var comments = tasks.Select(task => task.Step.Id).Chunk(500)
            .SelectMany(ids => Rows(modules.GetValueOrDefault("task_comments"), $"task IN ({string.Join(",", ids)})"))
            .ToLookup(row => Number(row, "task"));
        var taskIds = tasks.Select(task => (long?)task.Step.Id).ToHashSet();
        var timeline = (tasks.Count == 0 ? [] : Rows(modules.GetValueOrDefault("process_logs"), $"process = {processId}"))
            .Where(row => taskIds.Contains(Number(row, "task"))).ToLookup(row => Number(row, "task"));
        var people = comments.SelectMany(group => group.Select(row => Number(row, "comment_by")))
            .Concat(timeline.SelectMany(group => group.SelectMany(row => new[] { Number(row, "log_user"), Number(row, "analyst") })))
            .Append(Number(process, "assigned_to")).OfType<long>().Where(id => id > 0).Distinct().Chunk(500)
            .SelectMany(ids => database.users.Where(person => ids.Contains(person.id)).ToList())
            .ToDictionary(person => person.id, Helper.GetUsername);

        var id = processId.ToString(CultureInfo.InvariantCulture);
        var reference = Text(process, "reference") ?? $"#{id}";
        var title = Text(process, "name") ?? $"Work item {reference}";
        var summary = Summary(process, Text(status, "name") ?? "Unclassified", Person(Number(process, "assigned_to"), people), null, "created_on");
        if (Text(process, "description_of_activity") is { } description)
            summary.Add(new("Description", ModuleRecordPrintReader.RichText(description)));

        var workflowModule = definition != null && Guid.TryParse(Text(definition, "module"), out var moduleId)
            ? database.modules.FirstOrDefault(item => item.id == moduleId && !item.is_deleted)
            : null;
        var linkedId = Text(process, "child_data");
        var reviewPage = taskModule?.module_pages.FirstOrDefault(page => page.name == "Task Review");
        using var reader = new ModuleRecordPrintReader(database, session, cancellationToken);
        DataRow? linkedRow = null;
        var linkedRowLoaded = false;
        var forms = new Dictionary<Guid, (string? Name, IReadOnlyList<RecordPrintSection> Records)>();
        var sections = new List<WorkflowPrintTask>(tasks.Count);
        foreach (var (row, step) in tasks)
        {
            cancellationToken.ThrowIfCancellationRequested();
            (string? Name, IReadOnlyList<RecordPrintSection> Records) form = (null, []);
            if (Guid.TryParse(Text(row, "task_definition"), out var taskDefinitionId) &&
                definitions.TryGetValue(taskDefinitionId, out var taskDefinition) &&
                Guid.TryParse(Text(taskDefinition, "module_page"), out var pageId) && pageId != Guid.Empty &&
                !forms.TryGetValue(pageId, out form))
            {
                var page = database.module_pages.FirstOrDefault(item => item.id == pageId && !item.module.is_deleted);
                if (page != null && Helper.IsInRole(session, page) && workflowModule != null && LandingRecordSearch.IsRecordId(linkedId))
                {
                    if (page.module.id != workflowModule.id && !linkedRowLoaded)
                    {
                        linkedRow = await reader.ReadAccessibleRecord(workflowModule.id, linkedId!);
                        linkedRowLoaded = true;
                    }
                    form = (page.name, await ReadForm(reader, page, workflowModule, linkedId!, linkedRow));
                }
                else
                {
                    form = ("Configured task form", []);
                }
                forms[pageId] = form;
            }

            var review = reviewPage == null ? null : await reader.ReadSection(reviewPage.module.id,
                step.Id.ToString(CultureInfo.InvariantCulture), reviewPage.id, taskReview: true);
            sections.Add(new WorkflowPrintTask(step.Name,
                Summary(row, step.Status, step.Assignee ?? (step.AssignedTo is > 0 ? "Unknown user" : "Unassigned"), step.Role, "date_assigned"),
                form.Name, form.Records, review,
                Entries(comments[step.Id], "comment_date", "comment_by", "comment", people),
                Entries(timeline[step.Id], "log_time", "log_user", "description", people, isTimeline: true)));
        }
        return new(id, reference, title, Text(definition, "name"), summary,
            ModuleRecordPrintReader.Classification(process)?.Classification?.Name, sections);
    }

    private async Task<IReadOnlyList<RecordPrintSection>> ReadForm(ModuleRecordPrintReader reader,
        module_pages page, module workflowModule, string linkedId, DataRow? linkedRow)
    {
        if (page.module.id == workflowModule.id)
        {
            var record = await reader.ReadSection(page.module.id, linkedId, page.id);
            return record == null ? [] : [record];
        }
        if (linkedRow == null || page.page_type_id is not (2 or 3)) return [];

        var records = new Dictionary<string, RecordPrintSection>(StringComparer.OrdinalIgnoreCase);
        if (page.page_type_id == 2)
        {
            foreach (var item in page.module.module_items.Where(item => !item.is_deleted && item.foreign_module_id == workflowModule.id)
                .OrderBy(item => item.sort_order).ThenBy(item => item.id))
            {
                var scope = RelatedModuleScope.Find(database, page.module.id, item.id, linkedId);
                if (scope == null) continue;
                foreach (var record in await reader.ReadRelatedSections(page.module.id, page.id, scope))
                    records.TryAdd(record.Id, record);
            }
        }
        foreach (var item in workflowModule.module_items.Where(item => !item.is_deleted && item.foreign_module_id == page.module.id)
            .OrderBy(item => item.sort_order).ThenBy(item => item.id))
        {
            foreach (var id in ModuleRecordPrintReader.ReferenceIds(item.control_types?.name, Value(linkedRow, item.database_column)))
            {
                if (records.ContainsKey(id)) continue;
                var record = await reader.ReadSection(page.module.id, id, page.id);
                if (record != null) records.TryAdd(record.Id, record);
            }
        }
        return records.Values.ToList();
    }

    private IReadOnlyList<DataRow> Rows(module? module, string predicate)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (module == null) return [];
        module.data_source = Helper.GetDataSessionConnectionString(session);
        return DatabaseHelp.GetModuleDataWhereHtml(module, predicate, session).AsEnumerable().ToList();
    }

    private static List<RecordPrintField> Summary(DataRow row, string status, string assignee, string? role, string startColumn)
    {
        List<RecordPrintField> fields = [new("Status", status), new("Assigned to", assignee)];
        if (!string.IsNullOrWhiteSpace(role)) fields.Add(new("Role", role));
        AddDate(startColumn, startColumn == "created_on" ? "Created" : "Assigned");
        AddDate("due_date", "Due");
        AddDate("completion_date", "Completed");
        return fields;

        void AddDate(string column, string label)
        {
            if (Value(row, column) is DateTime date) fields.Add(new(label, FormatDate(date)));
        }
    }

    private static IReadOnlyList<WorkflowPrintEntry> Entries(IEnumerable<DataRow> rows, string timeColumn, string actorColumn,
        string bodyColumn, IReadOnlyDictionary<long, string> people, bool isTimeline = false) => rows
        .OrderBy(row => Value(row, timeColumn) as DateTime? ?? DateTime.MaxValue).ThenBy(row => Number(row, "id"))
        .Select(row =>
        {
            var actor = Number(row, actorColumn);
            var who = Person(actor, people, "Unknown user");
            if (isTimeline && Number(row, "analyst") is > 0 and var analyst && analyst != actor)
                who += $" · Analyst {Person(analyst, people)}";
            var title = isTimeline ? Text(row, "title") ?? "Activity" : "Comment";
            var when = Value(row, timeColumn) is DateTime date ? FormatDate(date) : "Date unavailable";
            return new WorkflowPrintEntry(ModuleRecordPrintReader.RichText(title), when, who,
                ModuleRecordPrintReader.RichText(Text(row, bodyColumn) ?? ""));
        }).ToList();

    private static string? Text(DataRow? row, string name) => row == null ? null : WorkboardTaskData.Text(row, name);

    private static string Person(long? id, IReadOnlyDictionary<long, string> people, string unassigned = "Unassigned") =>
        id is > 0 ? people.GetValueOrDefault(id.Value) ?? "Unknown user" : unassigned;

    private static string FormatDate(DateTime value) => value.ToString("dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture);
}
