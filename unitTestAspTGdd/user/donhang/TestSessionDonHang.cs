
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace unitTestAspTGdd.donhang
{
    public class TestSessionDonHang : ISession
    {
        private readonly Dictionary<string, byte[]> data = new();

        public IEnumerable<string> Keys => data.Keys;
        public string Id => "TestSessionDonHang";
        public bool IsAvailable => true;

        public void Clear() => data.Clear();
        public void Remove(string key) => data.Remove(key);
        public void Set(string key, byte[] value) => data[key] = value;

        public bool TryGetValue(string key, [MaybeNullWhen(false)] out byte[] value)
            => data.TryGetValue(key, out value!);

        public Task LoadAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task CommitAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    public class TestTempDataProviderDonHang : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context)
            => new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    public static class TestWebContextDonHang
    {
        public static TestSessionDonHang Attach(Controller controller, int? maUser = null)
        {
            var httpContext = new DefaultHttpContext();
            var session = new TestSessionDonHang();

            if (maUser.HasValue)
                session.SetInt32("MaUser", maUser.Value);

            httpContext.Session = session;

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            controller.TempData = new TempDataDictionary(
                httpContext, new TestTempDataProviderDonHang());

            return session;
        }
    }
}
