using System.IO.Compression;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Rissor.Augmentation.Core;
using Rissor.Augmentation.Export;

var repositoryRoot = FindRepositoryRoot(Environment.CurrentDirectory);
var temporaryRoot = Path.Combine(Path.GetTempPath(), $"rissor-augmentation-tests-{Guid.NewGuid():N}");
Directory.CreateDirectory(temporaryRoot);

var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Augmentation:AssetsRoot"] = Path.Combine(repositoryRoot, "assets"),
    ["Augmentation:JobRoot"] = temporaryRoot
}).Build();
var environment = new TestEnvironment(repositoryRoot);

var tests = new (string Name, Func<Task> Run)[]
{
    ("catalog sources are loaded authoritatively", CatalogSources),
    ("overlay source revisions are enforced", OverlayCatalogSources),
    ("question sheets print Turkish word-count labels", QuestionSheetWordCountLabel),
    ("selected hints appear in normal and mobile question sheets", SelectedHints),
    ("export titles include their school grade", GradeDocumentTitle),
    ("question sheets and flashcards use the readable heading", DocumentHeadings),
    ("stale catalog revisions are rejected", StaleRevision),
    ("job creation is idempotent and cancellation is terminal", JobLifecycle),
    ("missing artifacts trigger a fresh export", MissingArtifacts),
    ("expired jobs and files are cleaned", ExpiryCleanup),
    ("orphaned restart files are cleaned", RestartCleanup)
};

var failures = new List<string>();
try
{
    foreach (var test in tests)
    {
        try
        {
            await test.Run();
            Console.WriteLine($"PASS {test.Name}");
        }
        catch (Exception error)
        {
            failures.Add($"FAIL {test.Name}: {error.Message}");
            Console.Error.WriteLine(failures[^1]);
        }
    }
}
finally
{
    try { Directory.Delete(temporaryRoot, recursive: true); } catch { }
}
return failures.Count == 0 ? 0 : 1;

async Task CatalogSources()
{
    var request = await ValidRequest();
    var prepared = await new CatalogRepository(configuration, environment).LoadAsync(request, CancellationToken.None);
    Assert(prepared.OrderedParts.Select(part => part.Key).SequenceEqual(request.OrderedPartKeys), "Part order changed.");
    Assert(prepared.SourcesByGrade["5-sinif"].Count == 2, "Expected both source banks.");
    Assert(prepared.SourcesByGrade["5-sinif"].Values.All(source => source.QuestionCount > 0), "An empty source was loaded.");
}

async Task OverlayCatalogSources()
{
    var root = Path.Combine(temporaryRoot, "overlay-catalog");
    var sourceRevision = new string('a', 64);
    var overlayRevision = new string('b', 64);
    var url = $"/assets/book/augmentation-bank/5-sinif/p01-{sourceRevision}-{overlayRevision}.json";
    var sourceDirectory = Path.Combine(root, "book", "augmentation-bank", "5-sinif");
    Directory.CreateDirectory(sourceDirectory);
    var sourcePath = Path.Combine(sourceDirectory, $"p01-{sourceRevision}-{overlayRevision}.json");
    var catalog = new { schemaVersion = 1, catalogRevision = "catalog", books = new[] { new { slug = "book", title = "Book", bookOrder = 0, parts = new[] { new { key = "book:p01", partNo = "p01", partNumber = 1, title = "Part", grades = new Dictionary<string, object> { ["5-sinif"] = new { url, sourceRevision, hintOverlayRevision = overlayRevision, hintOverlayCovered = true } } } } } } };
    await File.WriteAllTextAsync(Path.Combine(root, "augmentation-catalog.json"), JsonSerializer.Serialize(catalog));
    var source = new { schemaVersion = 1, sourceRevision, hintOverlayRevision = overlayRevision, hintOverlayCovered = true, questionCount = 1, sets = new[] { new { setNumber = 1, questions = new[] { new { canonicalId = "book:p01:5-sinif:S1Q1", selectedHintWordNumbers = new[] { 2 } } } } } };
    await File.WriteAllTextAsync(sourcePath, JsonSerializer.Serialize(source));
    var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Augmentation:AssetsRoot"] = root }).Build();
    var repository = new CatalogRepository(config, environment);
    var request = new ExportCreateRequest(1, "catalog", "project", "Title", "book", "book:p01", ["book:p01"], ["5-sinif"]);
    var loaded = await repository.LoadAsync(request, CancellationToken.None);
    Assert(loaded.SourcesByGrade["5-sinif"]["book:p01"].Sets[0].Questions[0].SelectedHintWordNumbers!.SequenceEqual([2]), "Overlay selection was not loaded.");
    await File.WriteAllTextAsync(sourcePath, JsonSerializer.Serialize(new { schemaVersion = 1, sourceRevision, hintOverlayRevision = overlayRevision, hintOverlayCovered = false }));
    await AssertThrows<InvalidOperationException>(() => repository.LoadAsync(request, CancellationToken.None), "Mismatched coverage was accepted.");
    await File.WriteAllTextAsync(sourcePath, JsonSerializer.Serialize(new { schemaVersion = 1, sourceRevision, hintOverlayRevision = "stale" }));
    await AssertThrows<InvalidOperationException>(() => repository.LoadAsync(request, CancellationToken.None), "Stale overlay revision was accepted.");
}

async Task StaleRevision()
{
    var request = (await ValidRequest()) with { CatalogRevision = "stale" };
    await AssertThrows<InvalidOperationException>(
        () => new CatalogRepository(configuration, environment).LoadAsync(request, CancellationToken.None),
        "A stale catalog revision was accepted.");
}

Task QuestionSheetWordCountLabel()
{
    var outputPath = Path.Combine(temporaryRoot, $"word-count-{Guid.NewGuid():N}.docx");
    var result = new GradeAugmentationResult
    {
        GradeSlug = "5-sinif",
        SelectedSets =
        [
            new AugmentedSet
            {
                SetNumber = 1,
                Questions =
                [
                    new AugmentedQuestion
                    {
                        DisplayQuestion = "(p38) Bu parçada ilhamın boş ve faydasız olmadığı nasıl anlatılıyor?",
                        Answer = "Hikmeti ve güzel sonuçları olduğu anlatılıyor.",
                        WordCount = 6,
                        SelectedSetNumber = 1,
                        SelectedQuestionNumber = 3,
                        FinalQuestionId = "S1Q3"
                    }
                ]
            }
        ]
    };

    var method = typeof(DocumentArtifactGenerator).GetMethod(
        "GenerateQuestionSheet",
        BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new InvalidOperationException("GenerateQuestionSheet method was not found.");
    method.Invoke(null, [outputPath, result, "Word Count Label Test", false, QAGeneratorLib.Models.AnswerHintMode.LegacyPrefix]);

    using var archive = ZipFile.OpenRead(outputPath);
    using var stream = archive.GetEntry("word/document.xml")?.Open()
        ?? throw new InvalidOperationException("Generated DOCX has no word/document.xml entry.");
    using var reader = new StreamReader(stream);
    var documentXml = reader.ReadToEnd();
    Assert(documentXml.Contains("6 kelime", StringComparison.Ordinal), "Expected the question sheet to print '(6 kelime)'.");
    Assert(!documentXml.Contains("(6 )", StringComparison.Ordinal), "The bare word-count marker '(6 )' remained in the document.");
    return Task.CompletedTask;
}

Task SelectedHints()
{
    var method = typeof(DocumentArtifactGenerator).GetMethod("GenerateQuestionSheet", BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new InvalidOperationException("GenerateQuestionSheet method was not found.");
    foreach (var mobile in new[] { false, true })
    {
        var path = Path.Combine(temporaryRoot, $"hint-{mobile}.docx");
        var question = new AugmentedQuestion { DisplayQuestion = "Question?", Answer = "one two three four five six", SelectedHintWordNumbers = [3], HintOverlayCovered = true };
        var missing = new AugmentedQuestion { DisplayQuestion = "Missing hint?", Answer = "secret answer stays hidden", HintOverlayCovered = true };
        var uncovered = new AugmentedQuestion { DisplayQuestion = "Legacy hint?", Answer = "legacy second third fourth" };
        var result = new GradeAugmentationResult { SelectedSets = [new AugmentedSet { SetNumber = 1, Questions = [question, missing, uncovered] }] };
        method.Invoke(null, [path, result, "Title", mobile, QAGeneratorLib.Models.AnswerHintMode.SelectedWords]);
        using var archive = ZipFile.OpenRead(path);
        using var reader = new StreamReader(archive.GetEntry("word/document.xml")!.Open());
        var xml = reader.ReadToEnd();
        Assert(xml.Contains("                three", StringComparison.Ordinal), "Selected word and mask are missing.");
        Assert(xml.Contains("one two three four five six", StringComparison.Ordinal), "Full answer is missing.");
        var answerKey = xml.IndexOf("CEVAP ANAHTARI", StringComparison.Ordinal);
        Assert(answerKey > 0 && !xml[..answerKey].Contains("secret", StringComparison.Ordinal), "Missing hint exposed a legacy prefix.");
        Assert(xml[..answerKey].Contains("legacy", StringComparison.Ordinal), "Uncovered question lost its legacy prefix.");
        Assert(xml[answerKey..].Contains("secret answer stays hidden", StringComparison.Ordinal), "Missing-hint answer key is incomplete.");
    }
    return Task.CompletedTask;
}

Task GradeDocumentTitle()
{
    var method = typeof(DocumentArtifactGenerator).GetMethod(
        "GradeDocumentTitle",
        BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new InvalidOperationException("GradeDocumentTitle method was not found.");
    var parts = new[]
    {
        new PartRef("11-soz:p10", "11-soz", "11. Söz", 0, "p10", 10, "Füccar ile nefsin ikazı: İnsan cihazatının yanlış sarfı / Cihazatın iki asıl gayesi", "fuccar-ile-nefsin-ikazi-insan-cihazatinin-yanlis-sarfi"),
        new PartRef("11-soz:p11", "11-soz", "11. Söz", 0, "p11", 11, "Füccar ile nefsin ikazı: Yanlış sarfın temsille izahı ve nefsin uyarılması", "fuccar-ile-nefsin-ikazi-yanlis-sarfin-temsille-izahi"),
        new PartRef("11-soz:p12", "11-soz", "11. Söz", 0, "p12", 12, "Hayatın gayeleri: Dokuz emir / İlk dört emir", "hayatin-gayeleri-dokuz-emir-ilk-dort-emir")
    };
    const string slugTitle = "P10 fuccar-ile-nefsin-ikazi-insan + P11 fuccar-ile-nefsin-ikazi-yanlis + P12 hayatin-gayeleri-dokuz-emir-ilk";
    var title = method.Invoke(null, ["8-sinif", slugTitle, parts, "11-soz"]) as string;
    Assert(title == "7-9. sınıf P10 Füccar ile nefsin ikazı: İnsan + P11 Füccar ile nefsin ikazı: Yanlış + P12 Hayatın gayeleri: Dokuz emir / İlk", "Original labels or grade range were not preserved.");
    Assert((string?)method.Invoke(null, ["5-sinif", "My custom title", parts, "11-soz"]) == "4-6. sınıf My custom title", "Custom project title was not preserved.");
    Assert((string?)method.Invoke(null, ["8-sinif", "My custom title", parts, "11-soz-eng"]) == "Grades 7-9 My custom title", "English grade label was not preserved.");
    var filename = typeof(DocumentArtifactGenerator).GetMethod("SafeFileToken", BindingFlags.NonPublic | BindingFlags.Static)!;
    Assert((string?)filename.Invoke(null, [slugTitle]) == "p10-fuccar-ile-nefsin-ikazi-insan-p11-fuccar-ile-nefsin-ikaz", "Filename slug behavior changed.");
    return Task.CompletedTask;
}

Task DocumentHeadings()
{
    var catalog = JsonSerializer.Deserialize<AugmentationCatalog>(File.ReadAllText(Path.Combine(repositoryRoot, "assets", "augmentation-catalog.json")), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    var book = catalog.Books.Single(b => b.Slug == "11-soz");
    var parts = book.Parts.Where(p => p.PartNo is "p10" or "p11" or "p12")
        .OrderBy(p => p.PartNumber).Select(p => new PartRef(p.Key, book.Slug, book.Title, book.BookOrder, p.PartNo, p.PartNumber, p.Title, p.LabelSlug)).ToArray();
    var titleMethod = typeof(DocumentArtifactGenerator).GetMethod("GradeDocumentTitle", BindingFlags.NonPublic | BindingFlags.Static)!;
    var sheetMethod = typeof(DocumentArtifactGenerator).GetMethod("GenerateQuestionSheet", BindingFlags.NonPublic | BindingFlags.Static)!;
    var flashMethod = typeof(DocumentArtifactGenerator).GetMethod("GenerateFlashcards", BindingFlags.NonPublic | BindingFlags.Static)!;
    const string slugTitle = "P10 fuccar-ile-nefsin-ikazi-insan + P11 fuccar-ile-nefsin-ikazi-yanlis + P12 hayatin-gayeleri-dokuz-emir-ilk";
    var title = (string)titleMethod.Invoke(null, ["8-sinif", slugTitle, parts, "11-soz"])!;
    var question = new AugmentedQuestion { DisplayQuestion = "Soru?", Answer = "Bir iki üç dört beş altı", SelectedSetNumber = 1, SelectedQuestionNumber = 1, FinalQuestionId = "S1Q1" };
    var result = new GradeAugmentationResult { SelectedSets = [new AugmentedSet { SetNumber = 1, Questions = [question] }], StudyQuestions = [question] };
    foreach (var mobile in new[] { false, true })
    {
        var sheet = Path.Combine(temporaryRoot, $"title-sheet-{mobile}.docx");
        var flash = Path.Combine(temporaryRoot, $"title-flash-{mobile}.docx");
        sheetMethod.Invoke(null, [sheet, result, title, mobile, QAGeneratorLib.Models.AnswerHintMode.LegacyPrefix]);
        flashMethod.Invoke(null, [flash, result, title, "8-sinif", mobile]);
        foreach (var path in new[] { sheet, flash })
        {
            using var archive = ZipFile.OpenRead(path);
            using var stream = archive.GetEntry("word/document.xml")!.Open();
            var document = System.Xml.Linq.XDocument.Load(stream);
            System.Xml.Linq.XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
            var text = string.Concat(document.Descendants(w + "t").Select(node => node.Value));
            Assert(text.Contains(title, StringComparison.Ordinal), $"Readable heading is missing from {Path.GetFileName(path)}.");
            if (path == flash)
            {
                var label = document.Descendants(w + "p").First(p => string.Concat(p.Descendants(w + "t").Select(node => node.Value)) == title);
                var size = int.Parse(label.Descendants(w + "sz").First().Attribute(w + "val")!.Value);
                Assert(size <= 12, "Long flashcard label did not use automatic fit sizing.");
            }
        }
    }
    return Task.CompletedTask;
}

async Task JobLifecycle()
{
    var store = new ExportJobStore(configuration, environment);
    var request = await ValidRequest();
    var first = await store.CreateAsync(request, CancellationToken.None);
    var second = await store.CreateAsync(request, CancellationToken.None);
    Assert(first.Id == second.Id, "Identical active recipes created duplicate jobs.");
    Assert(first.Id.Length == 32 && first.Id.All(Uri.IsHexDigit), "Job id is not an unguessable token.");
    Assert(store.Cancel(first.Id), "Queued job could not be cancelled.");
    Assert(first.Snapshot().Status == "cancelled", "Cancellation was not recorded.");
    Assert(!store.Cancel(first.Id), "A terminal job was cancelled twice.");
}

async Task MissingArtifacts()
{
    var store = new ExportJobStore(configuration, environment);
    var request = (await ValidRequest()) with { ProjectId = "missing-artifacts" };
    var job = await store.CreateAsync(request, CancellationToken.None);
    Directory.CreateDirectory(job.DirectoryPath);
    foreach (var grade in request.GradeSlugs)
        foreach (var type in new[] { "BK", "SK" })
            foreach (var format in new[] { "docx", "pdf", "mobile-pdf" })
            {
                var name = $"{grade}-{type}-{format}";
                await File.WriteAllTextAsync(Path.Combine(job.DirectoryPath, name), "test");
                job.Artifacts.Add(new ExportArtifact(name, grade, type, format, 4, "/file"));
            }
    job.Status = "ready";
    Assert((await store.CreateAsync(request, CancellationToken.None)).Id == job.Id, "Complete jobs should be reused.");
    File.Delete(Path.Combine(job.DirectoryPath, job.Artifacts[0].Name));
    Assert((await store.CreateAsync(request, CancellationToken.None)).Id != job.Id, "A job with a missing file was reused.");
}

async Task ExpiryCleanup()
{
    var store = new ExportJobStore(configuration, environment);
    var job = await store.CreateAsync((await ValidRequest()) with { ProjectId = "expiry" }, CancellationToken.None);
    Directory.CreateDirectory(job.DirectoryPath);
    await File.WriteAllTextAsync(Path.Combine(job.DirectoryPath, "marker.txt"), "test");
    job.ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(-1);
    store.CleanupExpired();
    Assert(store.Get(job.Id) == null, "Expired job remained addressable.");
    Assert(!Directory.Exists(job.DirectoryPath), "Expired job files remained on disk.");
}

Task RestartCleanup()
{
    var orphan = Path.Combine(temporaryRoot, Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(orphan);
    File.WriteAllText(Path.Combine(orphan, "marker.txt"), "test");
    _ = new ExportJobStore(configuration, environment);
    Assert(!Directory.Exists(orphan), "Files from an interrupted process survived worker restart.");
    return Task.CompletedTask;
}

async Task<ExportCreateRequest> ValidRequest()
{
    await using var stream = File.OpenRead(Path.Combine(repositoryRoot, "assets", "augmentation-catalog.json"));
    using var catalog = await JsonDocument.ParseAsync(stream);
    var revision = catalog.RootElement.GetProperty("catalogRevision").GetString()!;
    return new ExportCreateRequest(
        1,
        revision,
        "service-test",
        "P08 + P09",
        "kucuk-sozler",
        "kucuk-sozler:p08",
        ["kucuk-sozler:p08", "kucuk-sozler:p09"],
        ["5-sinif"]);
}

static async Task AssertThrows<T>(Func<Task> action, string message) where T : Exception
{
    try { await action(); }
    catch (T) { return; }
    throw new InvalidOperationException(message);
}

static string FindRepositoryRoot(string start)
{
    var directory = new DirectoryInfo(start);
    while (directory != null && !File.Exists(Path.Combine(directory.FullName, "package.json")))
        directory = directory.Parent;
    return directory?.FullName ?? throw new InvalidOperationException("Repository root was not found.");
}

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed class TestEnvironment(string contentRoot) : IWebHostEnvironment
{
    public string ApplicationName { get; set; } = "Rissor.Augmentation.Export.Tests";
    public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    public string WebRootPath { get; set; } = contentRoot;
    public string EnvironmentName { get; set; } = Environments.Development;
    public string ContentRootPath { get; set; } = contentRoot;
    public IFileProvider ContentRootFileProvider { get; set; } = new PhysicalFileProvider(contentRoot);
}
