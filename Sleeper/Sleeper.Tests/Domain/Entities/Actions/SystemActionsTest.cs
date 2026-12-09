
using Xunit;
using Sleeper.Domain.Entities.System;
using Sleeper.Domain.Enums.System;

namespace Sleeper.Tests.Domain.Entities.System
{
    public class SystemActionTests
    {
        [Theory]
        [InlineData(SystemActionKind.Shutdown)]
        [InlineData(SystemActionKind.Sleep)]
        [InlineData(SystemActionKind.Hibernate)]
        [InlineData(SystemActionKind.Restart)]
        [InlineData(SystemActionKind.LogOff)]
        public void Constructor_CreatesSystemAction(SystemActionKind kind)
        {
            var action = new SystemAction(kind);

            Assert.Equal(kind, action.Kind);
        }
    }
}
