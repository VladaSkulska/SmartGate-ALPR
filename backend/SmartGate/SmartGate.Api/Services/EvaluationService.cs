using SmartGate.Api.Models;

namespace SmartGate.Api.Services;

public record EvalLabel(int Line, string FileName, string TruePlate, bool ExpectedAccess);

public record EvalRow(EvalLabel Label, RecognitionResponse? Result, string? Error)
{
    public bool PlateCorrect => Result?.PlateText == Label.TruePlate;

    public bool AccessCorrect => Result is not null && Result.AccessGranted == Label.ExpectedAccess;
}

public record EvalReport(List<EvalRow> Rows, int? WarmupMs, string? WarmupFile)
{
    public int Total => Rows.Count;
    public int PlateCorrect => Rows.Count(r => r.PlateCorrect);
    public int ShouldEnter => Rows.Count(r => r.Label.ExpectedAccess);
    public int ShouldStay => Total - ShouldEnter;
    public int CorrectlyLetIn => Rows.Count(r => r.Label.ExpectedAccess && r.Result?.AccessGranted == true);
    public int WronglyLetIn => Rows.Count(r => !r.Label.ExpectedAccess && r.Result?.AccessGranted == true);

    private IEnumerable<RecognitionResponse> Processed => Rows.Where(r => r.Result is not null).Select(r => r.Result!);
    public double? AvgProcessingMs => Processed.Any() ? Processed.Average(r => r.ProcessingTimeMs) : null;
    public int? MaxProcessingMs => Processed.Any() ? Processed.Max(r => r.ProcessingTimeMs) : null;
    public double? AvgInferenceMs =>
        Processed.Any(r => r.InferenceTimeMs is not null) ? Processed.Where(r => r.InferenceTimeMs is not null).Average(r => r.InferenceTimeMs!.Value) : null;
    public int MlUnavailable => Processed.Count(r => r.DecisionReason == DecisionReasons.MlUnavailable);
}

public record EvalSetup(string ImagesPath, string DisplayPath, bool FolderExists, bool LabelsExist, List<EvalLabel> Labels, List<string> Problems);

public class EvaluationService(
    RecognitionService recognition,
    PlateNormalizer normalizer,
    IConfiguration config,
    IWebHostEnvironment env)
{
    public const string LabelsFileName = "labels.csv";

    public string ImagesPath => Path.GetFullPath(Path.Combine(
        env.ContentRootPath, config["Evaluation:ImagesPath"] ?? "../../../test-images/test"));

    private string DisplayPath(string fullPath)
    {
        var relative = Path.GetRelativePath(env.ContentRootPath, fullPath).Replace('\\', '/');
        while (relative.StartsWith("../")) relative = relative[3..];
        return relative;
    }

    public EvalSetup Inspect()
    {
        var path = ImagesPath;
        var labelsPath = Path.Combine(path, LabelsFileName);
        var labels = new List<EvalLabel>();
        var problems = new List<string>();

        if (!Directory.Exists(path) || !File.Exists(labelsPath))
            return new EvalSetup(path, DisplayPath(path), Directory.Exists(path), false, labels, problems);

        var lines = File.ReadAllLines(labelsPath);
        for (var i = 0; i < lines.Length; i++)
        {
            var lineNo = i + 1;
            var line = lines[i].Trim().TrimStart('﻿');
            if (line.Length == 0) continue;

            var parts = line.Split(line.Contains(';') ? ';' : ',').Select(p => p.Trim()).ToArray();
            if (i == 0 && parts[0].Equals("file_name", StringComparison.OrdinalIgnoreCase)) continue;

            if (parts.Length < 3)
            {
                problems.Add($"Рядок {lineNo}: потрібно 3 значення (file_name, true_plate, expected_access)");
                continue;
            }
            if (ParseBool(parts[2]) is not { } expected)
            {
                problems.Add($"Рядок {lineNo}: expected_access має бути true або false, а не «{parts[2]}»");
                continue;
            }
            var plate = normalizer.NormalizeTyped(parts[1]);
            if (!plate.IsValidFormat)
                problems.Add($"Рядок {lineNo}: «{parts[1]}» не стандартний номер — рядок усе одно буде перевірено");
            if (!File.Exists(Path.Combine(path, parts[0])))
            {
                problems.Add($"Рядок {lineNo}: файл «{parts[0]}» не знайдено");
                continue;
            }
            labels.Add(new EvalLabel(lineNo, parts[0], plate.Text, expected));
        }

        return new EvalSetup(path, DisplayPath(path), true, true, labels, problems);
    }

    public async Task<EvalReport> RunAsync(bool warmup, CancellationToken ct = default)
    {
        var setup = Inspect();
        var rows = new List<EvalRow>();
        int? warmupMs = null;
        string? warmupFile = null;

        if (warmup && setup.Labels.Count > 0)
        {
            warmupFile = setup.Labels[0].FileName;
            var (result, _) = await ProcessAsync(setup.ImagesPath, warmupFile, ct);
            warmupMs = result?.ProcessingTimeMs;
        }

        foreach (var label in setup.Labels)
        {
            var (result, error) = await ProcessAsync(setup.ImagesPath, label.FileName, ct);
            rows.Add(new EvalRow(label, result, error));
        }

        return new EvalReport(rows, warmupMs, warmupFile);
    }

    private async Task<(RecognitionResponse?, string?)> ProcessAsync(string folder, string fileName, CancellationToken ct)
    {
        try
        {
            await using var file = File.OpenRead(Path.Combine(folder, fileName));
            return (await recognition.ProcessAsync(file, fileName, ct), null);
        }
        catch (InvalidImageException ex)
        {
            return (null, ex.Message);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return (null, $"Помилка: {ex.Message}");
        }
    }

    private static bool? ParseBool(string value) => value.ToLowerInvariant() switch
    {
        "true" or "1" or "yes" or "так" or "+" => true,
        "false" or "0" or "no" or "ні" or "-" => false,
        _ => null,
    };
}
