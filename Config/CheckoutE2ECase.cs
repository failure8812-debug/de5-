using System.Text.Json;
using NUnit.Framework;

namespace SauceDemo.Exam.De05.Config;

public class CheckoutE2ECase
{
    public string CaseName { get; set; } = string.Empty;
    public List<string> Items { get; set; } = new();
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;

    public override string ToString() => CaseName;

    public static IEnumerable<TestCaseData> LoadFromJson(string relativePath = "TestData/checkout_e2e_cases.json")
    {
        var fullPath = Path.Combine(TestContext.CurrentContext.TestDirectory, relativePath);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"Không tìm thấy file dữ liệu test: {fullPath}", fullPath);
        }

        var json = File.ReadAllText(fullPath);
        var cases = JsonSerializer.Deserialize<List<CheckoutE2ECase>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<CheckoutE2ECase>();

        if (cases.Count == 0)
        {
            throw new InvalidOperationException($"File dữ liệu test rỗng hoặc không hợp lệ: {fullPath}");
        }

        foreach (var item in cases)
        {
            yield return new TestCaseData(item).SetName(item.CaseName);
        }
    }
}
