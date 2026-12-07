using System.Net;
using StudentPlanner.Api.Models;

namespace StudentPlanner.Tests.Integration;

/// <summary>
/// GET /tasks: filtri, pretraga, "hitno", poredak i straničenje (PLAN 7.2, 9.1, 9.2). Svaki test
/// ima novog korisnika, pa vidi samo svoje zadatke.
/// </summary>
[Collection(IntegrationCollection.Name)]
public sealed class TaskFilterTests(TestWebApplicationFactory factory)
{
    [Fact]
    public async Task Status_AcceptsSeveralValues()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var todo = await TaskApi.CreateAsync(client, TaskApi.Request("A"));
        var inProgress = await TaskApi.CreateAsync(client, TaskApi.Request("B"));
        var completed = await TaskApi.CreateAsync(client, TaskApi.Request("C"));
        await TaskApi.ChangeStatusAsync(client, inProgress.Id, TaskItemStatus.InProgress);
        await TaskApi.ChangeStatusAsync(client, completed.Id, TaskItemStatus.Completed);

        var open = await TaskApi.ListAsync(client, "?status=todo&status=inProgress");
        var done = await TaskApi.ListAsync(client, "?status=completed");

        Assert.Equal([todo.Id, inProgress.Id], open.Items.Select(t => t.Id).Order());
        Assert.Equal([completed.Id], done.Items.Select(t => t.Id));
    }

    [Fact]
    public async Task PriorityTypeAndCourse_Filter()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var courseId = await ScheduleApi.NewCourseAsync(client);
        var exam = await TaskApi.CreateAsync(client, TaskApi.Request("Ispit", TaskType.Exam, TaskPriority.High, courseId));
        var colloquium = await TaskApi.CreateAsync(client, TaskApi.Request("Kolokvij", TaskType.Colloquium));
        await TaskApi.CreateAsync(client, TaskApi.Request("Zadaća", TaskType.Assignment, TaskPriority.Low));

        var exams = await TaskApi.ListAsync(client, "?type=exam&type=colloquium");
        var high = await TaskApi.ListAsync(client, "?priority=high");
        var ofCourse = await TaskApi.ListAsync(client, $"?courseId={courseId}");

        Assert.Equal([exam.Id, colloquium.Id], exams.Items.Select(t => t.Id).Order());
        Assert.Equal([exam.Id], high.Items.Select(t => t.Id));
        Assert.Equal([exam.Id], ofCourse.Items.Select(t => t.Id));
    }

    [Fact]
    public async Task DueRange_IsInclusive_AndExcludesTasksWithoutDue()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var before = await TaskApi.CreateAsync(client, TaskApi.Request("Prije", dueDate: new DateOnly(2031, 3, 9)));
        var first = await TaskApi.CreateAsync(client, TaskApi.Request("Prvi", dueDate: new DateOnly(2031, 3, 10)));
        var last = await TaskApi.CreateAsync(client, TaskApi.Request("Zadnji", dueDate: new DateOnly(2031, 3, 15)));
        await TaskApi.CreateAsync(client, TaskApi.Request("Bez roka"));

        var range = await TaskApi.ListAsync(client, "?dueFrom=2031-03-10&dueTo=2031-03-15");

        Assert.Equal([first.Id, last.Id], range.Items.Select(t => t.Id));
        Assert.DoesNotContain(before.Id, range.Items.Select(t => t.Id));
    }

    [Fact]
    public async Task Search_LooksInTitleAndDescription_IgnoringCase()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var inTitle = await TaskApi.CreateAsync(client, TaskApi.Request("Normalizacija baze"));
        var inDescription = await TaskApi.CreateAsync(client, TaskApi.Request("Kolokvij", description: "Gradivo: NORMALIZACIJA"));
        await TaskApi.CreateAsync(client, TaskApi.Request("Nešto drugo", description: "Bez veze"));

        var found = await TaskApi.ListAsync(client, "?search=normalizacij");

        Assert.Equal([inTitle.Id, inDescription.Id], found.Items.Select(t => t.Id).Order());
    }

    [Fact]
    public async Task Urgent_ReturnsOverdueTomorrowAndUrgentPriority_OnlyOpen()
    {
        // 7.2; datumi s velikim razmakom od danas, pa test ne ovisi o satu pokretanja.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var today = TaskApi.Today();
        var overdue = await TaskApi.CreateAsync(client, TaskApi.Request("Kasni", dueDate: today.AddDays(-5)));
        var tomorrow = await TaskApi.CreateAsync(client, TaskApi.Request("Sutra", dueDate: today.AddDays(1)));
        var urgentPriority = await TaskApi.CreateAsync(client, TaskApi.Request("Urgent", priority: TaskPriority.Urgent));
        await TaskApi.CreateAsync(client, TaskApi.Request("Daleko", dueDate: today.AddDays(30)));
        var completed = await TaskApi.CreateAsync(client, TaskApi.Request("Završen", dueDate: today.AddDays(-5)));
        await TaskApi.ChangeStatusAsync(client, completed.Id, TaskItemStatus.Completed);

        var urgent = await TaskApi.ListAsync(client, "?urgent=true");

        Assert.Equal([overdue.Id, tomorrow.Id, urgentPriority.Id], urgent.Items.Select(t => t.Id));
        Assert.All(urgent.Items, t => Assert.True(t.IsUrgent));
        Assert.True(urgent.Items[0].IsOverdue);
        Assert.False(urgent.Items[1].IsOverdue);
    }

    [Fact]
    public async Task Urgent_IncludesDueToday_ButItIsNotOverdueYet()
    {
        // 7.1/7.2: na sam dan roka zadatak je hitan (upozorenje), a kasni tek od ponoći.
        // Ako ponoć padne točno između Today() i obrade POST-a (prozor od par milisekundi), rok
        // postaje "jučer" i IsOverdue bi bio true — svjesno prihvaćeno, bez lažnog sata.
        var client = await TestUsers.LoggedInClientAsync(factory);
        var dueToday = await TaskApi.CreateAsync(client, TaskApi.Request("Danas", dueDate: TaskApi.Today()));

        var urgent = await TaskApi.ListAsync(client, "?urgent=true");

        Assert.Equal([dueToday.Id], urgent.Items.Select(t => t.Id));
        Assert.True(urgent.Items[0].IsUrgent);
        Assert.False(dueToday.IsOverdue);
    }

    [Fact]
    public async Task UrgentFalse_DoesNotFilter()
    {
        // D37: urgent=false ne znači "samo nehitni", nego "bez filtra".
        var client = await TestUsers.LoggedInClientAsync(factory);
        var today = TaskApi.Today();
        var urgent = await TaskApi.CreateAsync(client, TaskApi.Request("Sutra", dueDate: today.AddDays(1)));
        var notUrgent = await TaskApi.CreateAsync(client, TaskApi.Request("Daleko", dueDate: today.AddDays(30)));

        var all = await TaskApi.ListAsync(client, "?urgent=false");

        Assert.Equal([urgent.Id, notUrgent.Id], all.Items.Select(t => t.Id));
    }

    [Fact]
    public async Task Order_ByDueThenTimeThenPriority_NoDueLast()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var day = new DateOnly(2031, 4, 7);
        var noDue = await TaskApi.CreateAsync(client, TaskApi.Request("Bez roka", priority: TaskPriority.Urgent));
        var dayEnd = await TaskApi.CreateAsync(client, TaskApi.Request("Do kraja dana", dueDate: day));
        var dayLow = await TaskApi.CreateAsync(client, TaskApi.Request("10:00 niski", priority: TaskPriority.Low, dueDate: day, dueTime: new TimeOnly(10, 0)));
        var dayUrgent = await TaskApi.CreateAsync(client, TaskApi.Request("10:00 hitni", priority: TaskPriority.Urgent, dueDate: day, dueTime: new TimeOnly(10, 0)));
        var dayHigh = await TaskApi.CreateAsync(client, TaskApi.Request("10:00 visoki", priority: TaskPriority.High, dueDate: day, dueTime: new TimeOnly(10, 0)));
        var earlier = await TaskApi.CreateAsync(client, TaskApi.Request("Dan prije", dueDate: day.AddDays(-1)));

        var list = await TaskApi.ListAsync(client);

        Assert.Equal([earlier.Id, dayUrgent.Id, dayHigh.Id, dayLow.Id, dayEnd.Id, noDue.Id], list.Items.Select(t => t.Id));
    }

    [Fact]
    public async Task Paging_ReturnsRequestedPageAndTotalCount()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var ids = new List<int>();
        for (var day = 1; day <= 5; day++)
        {
            ids.Add((await TaskApi.CreateAsync(client, TaskApi.Request($"Zadatak {day}", dueDate: new DateOnly(2031, 5, day)))).Id);
        }

        var page2 = await TaskApi.ListAsync(client, "?page=2&pageSize=2");
        var page3 = await TaskApi.ListAsync(client, "?page=3&pageSize=2");
        var defaults = await TaskApi.ListAsync(client);

        Assert.Equal(ids[2..4], page2.Items.Select(t => t.Id));
        Assert.Equal((2, 2, 5), (page2.Page, page2.PageSize, page2.TotalCount));
        Assert.Equal([ids[4]], page3.Items.Select(t => t.Id));
        Assert.Equal((1, 20, 5), (defaults.Page, defaults.PageSize, defaults.TotalCount));
    }

    [Fact]
    public async Task ListItem_CountsSubtasks()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        await TaskApi.CreateAsync(client, TaskApi.Request(subtasks: [new("A", true), new("B"), new("C", true)]));

        var item = (await TaskApi.ListAsync(client)).Items.Single();

        Assert.Equal((3, 2), (item.SubtaskCount, item.SubtasksDone));
    }

    [Theory]
    [InlineData("?pageSize=101", "PageSize")]
    [InlineData("?pageSize=0", "PageSize")]
    [InlineData("?page=0", "Page")]
    [InlineData("?page=1001", "Page")]                     // granica čuva izračun pomaka (D37)
    [InlineData("?page=21474838&pageSize=100", "Page")]    // bez granice: prekoračenje int-a → 500
    [InlineData("?dueFrom=2031-03-15&dueTo=2031-03-10", "DueTo")]
    public async Task InvalidPagingOrDueRange_Returns400(string query, string field)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.GetAsync(TaskApi.Url + query);

        Assert.Equal([field], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Theory]
    [InlineData("?status=overdue", "Status")]             // "kasni" nije status
    [InlineData("?status=5", "Status")]                   // broj izvan enuma
    [InlineData("?status=todo,completed", "Status")]      // zarez bi se protumačio kao Completed
    [InlineData("?priority=1", "Priority")]               // broj unutar enuma (ugrađeni bi dao Medium); samo imena (D37)
    [InlineData("?type=exam&type=party", "Type")]
    public async Task InvalidEnumInQuery_Returns400WithThatField(string query, string field)
    {
        var client = await TestUsers.LoggedInClientAsync(factory);

        var response = await client.GetAsync(TaskApi.Url + query);

        Assert.Equal([field], (await ProblemAssert.ValidationErrorsAsync(response)).Keys);
    }

    [Fact]
    public async Task EmptyEnumInQuery_MeansNoFilter()
    {
        // D37: ?status= = nije zadano (frontend može poslati prazan filtar).
        var client = await TestUsers.LoggedInClientAsync(factory);
        var todo = await TaskApi.CreateAsync(client, TaskApi.Request("A"));
        var completed = await TaskApi.CreateAsync(client, TaskApi.Request("B"));
        await TaskApi.ChangeStatusAsync(client, completed.Id, TaskItemStatus.Completed);

        var all = await TaskApi.ListAsync(client, "?status=");

        Assert.Equal([todo.Id, completed.Id], all.Items.Select(t => t.Id).Order());
    }

    [Fact]
    public async Task EnumInQuery_IgnoresCase()
    {
        var client = await TestUsers.LoggedInClientAsync(factory);
        var task = await TaskApi.CreateAsync(client);
        await TaskApi.ChangeStatusAsync(client, task.Id, TaskItemStatus.InProgress);

        var found = await TaskApi.ListAsync(client, "?status=INPROGRESS");

        Assert.Equal([task.Id], found.Items.Select(t => t.Id));
    }
}
