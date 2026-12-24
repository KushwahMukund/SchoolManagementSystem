using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Xunit;

namespace SchoolManagementSystem.Tests
{
    public class PaginationAndUiAutomationTests
    {
        private static string FindRepoRoot([CallerFilePath] string callerFile = "")
        {
            foreach (var start in new[]
            {
                AppContext.BaseDirectory,
                Directory.GetCurrentDirectory(),
                Path.GetDirectoryName(callerFile) ?? string.Empty
            })
            {
                if (string.IsNullOrWhiteSpace(start)) continue;
                var dir = new DirectoryInfo(start);
                while (dir != null)
                {
                    if (File.Exists(Path.Combine(dir.FullName, "SchoolManagementSystem2.sln")))
                    {
                        return dir.FullName;
                    }
                    dir = dir.Parent;
                }
            }
            throw new DirectoryNotFoundException("Could not locate repository root containing SchoolManagementSystem2.sln.");
        }

        [Fact]
        public void MvcPaginationPartial_UsesFirstPageLastPageAndEllipsisWindow()
        {
            var path = Path.Combine(FindRepoRoot(), "SchoolManagementSystem2", "Views", "Shared", "_Pagination.cshtml");
            var content = File.ReadAllText(path);

            Assert.Contains("First Page", content);
            Assert.Contains("Last Page", content);
            Assert.Contains("new { pageNo = 1 }", content);
            Assert.Contains("new { pageNo = totalPages }", content);
            Assert.Contains("...", content);
            Assert.Contains("aria-current=\"page\"", content);
            Assert.DoesNotContain(">Previous<", content);
        }

        [Fact]
        public void ChatbotLauncherCss_IsCompactRoundIconInBothApps()
        {
            var root = FindRepoRoot();
            var mvcCss = File.ReadAllText(Path.Combine(root, "SchoolManagementSystem2", "wwwroot", "css", "chatbot.css"));
            var reactCss = File.ReadAllText(Path.Combine(root, "SchoolManagementSystem.React", "src", "styles", "app.css"));

            foreach (var css in new[] { mvcCss, reactCss })
            {
                Assert.Matches(new Regex(@"\.sms-chatbot-launcher\s*\{[^}]*border-radius:\s*50%", RegexOptions.Singleline), css);
                Assert.Matches(new Regex(@"\.sms-chatbot-launcher\s*\{[^}]*width:\s*48px", RegexOptions.Singleline), css);
                Assert.Matches(new Regex(@"\.sms-chatbot-launcher\s*\{[^}]*height:\s*48px", RegexOptions.Singleline), css);
                Assert.Matches(new Regex(@"\.sms-chatbot-launcher-text\s*\{[^}]*display:\s*none", RegexOptions.Singleline), css);
            }
        }

        [Fact]
        public void BulkImportMenuLinks_AreRestrictedToAdminOnlyInMvcAndReact()
        {
            var root = FindRepoRoot();

            var sideMenu = File.ReadAllText(Path.Combine(root, "SchoolManagementSystem2", "Views", "Shared", "_SideMenu.cshtml"));
            int adminBlockStart = sideMenu.IndexOf("@if (isAdmin)", StringComparison.Ordinal);
            int teacherBlockStart = sideMenu.IndexOf("else if (isTeacher)", StringComparison.Ordinal);
            int bulkLinkIndex = sideMenu.IndexOf("/BulkImport/Index", StringComparison.Ordinal);
            Assert.True(adminBlockStart >= 0 && teacherBlockStart > adminBlockStart);
            Assert.InRange(bulkLinkIndex, adminBlockStart, teacherBlockStart);

            var teacherIdx = File.ReadAllText(Path.Combine(root, "SchoolManagementSystem2", "Views", "Teacher", "Index.cshtml"));
            var studentIdx = File.ReadAllText(Path.Combine(root, "SchoolManagementSystem2", "Views", "Student", "Index.cshtml"));
            Assert.Contains("User.IsInRole(\"Admin\")", teacherIdx);
            Assert.Contains("User.IsInRole(\"Admin\")", studentIdx);

            var reactApp = File.ReadAllText(Path.Combine(root, "SchoolManagementSystem.React", "src", "App.jsx"));
            Assert.Matches(new Regex(@"path=""/bulk-import""[\s\S]*?<ProtectedRoute\s+adminOnly>\s*<BulkImportPage", RegexOptions.Singleline), reactApp);
        }
    }
}
