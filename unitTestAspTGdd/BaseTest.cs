using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using webAspTgdd.Controllers.userController;

namespace unitTestAspTGdd
{
    public abstract class BaseTest
    {
        protected taiKhoanUserController tkBUS = null!;

        [TestInitialize]
        public void SetUp()
        {
            tkBUS = new taiKhoanUserController(
                TestConfiguration.Configuration
            );

            var context = new DefaultHttpContext();
            context.Session = new TestSession();

            tkBUS.ControllerContext = new ControllerContext
            {
                HttpContext = context
            };
        }

        [TestCleanup]
        public void TearDown()
        {
            tkBUS?.Dispose();
        }

        private sealed class TestSession : ISession
        {
            private readonly Dictionary<string, byte[]> data = new();

            public bool IsAvailable => true;

            public string Id => "test-session";

            public IEnumerable<string> Keys => data.Keys;

            public void Clear() => data.Clear();

            public void Remove(string key) => data.Remove(key);

            public void Set(string key, byte[] value)
                => data[key] = value;

            public bool TryGetValue(
                string key,
                out byte[] value)
                => data.TryGetValue(key, out value!);

            public Task LoadAsync(
                CancellationToken cancellationToken = default)
                => Task.CompletedTask;

            public Task CommitAsync(
                CancellationToken cancellationToken = default)
                => Task.CompletedTask;
        }
    }
}