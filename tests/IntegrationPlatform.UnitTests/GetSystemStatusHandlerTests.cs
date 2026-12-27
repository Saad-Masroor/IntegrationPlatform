using IntegrationPlatform.Application.System;
using System;
using System.Collections.Generic;
using System.Text;

namespace IntegrationPlatform.UnitTests
{
    public class GetSystemStatusHandlerTests
    {
        [Fact]
        public async Task Handler_ReturnsHealthStatus()
        {
            var handler = new GetSystemStatusHandler();
            var result = await handler.HandleAsync(new GetSystemStatusQuery());
            Assert.Equal("integration-platform", result.Service);
            Assert.Equal("healthy", result.Status);
        }
    }
}
