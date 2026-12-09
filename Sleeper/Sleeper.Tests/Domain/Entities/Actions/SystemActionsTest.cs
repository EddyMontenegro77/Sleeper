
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
        public void Constructor_WithNonCustomAction_CreatesSystemAction(SystemActionKind kind)
        {
            var action = new SystemAction(kind);

            Assert.Equal(kind, action.Kind);
            Assert.Null(action.Command);
        }

        [Fact]
        public void Constructor_WithCustomActionAndCommand_CreatesSystemAction()
        {
            var action = new SystemAction(SystemActionKind.Custom, "notepad.exe");

            Assert.Equal(SystemActionKind.Custom, action.Kind);
            Assert.Equal("notepad.exe", action.Command);
        }

        [Fact]
        public void Constructor_WithCustomActionAndCommand_TrimCommand()
        {
            var action = new SystemAction(SystemActionKind.Custom, "  notepad.exe  ");

            Assert.Equal("notepad.exe", action.Command);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WithCustomActionAndInvalidCommand_ThrowsArgumentException(string? command)
        {
            var exception = Assert.Throws<ArgumentException>(
                () => new SystemAction(SystemActionKind.Custom, command)
            );

            Assert.Equal("command", exception.ParamName);
        }

        [Theory]
        [InlineData(SystemActionKind.Shutdown)]
        [InlineData(SystemActionKind.Sleep)]
        [InlineData(SystemActionKind.Hibernate)]
        public void Constructor_WithNonCustomActionAndCommand_ThrowsArgumentException(SystemActionKind kind)
        {
            var exception = Assert.Throws<ArgumentException>(
                () => new SystemAction(kind, "notepad.exe")
            );

            Assert.Equal("command", exception.ParamName);
        }
    }
}
